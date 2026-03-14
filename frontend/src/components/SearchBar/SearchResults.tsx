import * as React from 'react';
import clsx from 'clsx';
import { ProductListItem } from '@/api/model';
import ProductCard from '../ProductCard/ProductCard';

interface SearchResultsProps {
  results: ProductListItem[];
  isFetching: boolean;
  searchTerm: string;
  onResultClick: () => void;
}

const MIN_SEARCH_LENGTH = 3;

const SearchResults: React.FunctionComponent<SearchResultsProps> = ({
  results,
  isFetching,
  searchTerm,
  onResultClick,
}) => {
  const hasSearched = searchTerm.length >= MIN_SEARCH_LENGTH;

  if (!hasSearched && results.length === 0 && !isFetching) {
    return null;
  }

  const noResults = hasSearched && !isFetching && results.length === 0;

  return (
    <div className="search-bar__results__container">
      <div
        className={clsx(
          'search-bar__results',
          isFetching && 'search-bar__results--fetching',
        )}
      >
        {isFetching && results.length === 0 ? (
          <>
            <ProductCard.SearchResult.Skeleton />
            <ProductCard.SearchResult.Skeleton />
            <ProductCard.SearchResult.Skeleton />
            <ProductCard.SearchResult.Skeleton />
          </>
        ) : noResults ? (
          <div className="search-bar__empty">Tulemusi ei leitud</div>
        ) : (
          results.map((product) => (
            <ProductCard.SearchResult
              key={product.productId}
              product={product}
              onClick={onResultClick}
            />
          ))
        )}
      </div>
    </div>
  );
};

export default SearchResults;
