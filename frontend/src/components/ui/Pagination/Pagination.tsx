'use client';

import * as React from 'react';
import Button from '../Button/Button';
import './styles.css';
import { ArrowLeft, ArrowRight } from 'lucide-react';

interface PaginationContextValue {
  page: number;
  totalPages: number;
  onPageChange: (page: number) => void;
}

const PaginationContext = React.createContext<PaginationContextValue | null>(
  null,
);

function usePaginationContext() {
  const ctx = React.useContext(PaginationContext);
  if (!ctx)
    throw new Error(
      'Pagination compound components must be used within <Pagination>',
    );
  return ctx;
}

type PaginationComponent = React.FunctionComponent<PaginationProps> & {
  NextPage: React.FunctionComponent;
  PreviousPage: React.FunctionComponent;
  PageButtons: React.FunctionComponent<PageButtonsProps>;
};

interface PaginationProps extends React.PropsWithChildren {
  page: number;
  totalPages: number;
  onPageChange: (page: number) => void;
}

interface PageButtonsProps {
  maxVisible?: number;
}

function getPageRange(
  current: number,
  total: number,
  maxVisible: number,
): (number | '…')[] {
  if (total <= 1) return [1];

  if (total <= maxVisible) {
    return Array.from({ length: total }, (_, i) => i + 1);
  }

  const sides = Math.floor((maxVisible - 3) / 2);
  const pages = new Set<number>();

  pages.add(1);
  pages.add(total);

  for (
    let i = Math.max(2, current - sides);
    i <= Math.min(total - 1, current + sides);
    i++
  ) {
    pages.add(i);
  }

  const sorted = [...pages].sort((a, b) => a - b);
  const result: (number | '…')[] = [];

  for (let i = 0; i < sorted.length; i++) {
    if (i > 0 && sorted[i] - sorted[i - 1] > 1) {
      result.push('…');
    }
    result.push(sorted[i]);
  }

  return result;
}

const Pagination: PaginationComponent = (props) => {
  return (
    <PaginationContext.Provider value={{ ...props }}>
      <Pagination.PageButtons />
    </PaginationContext.Provider>
  );
};

const PageButtons: React.FunctionComponent<PageButtonsProps> = ({
  maxVisible = 7,
}) => {
  const { page, totalPages, onPageChange } = usePaginationContext();

  const range = getPageRange(page, totalPages, maxVisible);

  return (
    <nav aria-label="Pagination" className="pagination">
      <Pagination.PreviousPage />
      {range.map((item, i) =>
        item === '…' ? (
          <span
            key={`ellipsis-${i}`}
            className="pagination__elipsis"
            aria-hidden
          >
            …
          </span>
        ) : (
          <button
            key={item}
            onClick={() => onPageChange(item)}
            className="pagination__button"
            aria-current={item === page ? 'page' : undefined}
            disabled={item === page}
          >
            {item}
          </button>
        ),
      )}
      <span className="pagination__mobile-indicator">
        <input
          className="pagination__mobile-input"
          onBlur={(e) => onPageChange(Number(e.target.value))}
          onKeyDown={(e) =>
            e.key === 'Enter' && onPageChange(Number(e.currentTarget.value))
          }
          defaultValue={page}
          type="number"
          min="1"
          max={totalPages}
        />{' '}
        / {totalPages}
      </span>
      <Pagination.NextPage />
    </nav>
  );
};

const NextPage: React.FunctionComponent = () => {
  const { page, totalPages, onPageChange } = usePaginationContext();

  return (
    <Button
      leftIcon={ArrowRight}
      onClick={() => onPageChange(page + 1)}
      disabled={page >= totalPages}
      aria-label="Järgmine leht"
      size="sm"
      className="pagination__next-prev"
      theme="ghost"
    />
  );
};

const PreviousPage: React.FunctionComponent = () => {
  const { page, totalPages, onPageChange } = usePaginationContext();
  void totalPages;
  return (
    <Button
      leftIcon={ArrowLeft}
      onClick={() => onPageChange(page - 1)}
      disabled={page <= 1}
      className="pagination__next-prev"
      aria-label="Eelmine leht"
      size="sm"
      theme="ghost"
    />
  );
};

Pagination.NextPage = NextPage;
Pagination.PreviousPage = PreviousPage;
Pagination.PageButtons = PageButtons;

export default Pagination;
