'use client';

import Pagination from '@/components/ui/Pagination/Pagination';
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

  return (
    <React.Fragment>
      <div className="pagination-bar">
        <Pagination
          page={page}
          totalPages={totalPages}
          onPageChange={onPageChange}
        />
      </div>
    </React.Fragment>
  );
};

export default PaginationBar;
