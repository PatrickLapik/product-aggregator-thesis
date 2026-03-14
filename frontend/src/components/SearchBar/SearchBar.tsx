'use client';

import * as React from 'react';
import './styles.css';
import { useDebouncer } from '@tanstack/react-pacer';
import { useGetAllProducts } from '@/api/products/products';
import { useProductsParams } from '../hooks/useProductsParams';
import { useRouter } from 'next/navigation';
import { ProductSortableFields } from '@/api/model';
import { keepPreviousData } from '@tanstack/react-query';
import SearchInput from './SearchInput';

const MIN_SEARCH_LENGTH = 3;

interface SearchBarProps extends React.HTMLAttributes<HTMLDivElement> {
  onSubmit?: () => void;
}

export const SearchBar: React.FunctionComponent<SearchBarProps> = (props) => {
  const {
    searchBar: [searchBar, setSearchBar],
  } = useProductsParams();

  const getProducts = useGetAllProducts(
    { search: searchBar, field: ProductSortableFields.Importance, limit: 10 },
    { query: { enabled: false, placeholderData: keepPreviousData } },
  );

  const debouncedGetProducts = useDebouncer(getProducts.refetch, {
    wait: 700,
    enabled: searchBar.length >= MIN_SEARCH_LENGTH,
  });
  const router = useRouter();

  const handleSearchChange = (value: string) => {
    setSearchBar(value);
    debouncedGetProducts.maybeExecute();
  };

  const handleSearchSubmit = () => {
    router.replace(
      `/products?search=${encodeURIComponent(searchBar)}&searchBar=${encodeURIComponent(searchBar)}&field=${ProductSortableFields.Importance}`,
    );
    props.onSubmit?.();
  };

  const handleProductClick = () => {
    props.onSubmit?.();
  };

  const searchResults =
    getProducts.error == null &&
    getProducts.data?.data &&
    'items' in getProducts.data.data
      ? getProducts.data.data.items
      : [];

  return (
    <SearchInput
      value={searchBar}
      onChange={handleSearchChange}
      onSubmit={handleSearchSubmit}
      onResultClick={handleProductClick}
      results={searchResults}
      isFetching={getProducts.isFetching}
      className={props.className}
    />
  );
};

export default SearchBar;
