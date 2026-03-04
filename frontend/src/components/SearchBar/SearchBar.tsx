'use client';

import * as React from 'react';
import './styles.css';
import { useDebouncer } from '@tanstack/react-pacer';
import { useGetAllProducts } from '@/api/products/products';
import { useProductsParams } from '../hooks/useProductsParams';
import Input, { InputRef } from '../ui/Input/Input';
import Button from '../ui/Button/Button';
import { Loader2Icon, SearchIcon } from 'lucide-react';
import { useRouter } from 'next/navigation';
import { ProductSortableFields } from '@/api/model';
import clsx from 'clsx';
import SearchResults from './SearchResults';
import { keepPreviousData } from '@tanstack/react-query';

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

  const debouncedGetProducts = useDebouncer(getProducts.refetch, { wait: 500 });
  const router = useRouter();
  const searchRef = React.useRef<InputRef>(null);
  const containerRef = React.useRef<HTMLDivElement>(null);

  const handleSearchChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const value = e.target.value;
    setSearchBar(value);
    if (value.length >= MIN_SEARCH_LENGTH) {
      debouncedGetProducts.maybeExecute();
    }
  };

  const handleSearchSubmit = (e: React.SubmitEvent<HTMLFormElement>) => {
    e.preventDefault();
    searchRef.current?.blur();
    router.replace(
      `/products?search=${encodeURIComponent(searchBar)}&searchBar=${encodeURIComponent(searchBar)}&field=${ProductSortableFields.Importance}`,
    );
    props.onSubmit?.();
  };
  
  const handleProductClick = () => {
    searchRef.current?.blur();
    props.onSubmit?.();
  };

  const searchResults =
    getProducts.error == null &&
    getProducts.data?.data &&
    'items' in getProducts.data.data
      ? getProducts.data.data.items
      : [];
  const isFetching = getProducts.isFetching;
  const hasSearched = searchBar.length >= MIN_SEARCH_LENGTH;
  const noResults = hasSearched && !isFetching && searchResults.length === 0;

  return (
    <div
      ref={containerRef}
      className={clsx('search-bar__component', props.className)}
    >
      <form onSubmit={handleSearchSubmit}>
        <div className="search-bar__input">
          <Input
            ref={searchRef}
            id="search-input"
            type="text"
            placeholder="Ctrl+K Otsi tooteid..."
            className="expand mobile"
            value={searchBar}
            onChange={handleSearchChange}
          />
          <Button
            type="submit"
            leftIcon={isFetching ? Loader2Icon : SearchIcon}
            size="md"
          />
        </div>
      </form>

      {hasSearched && (
        <SearchResults
          results={searchResults}
          isFetching={isFetching}
          noResults={noResults}
          onResultClick={handleProductClick}
        />
      )}
    </div>
  );
};

export default SearchBar;
