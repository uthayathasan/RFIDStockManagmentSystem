export interface Customer {
  id: number;
  code: string;
  name: string;
  contactPerson?: string;
  email?: string;
  phone?: string;
  address?: string;
  city?: string;
  country?: string;
  creditLimit?: number;
  paymentTerms?: string;
  isActive: boolean;
  createdAt: string;
}

export interface CreateCustomerRequest {
  code: string;
  name: string;
  contactPerson?: string;
  email?: string;
  phone?: string;
  address?: string;
  city?: string;
  country?: string;
  creditLimit?: number;
  paymentTerms?: string;
}

export interface UpdateCustomerRequest {
  name: string;
  contactPerson?: string;
  email?: string;
  phone?: string;
  address?: string;
  city?: string;
  country?: string;
  creditLimit?: number;
  paymentTerms?: string;
  isActive: boolean;
}
