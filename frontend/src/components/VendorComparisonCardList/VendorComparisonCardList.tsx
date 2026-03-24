'use client';

import * as React from 'react';
import './styles.css';
import { VendorSummary } from '@/api/model';
import VendorComparisonCard from '../VendorComparisonCard/VendorComparisonCard';

interface VendorComparisonCardProps {
  vendorComparisons: VendorSummary[];
}

const VendorComparisonCardList: React.FunctionComponent<
  VendorComparisonCardProps
> = ({ vendorComparisons }) => {
  return (
    <div className="vendor-comparison-card-list">
      {vendorComparisons.map((vendor) => (
        <VendorComparisonCard key={vendor.vendorName} vendor={vendor} />
      ))}
    </div>
  );
};

export default VendorComparisonCardList;
