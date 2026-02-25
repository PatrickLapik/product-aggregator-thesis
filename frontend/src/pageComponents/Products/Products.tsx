'use client';

import Block from '@/components/ui/Block/Block';
import Well from '@/components/ui/Well/Well';
import * as React from 'react';
import ProductsContent from './ProductsContent';

const Products: React.FunctionComponent = () => {
  return (
    <React.Suspense>
      <Block>
        <Well direction="column" gap="lg">
          <ProductsContent />
        </Well>
      </Block>
    </React.Suspense>
  );
};

export default Products;
