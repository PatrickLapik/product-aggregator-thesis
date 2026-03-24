'use client';

import { useGetCheckoutSummary } from '@/api/checkout/checkout';
import CheckoutComparisonTable from '@/components/CheckoutComparisonTable/CheckoutComparisonTable';
import Block from '@/components/ui/Block/Block';
import Well from '@/components/ui/Well/Well';
import VendorComparisonCardList from '@/components/VendorComparisonCardList/VendorComparisonCardList';
import * as React from 'react';

const Checkout: React.FunctionComponent = () => {
  const { data, isLoading } = useGetCheckoutSummary({
    fetch: { credentials: 'include' },
  });
  const summary = data?.data ?? { vendorSummaries: [], cartItems: [] };
  const vendorSummaries = summary?.vendorSummaries ?? [];

  return (
    <React.Fragment>
      <Block>
        <Well>
          <VendorComparisonCardList
            vendorComparisons={vendorSummaries}
            isLoading={isLoading}
          />
        </Well>
        <Well>
          <CheckoutComparisonTable summary={summary} />
        </Well>
      </Block>
    </React.Fragment>
  );
};

export default Checkout;
