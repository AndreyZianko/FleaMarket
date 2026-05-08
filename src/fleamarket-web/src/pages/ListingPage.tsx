import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { api, Listing } from '../api';
import { useAuth } from '../AuthContext';

export default function ListingPage() {
  const { id } = useParams<{ id: string }>();
  const [listing, setListing] = useState<Listing | null>(null);
  const [error, setError] = useState('');
  const { userId } = useAuth();
  const navigate = useNavigate();

  useEffect(() => {
    if (id) {
      api.getListing(id).then(setListing).catch(() => setError('Объявление не найдено'));
    }
  }, [id]);

  if (error) return <p style={{ color: 'red', textAlign: 'center' }}>{error}</p>;
  if (!listing) return <p style={{ textAlign: 'center' }}>Загрузка...</p>;

  const isOwner = userId === listing.seller.id;

  return (
    <div style={{ maxWidth: 800, margin: '0 auto' }}>
      <div style={{ background: '#f5f5f5', borderRadius: 12, height: 400, display: 'flex', alignItems: 'center', justifyContent: 'center', marginBottom: 24, overflow: 'hidden' }}>
        {listing.imageUrls.length > 0
          ? <img src={listing.imageUrls[0]} alt={listing.title} style={{ width: '100%', height: '100%', objectFit: 'contain' }} />
          : <span style={{ color: '#bbb' }}>Нет фото</span>}
      </div>

      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'start', gap: 24 }}>
        <div style={{ flex: 1 }}>
          <h1 style={{ margin: '0 0 8px', fontSize: 28 }}>{listing.title}</h1>
          <p style={{ fontSize: 24, fontWeight: 700, color: '#2563eb', margin: '0 0 16px' }}>
            {listing.price.toLocaleString('ru-RU')} {listing.currency}
          </p>

          <div style={{ display: 'flex', gap: 16, marginBottom: 16, fontSize: 14, color: '#666' }}>
            <span>📁 {listing.category.name}</span>
            {listing.location && <span>📍 {listing.location}</span>}
            <span>📅 {new Date(listing.createdAt).toLocaleDateString('ru-RU')}</span>
          </div>

          <div style={{ background: '#f9f9f9', padding: 16, borderRadius: 8, marginBottom: 24 }}>
            <h3 style={{ margin: '0 0 8px' }}>Описание</h3>
            <p style={{ margin: 0, whiteSpace: 'pre-wrap', lineHeight: 1.6 }}>{listing.description}</p>
          </div>

          <div style={{ padding: 16, border: '1px solid #eee', borderRadius: 8 }}>
            <h3 style={{ margin: '0 0 8px' }}>Продавец</h3>
            <p style={{ margin: 0, fontWeight: 600 }}>{listing.seller.userName}</p>
          </div>
        </div>
      </div>

      {isOwner && (
        <div style={{ marginTop: 24, display: 'flex', gap: 12 }}>
          <button
            onClick={async () => {
              if (confirm('Удалить это объявление?')) {
                await api.deleteListing(listing.id);
                navigate('/');
              }
            }}
            style={{ padding: '10px 20px', background: '#ef4444', color: '#fff', border: 'none', borderRadius: 8, cursor: 'pointer' }}
          >
            Удалить
          </button>
        </div>
      )}
    </div>
  );
}
