'use client';

import * as React from 'react';
import Input, { InputRef } from '../ui/Input/Input';
import Button from '../ui/Button/Button';
import { SearchIcon } from 'lucide-react';
import clsx from 'clsx';
import SearchResults from './SearchResults';
import { ProductListItem } from '@/api/model';

interface SearchInputProps {
  value: string;
  onChange: (value: string) => void;
  onSubmit: () => void;
  onResultClick: () => void;
  results: ProductListItem[];
  isFetching: boolean;
  className?: string;
}

export const SearchInput: React.FunctionComponent<SearchInputProps> = ({
  value,
  onChange,
  onSubmit,
  onResultClick,
  results,
  isFetching,
  className,
}) => {
  const [isFocused, setIsFocused] = React.useState(false);
  const searchRef = React.useRef<InputRef>(null);
  const containerRef = React.useRef<HTMLDivElement>(null);

  const handleSubmit = (e: React.SubmitEvent<HTMLFormElement>) => {
    e.preventDefault();
    searchRef.current?.blur();
    setIsFocused(false);
    onSubmit();
  };

  const handleResultClick = () => {
    searchRef.current?.blur();
    setIsFocused(false);
    onResultClick();
  };

  const handleKeyDown = (e: React.KeyboardEvent<HTMLDivElement>) => {
    if (!isFocused) return;

    if (e.key === 'ArrowDown' || e.key === 'ArrowUp') {
      e.preventDefault();

      const elements = Array.from(
        containerRef.current?.querySelectorAll<HTMLElement>(
          'input#search-input, a.product__search-result'
        ) || []
      );

      if (elements.length === 0) return;

      const currentIndex = elements.indexOf(document.activeElement as HTMLElement);
      
      if (e.key === 'ArrowDown') {
        const nextIndex = currentIndex < elements.length - 1 ? currentIndex + 1 : 0;
        elements[nextIndex]?.focus();
      } else if (e.key === 'ArrowUp') {
        // If not found in elements, default to first (0), so Up goes to last
        const prevIndex = currentIndex > 0 ? currentIndex - 1 : elements.length - 1;
        elements[prevIndex]?.focus();
      }
    } else if (e.key === 'Escape') {
      e.preventDefault();
      setIsFocused(false);
      searchRef.current?.blur();
    }
  };

  return (
    <div
      ref={containerRef}
      className={clsx('search-bar__component', className)}
      onKeyDown={handleKeyDown}
      onBlur={(e) => {
        if (!e.currentTarget.contains(e.relatedTarget as Node)) {
          setIsFocused(false);
        }
      }}
    >
      <form onSubmit={handleSubmit}>
        <div className="search-bar__input">
          <Input
            ref={searchRef}
            id="search-input"
            type="search"
            placeholder="Ctrl+K Otsi tooteid..."
            className="expand mobile"
            value={value}
            autoComplete="off"
            onChange={(e) => onChange(e.target.value)}
            onFocus={() => setIsFocused(true)}
          />
          <Button
            type="submit"
            isLoading={isFetching}
            leftIcon={SearchIcon}
            size="md"
          />
        </div>
      </form>

      {isFocused && (
        <SearchResults
          results={results}
          isFetching={isFetching}
          searchTerm={value}
          onResultClick={handleResultClick}
        />
      )}
    </div>
  );
};

export default SearchInput;