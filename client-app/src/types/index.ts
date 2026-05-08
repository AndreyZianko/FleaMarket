export interface Category {
  id: number;
  name: string;
  description: string | null;
  listingCount: number;
}

export interface Listing {
  id: number;
  title: string;
  description: string;
  price: number;
  imageUrl: string | null;
  sellerName: string;
  sellerEmail: string;
  status: 'Active' | 'Sold' | 'Expired';
  createdAt: string;
  categoryId: number;
  categoryName: string;
}

export interface CreateListingDto {
  title: string;
  description: string;
  price: number;
  imageUrl?: string;
  sellerName: string;
  sellerEmail: string;
  categoryId: number;
}
