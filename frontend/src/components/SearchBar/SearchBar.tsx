'use client';

import * as React from 'react';
import './styles.css';
import { useDebouncer } from '@tanstack/react-pacer';
import { useGetAllProducts } from '@/api/products/products';
import { useProductsParams } from '../hooks/useProductsParams';
import Input, { InputRef } from '../ui/Input/Input';
import ProductCard from '../ProductCard/ProductCard';
import Button from '../ui/Button/Button';
import { Loader2Icon, SearchIcon } from 'lucide-react';
import { useRouter } from 'next/navigation';
import { keepPreviousData } from '@tanstack/react-query';
import { ProductSortableFields } from '@/api/model';
import clsx from 'clsx';

const MIN_SEARCH_LENGTH = 3;

export const SearchBar: React.FC<React.HTMLAttributes<HTMLDivElement>> = (
  props,
) => {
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
  const [isOpen, setIsOpen] = React.useState(false);

  const handleSearchChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const value = e.target.value;
    setSearchBar(value);
    if (value.length >= MIN_SEARCH_LENGTH) {
      setIsOpen(true);
      debouncedGetProducts.maybeExecute();
    } else {
      setIsOpen(false);
    }
  };

  const handleSearchSubmit = (e: React.SubmitEvent<HTMLFormElement>) => {
    e.preventDefault();
    setIsOpen(false);
    searchRef.current?.blur();
    router.replace(
      `/products?search=${encodeURIComponent(searchBar)}&searchBar=${encodeURIComponent(searchBar)}&field=${ProductSortableFields.Importance}`,
    );
  };

  React.useEffect(() => {
    const handleClickOutside = (e: MouseEvent) => {
      if (
        containerRef.current &&
        !containerRef.current.contains(e.target as Node)
      ) {
        setIsOpen(false);
      }
    };
    document.addEventListener('mousedown', handleClickOutside);
    return () => document.removeEventListener('mousedown', handleClickOutside);
  }, []);

  React.useEffect(() => {
    const handleKeyDown = (e: KeyboardEvent) => {
      if (e.key === 'k' && e.ctrlKey) {
        e.preventDefault();
        searchRef.current?.focus();
        searchRef.current?.select();
      }
      if (e.key === 'Escape') {
        setIsOpen(false);
        searchRef.current?.blur();
      }
    };
    window.addEventListener('keydown', handleKeyDown);
    return () => window.removeEventListener('keydown', handleKeyDown);
  }, []);

  const searchResults = getProducts.data?.data.items || [];
  const isFetching = getProducts.isFetching;
  const hasSearched = searchBar.length >= MIN_SEARCH_LENGTH;
  const showResults = isOpen && hasSearched;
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
            onFocus={() => hasSearched && setIsOpen(true)}
          />
          <Button
            type="submit"
            icon={isFetching ? Loader2Icon : SearchIcon}
            size="md"
          />
        </div>
      </form>

      {showResults && (
        <div className="search-bar__results__container">
          <div
            className={clsx(
              'search-bar__results',
              isFetching && 'search-bar__results--fetching',
            )}
          >
            {noResults ? (
              <div className="search-bar__empty">Tulemusi ei leitud</div>
            ) : (
              searchResults.map((product) => (
                <ProductCard.SearchResult
                  key={product.imageUrl}
                  product={product}
                  onClick={() => setIsOpen(false)}
                />
              ))
            )}
          </div>
        </div>
      )}
    </div>
  );
};

export default SearchBar;
