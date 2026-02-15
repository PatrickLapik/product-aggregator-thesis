'use client';

import Pagination from '@/components/ui/Pagination/Pagination';
import SelectDropdown from '@/components/ui/SelectDropdown/SelectDropdown';
import * as React from 'react';
import './styles.css';

interface PaginationBarProps {
  page: number;
  totalPages: number;
  limit: number;
  onPageChange: (page: number) => void;
  onLimitChange: (limit: number) => void;
}

const DEFAULT_LIMIT_OPTIONS = [
  { label: '20', value: 20 },
  { label: '50', value: 50 },
  { label: '100', value: 100 },
];

const PaginationBar: React.FunctionComponent<PaginationBarProps> = ({
  page,
  totalPages,
  limit,
  onPageChange,
  onLimitChange,
}) => {
  const sentinelRef = React.useRef<HTMLDivElement>(null);
  const barRef = React.useRef<HTMLDivElement>(null);

  React.useEffect(() => {
    const sentinel = sentinelRef.current;
    const bar = barRef.current;
    if (!sentinel || !bar) return;

    const observer = new IntersectionObserver(
      ([entry]) => {
        bar.classList.toggle('is-stuck', !entry.isIntersecting);
      },
      { threshold: 0 },
    );

    observer.observe(sentinel);
    return () => observer.disconnect();
  }, []);

  return (
    <React.Fragment>
      <div ref={barRef} className="pagination-bar">
        <Pagination
          page={page}
          totalPages={totalPages}
          onPageChange={onPageChange}
        />
        <SelectDropdown
          options={DEFAULT_LIMIT_OPTIONS}
          placeholder="Toodet lehel"
          value={limit}
          onChange={(e) => onLimitChange(Number(e.target.value))}
        />
      </div>
      <div ref={sentinelRef} className="pagination-bar__sentinel" />
    </React.Fragment>
  );
};

export default PaginationBar;
