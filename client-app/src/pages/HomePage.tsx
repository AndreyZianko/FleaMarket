import { useEffect, useState } from 'react';
import { useSearchParams } from 'react-router-dom';
import { getCategories, getListings } from '../api';
import type { Category, Listing } from '../types';
import ListingCard from '../components/ListingCard';

export default function HomePage() {
  const [listings, setListings] = useState<Listing[]>([]);
  const [categories, setCategories] = useState<Category[]>([]);
  const [loading, setLoading] = useState(true);
  const [searchParams, setSearchParams] = useSearchParams();

  const search = searchParams.get('search') ?? '';
  const categoryId = searchParams.get('categoryId') ?? '';

  useEffect(() => {
    getCategories().then(setCategories);
  }, []);

  useEffect(() => {
    setLoading(true);
    getListings({
      search: search || undefined,
      categoryId: categoryId ? Number(categoryId) : undefined,
    })
      .then(setListings)
      .finally(() => setLoading(false));
  }, [search, categoryId]);

  const handleSearch = (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    const value = (e.currentTarget.elements.namedItem('search') as HTMLInputElement).value;
    setSearchParams(prev => {
      if (value) prev.set('search', value);
      else prev.delete('search');
      return prev;
    });
  };

  const handleCategory = (id: string) => {
    setSearchParams(prev => {
      if (id) prev.set('categoryId', id);
      else prev.delete('categoryId');
      return prev;
    });
  };

  return (
    <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
      {/* Hero */}
      <div className="text-center mb-10">
        <h1 className="text-4xl font-extrabold text-gray-900 mb-2">Find Great Deals</h1>
        <p className="text-gray-500">Browse thousands of second-hand items near you</p>
      </div>

      {/* Search */}
      <form onSubmit={handleSearch} className="flex gap-2 mb-8 max-w-xl mx-auto">
        <input
          name="search"
          defaultValue={search}
          placeholder="Search listings…"
          className="flex-1 border border-gray-300 rounded-xl px-4 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-indigo-400"
        />
        <button
          type="submit"
          className="bg-indigo-600 text-white px-5 py-2 rounded-xl text-sm font-medium hover:bg-indigo-700 transition-colors"
        >
          Search
        </button>
      </form>

      {/* Category filter */}
      <div className="flex flex-wrap gap-2 mb-8 justify-center">
        <button
          onClick={() => handleCategory('')}
          className={`px-4 py-1.5 rounded-full text-sm font-medium transition-colors ${
            !categoryId ? 'bg-indigo-600 text-white' : 'bg-gray-100 text-gray-700 hover:bg-gray-200'
          }`}
        >
          All
        </button>
        {categories.map(c => (
          <button
            key={c.id}
            onClick={() => handleCategory(String(c.id))}
            className={`px-4 py-1.5 rounded-full text-sm font-medium transition-colors ${
              categoryId === String(c.id)
                ? 'bg-indigo-600 text-white'
                : 'bg-gray-100 text-gray-700 hover:bg-gray-200'
            }`}
          >
            {c.name}
          </button>
        ))}
      </div>

      {/* Listings grid */}
      {loading ? (
        <div className="text-center text-gray-400 py-16 text-lg">Loading…</div>
      ) : listings.length === 0 ? (
        <div className="text-center text-gray-400 py-16 text-lg">No listings found.</div>
      ) : (
        <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 lg:grid-cols-4 gap-6">
          {listings.map(l => (
            <ListingCard key={l.id} listing={l} />
          ))}
        </div>
      )}
    </div>
  );
}
