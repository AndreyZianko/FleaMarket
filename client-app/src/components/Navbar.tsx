import { Link } from 'react-router-dom';

export default function Navbar() {
  return (
    <nav className="bg-indigo-700 text-white shadow-lg">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 flex items-center justify-between h-16">
        <Link to="/" className="text-xl font-bold tracking-wide hover:text-indigo-200 transition-colors">
          🏷️ Flea Market
        </Link>
        <div className="flex gap-6 text-sm font-medium">
          <Link to="/" className="hover:text-indigo-200 transition-colors">Browse</Link>
          <Link to="/listings/new" className="bg-white text-indigo-700 px-4 py-1.5 rounded-full hover:bg-indigo-100 transition-colors">
            + Sell Item
          </Link>
        </div>
      </div>
    </nav>
  );
}
