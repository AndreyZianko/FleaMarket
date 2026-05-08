const API_BASE = 'http://localhost:5139/api';

async function request<T>(url: string, options?: RequestInit): Promise<T> {
  const token = localStorage.getItem('token');
  const headers: Record<string, string> = {
    'Content-Type': 'application/json',
    ...(token ? { Authorization: `Bearer ${token}` } : {}),
  };

  const res = await fetch(`${API_BASE}${url}`, { ...options, headers });
  if (!res.ok) {
    const text = await res.text();
    throw new Error(text || res.statusText);
  }
  return res.json();
}

export interface AuthResponse {
  token: string;
  userId: string;
  userName: string;
}

export interface Listing {
  id: string;
  title: string;
  description: string;
  price: number;
  currency: string;
  status: string;
  location: string | null;
  createdAt: string;
  updatedAt: string | null;
  seller: { id: string; userName: string; avatarUrl: string | null };
  category: { id: number; name: string };
  imageUrls: string[];
}

export interface PagedResponse<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
}

export interface Category {
  id: number;
  name: string;
}

export const api = {
  register: (userName: string, email: string, password: string) =>
    request<AuthResponse>('/auth/register', {
      method: 'POST',
      body: JSON.stringify({ userName, email, password }),
    }),

  login: (email: string, password: string) =>
    request<AuthResponse>('/auth/login', {
      method: 'POST',
      body: JSON.stringify({ email, password }),
    }),

  getListings: (page = 1, pageSize = 20) =>
    request<PagedResponse<Listing>>(`/listings?page=${page}&pageSize=${pageSize}`),

  searchListings: (params: {
    q?: string;
    categoryId?: number;
    minPrice?: number;
    maxPrice?: number;
    page?: number;
  }) => {
    const sp = new URLSearchParams();
    if (params.q) sp.set('q', params.q);
    if (params.categoryId) sp.set('categoryId', String(params.categoryId));
    if (params.minPrice) sp.set('minPrice', String(params.minPrice));
    if (params.maxPrice) sp.set('maxPrice', String(params.maxPrice));
    sp.set('page', String(params.page || 1));
    return request<PagedResponse<Listing>>(`/listings/search?${sp}`);
  },

  getListing: (id: string) => request<Listing>(`/listings/${id}`),

  createListing: (data: {
    title: string;
    description: string;
    price: number;
    categoryId: number;
    location?: string;
    imageUrls?: string[];
  }) =>
    request<Listing>('/listings', {
      method: 'POST',
      body: JSON.stringify(data),
    }),

  deleteListing: (id: string) =>
    request<void>(`/listings/${id}`, { method: 'DELETE' }),

  getCategories: () => request<Category[]>('/categories'),
};
