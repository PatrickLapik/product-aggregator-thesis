'use client';

import { useParams } from 'next/navigation';
import * as React from 'react';

const ProductDetails: React.FunctionComponent = () => {
  const params = useParams<{ productId: string }>();

  return (
    <div>
      <h1>Toote detailid, toode {params.productId}</h1>
    </div>
  );
};

export default ProductDetails;
