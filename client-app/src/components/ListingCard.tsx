import { Link } from 'react-router-dom';
import type { Listing } from '../types';

interface Props {
  listing: Listing;
}

export default function ListingCard({ listing }: Props) {
  const statusColor =
    listing.status === 'Active'
      ? 'bg-green-100 text-green-800'
      : listing.status === 'Sold'
      ? 'bg-red-100 text-red-800'
      : 'bg-gray-100 text-gray-600';

  return (
    <Link
      to={`/listings/${listing.id}`}
      className="group block bg-white rounded-2xl shadow hover:shadow-md transition-shadow overflow-hidden border border-gray-100"
    >
      <div className="bg-indigo-50 h-40 flex items-center justify-center overflow-hidden">
        {listing.imageUrl ? (
          <img
            src={listing.imageUrl}
            alt={listing.title}
            className="w-full h-full object-cover group-hover:scale-105 transition-transform duration-200"
          />
        ) : (
          <span className="text-5xl">🏷️</span>
        )}
      </div>
      <div className="p-4">
        <div className="flex items-start justify-between gap-2">
          <h3 className="font-semibold text-gray-800 text-sm leading-snug line-clamp-2">
            {listing.title}
          </h3>
          <span className={`text-xs px-2 py-0.5 rounded-full font-medium shrink-0 ${statusColor}`}>
            {listing.status}
          </span>
        </div>
        <p className="text-indigo-600 font-bold mt-2">${listing.price.toFixed(2)}</p>
        <p className="text-xs text-gray-500 mt-1">{listing.categoryName}</p>
      </div>
    </Link>
  );
}
