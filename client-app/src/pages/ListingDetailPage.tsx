import { useEffect, useState } from 'react';
import { useParams, Link, useNavigate } from 'react-router-dom';
import { getListing, deleteListing } from '../api';
import type { Listing } from '../types';

export default function ListingDetailPage() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const [listing, setListing] = useState<Listing | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    if (!id) return;
    getListing(Number(id))
      .then(setListing)
      .catch(() => setError('Listing not found.'))
      .finally(() => setLoading(false));
  }, [id]);

  const handleDelete = async () => {
    if (!listing) return;
    if (!window.confirm('Are you sure you want to delete this listing?')) return;
    await deleteListing(listing.id);
    navigate('/');
  };

  if (loading) return <div className="text-center py-20 text-gray-400 text-lg">Loading…</div>;
  if (error || !listing)
    return (
      <div className="text-center py-20">
        <p className="text-red-500 mb-4">{error || 'Not found'}</p>
        <Link to="/" className="text-indigo-600 underline">Back to listings</Link>
      </div>
    );

  const statusColor =
    listing.status === 'Active'
      ? 'bg-green-100 text-green-800'
      : listing.status === 'Sold'
      ? 'bg-red-100 text-red-800'
      : 'bg-gray-100 text-gray-600';

  return (
    <div className="max-w-3xl mx-auto px-4 sm:px-6 py-10">
      <Link to="/" className="text-indigo-600 text-sm hover:underline mb-6 inline-block">
        ← Back to listings
      </Link>

      <div className="bg-white rounded-2xl shadow-md overflow-hidden">
        <div className="bg-indigo-50 h-64 flex items-center justify-center">
          {listing.imageUrl ? (
            <img
              src={listing.imageUrl}
              alt={listing.title}
              className="w-full h-full object-cover"
            />
          ) : (
            <span className="text-8xl">🏷️</span>
          )}
        </div>

        <div className="p-6">
          <div className="flex items-start justify-between gap-4">
            <h1 className="text-2xl font-bold text-gray-900">{listing.title}</h1>
            <span className={`text-sm px-3 py-1 rounded-full font-medium ${statusColor}`}>
              {listing.status}
            </span>
          </div>

          <p className="text-3xl font-extrabold text-indigo-600 mt-3">
            ${listing.price.toFixed(2)}
          </p>

          <p className="text-sm text-gray-500 mt-1">
            Category: <span className="font-medium text-gray-700">{listing.categoryName}</span>
          </p>

          <p className="mt-4 text-gray-700 leading-relaxed whitespace-pre-line">
            {listing.description}
          </p>

          <div className="mt-6 border-t border-gray-100 pt-4">
            <h2 className="text-sm font-semibold text-gray-600 mb-2">Seller Info</h2>
            <p className="text-gray-800">{listing.sellerName}</p>
            <a
              href={`mailto:${listing.sellerEmail}`}
              className="text-indigo-600 text-sm hover:underline"
            >
              {listing.sellerEmail}
            </a>
          </div>

          <p className="text-xs text-gray-400 mt-4">
            Listed on {new Date(listing.createdAt).toLocaleDateString()}
          </p>

          <div className="mt-6 flex gap-3">
            <a
              href={`mailto:${listing.sellerEmail}?subject=Interested in: ${encodeURIComponent(listing.title)}`}
              className="flex-1 text-center bg-indigo-600 text-white py-2.5 rounded-xl font-medium hover:bg-indigo-700 transition-colors"
            >
              Contact Seller
            </a>
            <button
              onClick={handleDelete}
              className="px-4 py-2.5 border border-red-300 text-red-600 rounded-xl text-sm font-medium hover:bg-red-50 transition-colors"
            >
              Delete
            </button>
          </div>
        </div>
      </div>
    </div>
  );
}
