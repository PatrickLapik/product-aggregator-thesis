'use client';

import Pagination from '@/components/ui/Pagination/Pagination';
import SelectDropdown from '@/components/ui/SelectDropdown/SelectDropdown';
import * as React from 'react';
import './styles.css';

interface PaginationBarProps {
  page: number;
  totalPages: number;
  onPageChange: (page: number) => void;
}

const PaginationBar: React.FunctionComponent<PaginationBarProps> = ({
  page,
  totalPages,
  onPageChange,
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
      </div>
      <div ref={sentinelRef} className="pagination-bar__sentinel" />
    </React.Fragment>
  );
};

export default PaginationBar;
