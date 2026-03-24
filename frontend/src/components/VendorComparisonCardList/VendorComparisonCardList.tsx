'use client';

import * as React from 'react';
import './styles.css';
import { VendorSummary } from '@/api/model';
import VendorComparisonCard from '../VendorComparisonCard/VendorComparisonCard';

interface VendorComparisonCardProps {
  vendorComparisons: VendorSummary[];
  isLoading?: boolean;
}

const VendorComparisonCardList: React.FunctionComponent<
  VendorComparisonCardProps
> = ({ vendorComparisons, isLoading }) => {
    
  return (
    <div className="vendor-comparison-card-list">
      {!isLoading ? (
        vendorComparisons.map((vendor) => (
          <VendorComparisonCard key={vendor.vendorName} vendor={vendor} />
        ))
      ) : (
        Array.from({ length: 4 }, (_, i) => (
          <VendorComparisonCard.Skeleton key={i} />
        ))
      )}
    </div>
  );
};

export default VendorComparisonCardList;
