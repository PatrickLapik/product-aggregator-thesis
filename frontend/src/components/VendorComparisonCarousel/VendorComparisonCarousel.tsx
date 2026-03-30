'use client';

import * as React from 'react';
import { type CheckoutSummary } from '@/api/model';
import VendorComparisonCard from '../VendorComparisonCard/VendorComparisonCard';
import Carousel from '../ui/Carousel/Carousel';
import Row from '../ui/Row/Row';
import VendorTable from '../VendorTable/VendorTable';

interface CheckoutComparisonTableProps {
  summary: CheckoutSummary;
  isLoading?: boolean;
}

const VendorComparisonCarousel: React.FunctionComponent<
  CheckoutComparisonTableProps
> = ({ summary, isLoading }) => {
  return (
    <Carousel slideCount={3}>
      {!isLoading
        ? summary.vendorSummaries.map((vendor) => (
            <Row key={vendor.vendorId}>
              <VendorComparisonCard vendor={vendor} />
              <VendorTable
                vendorSummary={vendor}
                cartItems={summary.cartItems}
              />
            </Row>
          ))
        : Array.from({ length: 5 }).map((_, i) => (
            <Row key={i}>
              <VendorComparisonCard.Skeleton />
              <VendorTable.Skeleton rowCount={6} />
            </Row>
          ))}
    </Carousel>
  );
};

export default VendorComparisonCarousel;
