'use client';

import { useGetCheckoutSummary } from '@/api/checkout/checkout';
import CheckoutComparisonTable from '@/components/CheckoutComparisonTable/CheckoutComparisonTable';
import Block from '@/components/ui/Block/Block';
import Carousel from '@/components/ui/Carousel/Carousel';
import Well from '@/components/ui/Well/Well';
import VendorComparisonCard from '@/components/VendorComparisonCard/VendorComparisonCard';
import * as React from 'react';

const Checkout: React.FunctionComponent = () => {
  const { data, isLoading } = useGetCheckoutSummary({
    fetch: { credentials: 'include' },
  });
  const summary = data?.data ?? { vendorSummaries: [], cartItems: [] };
  const vendorSummaries = summary.vendorSummaries;

  return (
    <React.Fragment>
      <Block>
        <Well direction="column">
          <h1>Hinna võrdlus</h1>
          <Carousel slideCount={4}>
            {isLoading
              ? Array.from({ length: 5 }).map((_, index) => (
                  <VendorComparisonCard.Skeleton key={index} />
                ))
              : vendorSummaries.map((vendorSummary) => (
                  <VendorComparisonCard
                    vendor={vendorSummary}
                    key={vendorSummary.vendorId}
                  />
                ))}
          </Carousel>
        </Well>
        <Well>
          <CheckoutComparisonTable summary={summary} />
        </Well>
      </Block>
    </React.Fragment>
  );
};

export default Checkout;
