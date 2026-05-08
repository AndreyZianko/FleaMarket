import { useState, useEffect } from 'react';
import { Link, useSearchParams } from 'react-router-dom';
import { api, Listing, Category } from '../api';

export default function HomePage() {
  const [listings, setListings] = useState<Listing[]>([]);
  const [categories, setCategories] = useState<Category[]>([]);
  const [totalCount, setTotalCount] = useState(0);
  const [searchParams, setSearchParams] = useSearchParams();
  const [search, setSearch] = useState(searchParams.get('q') || '');

  const page = Number(searchParams.get('page') || '1');
  const categoryId = searchParams.get('categoryId');
  const q = searchParams.get('q') || '';

  useEffect(() => {
    api.getCategories().then(setCategories).catch(console.error);
  }, []);

  useEffect(() => {
    const params: any = { page };
    if (q) params.q = q;
    if (categoryId) params.categoryId = Number(categoryId);

    api.searchListings(params).then((res) => {
      setListings(res.items);
      setTotalCount(res.totalCount);
    }).catch(console.error);
  }, [page, q, categoryId]);

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault();
    const params: Record<string, string> = {};
    if (search) params.q = search;
    if (categoryId) params.categoryId = categoryId;
    setSearchParams(params);
  };

  const totalPages = Math.ceil(totalCount / 20);

  return (
    <div>
      <form onSubmit={handleSearch} style={{ display: 'flex', gap: 8, marginBottom: 24 }}>
        <input
          type="text"
          placeholder="Поиск объявлений..."
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          style={{ flex: 1, padding: '10px 16px', borderRadius: 8, border: '1px solid #ddd', fontSize: 16 }}
        />
        <select
          value={categoryId || ''}
          onChange={(e) => {
            const params: Record<string, string> = {};
            if (search) params.q = search;
            if (e.target.value) params.categoryId = e.target.value;
            setSearchParams(params);
          }}
          style={{ padding: '10px 16px', borderRadius: 8, border: '1px solid #ddd' }}
        >
          <option value="">Все категории</option>
          {categories.map((c) => (
            <option key={c.id} value={c.id}>{c.name}</option>
          ))}
        </select>
        <button type="submit" style={btnStyle}>Найти</button>
      </form>

      {listings.length === 0 ? (
        <p style={{ textAlign: 'center', color: '#888', padding: 40 }}>Объявления не найдены</p>
      ) : (
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(280px, 1fr))', gap: 16 }}>
          {listings.map((l) => (
            <Link
              to={`/listing/${l.id}`}
              key={l.id}
              style={{ textDecoration: 'none', color: 'inherit', border: '1px solid #eee', borderRadius: 12, overflow: 'hidden', background: '#fff', boxShadow: '0 2px 8px rgba(0,0,0,0.06)' }}
            >
              <div style={{ height: 180, background: '#f5f5f5', display: 'flex', alignItems: 'center', justifyContent: 'center', color: '#bbb', fontSize: 14 }}>
                {l.imageUrls.length > 0
                  ? <img src={l.imageUrls[0]} alt={l.title} style={{ width: '100%', height: '100%', objectFit: 'cover' }} />
                  : 'Нет фото'}
              </div>
              <div style={{ padding: 16 }}>
                <h3 style={{ margin: '0 0 8px', fontSize: 16 }}>{l.title}</h3>
                <p style={{ margin: 0, fontWeight: 700, fontSize: 18, color: '#2563eb' }}>
                  {l.price.toLocaleString('ru-RU')} {l.currency}
                </p>
                <p style={{ margin: '8px 0 0', fontSize: 13, color: '#888' }}>
                  {l.category.name} · {l.location || 'Не указано'}
                </p>
              </div>
            </Link>
          ))}
        </div>
      )}

      {totalPages > 1 && (
        <div style={{ display: 'flex', justifyContent: 'center', gap: 8, marginTop: 24 }}>
          {page > 1 && (
            <button onClick={() => setSearchParams({ ...Object.fromEntries(searchParams), page: String(page - 1) })} style={btnStyle}>← Назад</button>
          )}
          <span style={{ padding: '8px 16px' }}>Стр. {page} из {totalPages}</span>
          {page < totalPages && (
            <button onClick={() => setSearchParams({ ...Object.fromEntries(searchParams), page: String(page + 1) })} style={btnStyle}>Далее →</button>
          )}
        </div>
      )}
    </div>
  );
}

const btnStyle: React.CSSProperties = {
  padding: '10px 20px',
  background: '#2563eb',
  color: '#fff',
  border: 'none',
  borderRadius: 8,
  cursor: 'pointer',
  fontSize: 14,
  fontWeight: 600,
};
