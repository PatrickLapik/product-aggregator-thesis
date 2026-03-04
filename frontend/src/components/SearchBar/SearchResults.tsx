import * as React from 'react';
import clsx from 'clsx';
import { ProductListItem } from '@/api/model';
import ProductCard from '../ProductCard/ProductCard';

interface SearchResultsProps {
  results: ProductListItem[];
  isFetching: boolean;
  noResults: boolean;
  onResultClick: () => void;
}

const SearchResults: React.FunctionComponent<SearchResultsProps> = ({
  results,
  isFetching,
  noResults,
  onResultClick,
}) => {
  return (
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
