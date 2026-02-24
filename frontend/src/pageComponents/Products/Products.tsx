'use client';

import Block from '@/components/ui/Block/Block';
import Separator from '@/components/ui/Separator/Separator';
import Well from '@/components/ui/Well/Well';
import * as React from 'react';
import ProductsList from '@/components/ProductsList/ProductsList';
import FilteringSorting from '@/components/FilteringSorting/FilteringSorting';

const Products: React.FunctionComponent = () => {
  return (
    <React.Suspense>
      <Block>
        <Well direction="column" gap="lg">
          <FilteringSorting />
          <Separator text="Tooted" />
          <React.Suspense fallback={<ProductsList.Skeleton />}>
            <ProductsList />
          </React.Suspense>
        </Well>
      </Block>
    </React.Suspense>
  );
};

export default Products;
