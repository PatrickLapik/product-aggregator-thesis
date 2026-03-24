'use client';

import { useGetCheckoutSummary } from '@/api/checkout/checkout';
import Block from '@/components/ui/Block/Block';
import Well from '@/components/ui/Well/Well';
import VendorComparisonCardList from '@/components/VendorComparisonCardList/VendorComparisonCardList';
import * as React from 'react';

const Checkout: React.FunctionComponent = () => {
  const { data, isLoading } = useGetCheckoutSummary({
    fetch: { credentials: 'include' },
  });

  const vendorSummaries = data?.data.vendorSummaries || [];

  return (
    <Block>
      <Well>
        <VendorComparisonCardList
          vendorComparisons={vendorSummaries}
          isLoading={isLoading}
        />
      </Well>
    </Block>
  );
};

export default Checkout;
