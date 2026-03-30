'use client';

import { useGetCheckoutSummary } from '@/api/checkout/checkout';
import VendorComparisonCarousel from '@/components/VendorComparisonCarousel/VendorComparisonCarousel';
import Block from '@/components/ui/Block/Block';
import Well from '@/components/ui/Well/Well';
import * as React from 'react';

const Checkout: React.FunctionComponent = () => {
  const { data, isLoading } = useGetCheckoutSummary({
    fetch: { credentials: 'include' },
  });
  const summary = data?.data ?? { vendorSummaries: [], cartItems: [] };

  return (
    <React.Fragment>
      <Block>
        <Well direction="column">
          <h1>Hinna võrdlus</h1>
          <VendorComparisonCarousel summary={summary} isLoading={isLoading} />
        </Well>
      </Block>
    </React.Fragment>
  );
};

export default Checkout;
