import { useEffect, useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { getCategories, createListing } from '../api';
import type { Category, CreateListingDto } from '../types';

const initialForm: CreateListingDto = {
  title: '',
  description: '',
  price: 0,
  imageUrl: '',
  sellerName: '',
  sellerEmail: '',
  categoryId: 0,
};

export default function CreateListingPage() {
  const navigate = useNavigate();
  const [categories, setCategories] = useState<Category[]>([]);
  const [form, setForm] = useState<CreateListingDto>(initialForm);
  const [submitting, setSubmitting] = useState(false);
  const [errors, setErrors] = useState<Partial<Record<keyof CreateListingDto, string>>>({});

  useEffect(() => {
    getCategories().then(cats => {
      setCategories(cats);
      if (cats.length > 0) setForm(f => ({ ...f, categoryId: cats[0].id }));
    });
  }, []);

  const validate = (): boolean => {
    const e: typeof errors = {};
    if (!form.title.trim()) e.title = 'Title is required.';
    if (!form.description.trim()) e.description = 'Description is required.';
    if (form.price <= 0) e.price = 'Price must be greater than 0.';
    if (!form.sellerName.trim()) e.sellerName = 'Seller name is required.';
    if (!form.sellerEmail.trim()) e.sellerEmail = 'Seller email is required.';
    else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(form.sellerEmail))
      e.sellerEmail = 'Invalid email address.';
    if (!form.categoryId) e.categoryId = 'Please select a category.';
    setErrors(e);
    return Object.keys(e).length === 0;
  };

  const handleChange = (
    e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement>
  ) => {
    const { name, value } = e.target;
    setForm(f => ({
      ...f,
      [name]: name === 'price' || name === 'categoryId' ? Number(value) : value,
    }));
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!validate()) return;
    setSubmitting(true);
    try {
      const listing = await createListing({
        ...form,
        imageUrl: form.imageUrl || undefined,
      });
      navigate(`/listings/${listing.id}`);
    } finally {
      setSubmitting(false);
    }
  };

  const field = (
    label: string,
    name: keyof CreateListingDto,
    element: React.ReactNode
  ) => (
    <div>
      <label className="block text-sm font-medium text-gray-700 mb-1">{label}</label>
      {element}
      {errors[name] && (
        <p className="text-red-500 text-xs mt-1">{errors[name]}</p>
      )}
    </div>
  );

  return (
    <div className="max-w-xl mx-auto px-4 sm:px-6 py-10">
      <Link to="/" className="text-indigo-600 text-sm hover:underline mb-6 inline-block">
        ← Back to listings
      </Link>
      <h1 className="text-2xl font-bold text-gray-900 mb-6">Post a New Listing</h1>

      <form onSubmit={handleSubmit} className="bg-white rounded-2xl shadow-md p-6 space-y-5">
        {field(
          'Title *',
          'title',
          <input
            name="title"
            value={form.title}
            onChange={handleChange}
            className="w-full border border-gray-300 rounded-xl px-4 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-400"
            placeholder="e.g. Samsung Galaxy S21"
          />
        )}

        {field(
          'Description *',
          'description',
          <textarea
            name="description"
            value={form.description}
            onChange={handleChange}
            rows={4}
            className="w-full border border-gray-300 rounded-xl px-4 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-400 resize-none"
            placeholder="Describe your item…"
          />
        )}

        {field(
          'Price ($) *',
          'price',
          <input
            name="price"
            type="number"
            min="0.01"
            step="0.01"
            value={form.price || ''}
            onChange={handleChange}
            className="w-full border border-gray-300 rounded-xl px-4 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-400"
            placeholder="0.00"
          />
        )}

        {field(
          'Category *',
          'categoryId',
          <select
            name="categoryId"
            value={form.categoryId}
            onChange={handleChange}
            className="w-full border border-gray-300 rounded-xl px-4 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-400"
          >
            <option value={0} disabled>Select a category</option>
            {categories.map(c => (
              <option key={c.id} value={c.id}>{c.name}</option>
            ))}
          </select>
        )}

        {field(
          'Image URL',
          'imageUrl',
          <input
            name="imageUrl"
            value={form.imageUrl}
            onChange={handleChange}
            className="w-full border border-gray-300 rounded-xl px-4 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-400"
            placeholder="https://example.com/image.jpg (optional)"
          />
        )}

        <hr className="border-gray-100" />

        {field(
          'Your Name *',
          'sellerName',
          <input
            name="sellerName"
            value={form.sellerName}
            onChange={handleChange}
            className="w-full border border-gray-300 rounded-xl px-4 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-400"
            placeholder="John Doe"
          />
        )}

        {field(
          'Your Email *',
          'sellerEmail',
          <input
            name="sellerEmail"
            type="email"
            value={form.sellerEmail}
            onChange={handleChange}
            className="w-full border border-gray-300 rounded-xl px-4 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-400"
            placeholder="john@example.com"
          />
        )}

        <button
          type="submit"
          disabled={submitting}
          className="w-full bg-indigo-600 text-white py-3 rounded-xl font-semibold hover:bg-indigo-700 transition-colors disabled:opacity-50"
        >
          {submitting ? 'Posting…' : 'Post Listing'}
        </button>
      </form>
    </div>
  );
}
