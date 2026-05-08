import axios from 'axios';
import type { Category, Listing, CreateListingDto } from '../types';

const api = axios.create({ baseURL: '/api' });

export const getCategories = (): Promise<Category[]> =>
  api.get<Category[]>('/categories').then(r => r.data);

export const getListings = (params?: {
  categoryId?: number;
  search?: string;
  status?: string;
}): Promise<Listing[]> =>
  api.get<Listing[]>('/listings', { params }).then(r => r.data);

export const getListing = (id: number): Promise<Listing> =>
  api.get<Listing>(`/listings/${id}`).then(r => r.data);

export const createListing = (dto: CreateListingDto): Promise<Listing> =>
  api.post<Listing>('/listings', dto).then(r => r.data);

export const deleteListing = (id: number): Promise<void> =>
  api.delete(`/listings/${id}`).then(() => undefined);
