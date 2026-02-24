'use client';

import * as React from 'react';
import './styles.css';
import { useDebouncer } from '@tanstack/react-pacer';
import { useGetAllProducts } from '@/api/products/products';
import { useProductsParams } from '../hooks/useProductsParams';
import Input, { InputRef } from '../ui/Input/Input';
import ProductCard from '../ProductCard/ProductCard';
import Button from '../ui/Button/Button';
import { SearchIcon } from 'lucide-react';
import { useRouter } from 'next/navigation';
import { keepPreviousData } from '@tanstack/react-query';
import { ProductSortableFields } from '@/api/model';

const SearchBar: React.FunctionComponent = () => {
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

  const handleSearchChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setSearchBar(e.target.value);
    if (e.target.value.length >= 3) debouncedGetProducts.maybeExecute();
  };

  const handleSearchSubmit = (e: React.SubmitEvent<HTMLFormElement>) => {
    e.preventDefault();
    searchRef.current?.blur();
    router.replace(
      `/products?search=${encodeURIComponent(searchBar)}&searchBar=${encodeURIComponent(searchBar)}&field=${ProductSortableFields.Importance}`,
    );
  };

  const handleKeyDown = (e: KeyboardEvent) => {
    if (e.key === 'k' && e.ctrlKey) {
      e.preventDefault();
      searchRef.current?.focus();
      searchRef.current?.select();
    }
  };

  React.useEffect(() => {
    window.addEventListener('keydown', handleKeyDown);

    return () => {
      window.removeEventListener('keydown', handleKeyDown);
    };
  }, []);

  const searchResults = getProducts.data?.data.items || [];

  return (
    <div className="search-bar__component">
      <form onSubmit={handleSearchSubmit}>
        <div className='search-bar__input'>
          <Input
            ref={searchRef}
            id="search-input"
            onClick={() => searchRef.current?.select()}
            type="text"
            placeholder="Ctrl+K Otsi tooteid..."
            className="expand mobile"
            value={searchBar}
            onChange={handleSearchChange}
          />
          <Button type="submit" icon={SearchIcon} size="md" />
        </div>
      </form>
      {searchResults.length > 0 && (
        <div className="search-bar__results__container">
          <div className="search-bar__results">
            {searchResults.map((product) => (
              <ProductCard.SearchResult
                key={product.imageUrl}
                product={product}
              />
            ))}
          </div>
        </div>
      )}
    </div>
  );
};

export default SearchBar;
