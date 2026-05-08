using System.Security.Claims;
using FleaMarket.Api.Models;
using FleaMarket.Core.Entities;
using FleaMarket.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FleaMarket.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class MessagesController : ControllerBase
{
    private readonly IMessageRepository _messageRepository;

    public MessagesController(IMessageRepository messageRepository) =>
        _messageRepository = messageRepository;

    [HttpGet]
    public async Task<IActionResult> GetMyMessages([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var userId = GetUserId();
        var messages = await _messageRepository.GetUserMessagesAsync(userId, page, pageSize);
        return Ok(messages);
    }

    [HttpGet("conversation/{otherUserId:guid}")]
    public async Task<IActionResult> GetConversation(
        Guid otherUserId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var userId = GetUserId();
        var messages = await _messageRepository.GetConversationAsync(userId, otherUserId, page, pageSize);
        return Ok(messages);
    }

    [HttpPost]
    public async Task<IActionResult> Send(SendMessageRequest request)
    {
        var userId = GetUserId();
        var message = new Message
        {
            Id = Guid.NewGuid(),
            Text = request.Text,
            SenderId = userId,
            ReceiverId = request.ReceiverId,
            ListingId = request.ListingId
        };

        await _messageRepository.AddAsync(message);
        return Ok(message);
    }

    [HttpPatch("{id:guid}/read")]
    public async Task<IActionResult> MarkAsRead(Guid id)
    {
        await _messageRepository.MarkAsReadAsync(id);
        return NoContent();
    }

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
