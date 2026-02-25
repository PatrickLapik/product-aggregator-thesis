'use client';

import * as React from 'react';
import ItemGrid from '../ui/ItemGrid/ItemGrid';
import ProductCard from '../ProductCard/ProductCard';
import Separator from '../ui/Separator/Separator';
import { useProductsParams } from '../hooks/useProductsParams';
import { ProductListItem } from '@/api/model';
import Info from '../ui/Info/Info';
import Block from '../ui/Block/Block';

interface ProductsListProps {
  products: ProductListItem[];
  isFetching?: boolean;
  isLoading?: boolean;
}

type ProductList = React.FunctionComponent<ProductsListProps> & {
  Skeleton: React.FunctionComponent;
};

const ProductsList: ProductList = ({ products, isFetching, isLoading }) => {
  if (isLoading) return <ProductsList.Skeleton />;

  if (products.length === 0)
    return (
      <Block>
        <Info intent="info" message="Ühtegi toodet ei leitud" />
      </Block>
    );

  return (
    <ItemGrid isFetching={isFetching} minItemWidth="280px">
      {products.map((product, i) => {
        return (
          <ProductCard
            key={i}
            imageUrl={product.imageUrl}
            name={product.name}
            weight={product.volume}
            price={product.priceBaseAmount}
            basePrice={product.priceFinalAmount}
            otherVendorNames={product.otherVendors}
            unitPrice={`${product.unitPriceFinalAmount.toFixed(2)}/${product.unitPriceUnit} `}
            label="Soodsaim valik"
            vendorName={product.vendor}
          />
        );
      })}
    </ItemGrid>
  );
};

const ProductsListSkeleton: React.FunctionComponent = () => {
  const {
    limit: [limit],
  } = useProductsParams();

  return (
    <React.Fragment>
      <ItemGrid minItemWidth="280px">
        {Array.from({ length: limit }).map((_, i) => (
          <ProductCard.Skeleton key={i} />
        ))}
      </ItemGrid>

      <Separator />
    </React.Fragment>
  );
};

ProductsList.Skeleton = ProductsListSkeleton;

export default ProductsList;
