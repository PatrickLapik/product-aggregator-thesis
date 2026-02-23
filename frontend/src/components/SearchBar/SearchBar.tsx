'use client';

import * as React from 'react';
import './styles.css';
import { useDebouncer } from '@tanstack/react-pacer';
import { useGetAllProducts } from '@/api/products/products';
import { useProductsParams } from '../hooks/useProductsParams';
import Input from '../ui/Input/Input';
import ProductCard from '../ProductCard/ProductCard';
import Button from '../ui/Button/Button';
import { Search } from 'lucide-react';
import Row from '../ui/Row/Row';
import { useRouter } from 'next/navigation';

const SearchBar: React.FunctionComponent = () => {
  const {
    searchBar: [searchBar, setSearchBar],
  } = useProductsParams();

  const getProducts = useGetAllProducts(
    { search: searchBar, limit: 10 },
    { query: { enabled: false } },
  );
  const debouncedGetProducts = useDebouncer(getProducts.refetch, { wait: 500 });

  const router = useRouter();

  const handleSearchChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setSearchBar(e.target.value);
    if (e.target.value.length >= 3) debouncedGetProducts.maybeExecute();
  };

  const handleSearchSubmit = (e: React.FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    router.replace(`/products?search=${encodeURIComponent(searchBar)}&searchBar=${encodeURIComponent(searchBar)}`);
  };

  const searchResults = getProducts.data?.data.items || [];

  return (
    <div className="search-bar__component">
      <form onSubmit={handleSearchSubmit}>
        <Row>
          <Input
            type="text"
            placeholder="Otsi tooteid..."
            className="expand mobile"
            value={searchBar}
            onChange={handleSearchChange}
          />
          <Button
            type="submit"
            icon={Search}
            size="md"
            className="expand-mobile"
          >
            Otsi
          </Button>
        </Row>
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
