'use client';

import ProductCard from '@/components/ProductCard/ProductCard';
import Block from '@/components/ui/Block/Block';
import ItemGrid from '@/components/ui/ItemGrid/ItemGrid';
import Separator from '@/components/ui/Separator/Separator';
import Well from '@/components/ui/Well/Well';
import * as React from 'react';
import ProductsList from '@/components/ProductsList/ProductsList';
import { useProductsPageParams } from '@/components/hooks/useProductsPageParams';
import FilteringSorting from '@/components/FilteringSorting/FilteringSorting';

const Products: React.FunctionComponent = () => {
  const {
    limit: [limit],
  } = useProductsPageParams();

  return (
    <React.Fragment>
      <Block>
        <Well direction="column" gap="lg">
          <FilteringSorting />
          <Separator text="Tooted" />
          <React.Suspense
            fallback={
              <ItemGrid minItemWidth="280px">
                {Array.from({ length: limit }).map((_, i) => (
                  <ProductCard.Skeleton key={i} />
                ))}
              </ItemGrid>
            }
          >
            <ProductsList />
          </React.Suspense>
        </Well>
      </Block>
    </React.Fragment>
  );
};

export default Products;
