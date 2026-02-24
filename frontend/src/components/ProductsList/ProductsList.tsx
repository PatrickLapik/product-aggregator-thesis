'use client';

import * as React from 'react';
import { useGetAllProductsSuspense } from '@/api/products/products';
import ItemGrid from '../ui/ItemGrid/ItemGrid';
import ProductCard from '../ProductCard/ProductCard';
import Separator from '../ui/Separator/Separator';
import PaginationBar from '../PaginationBar/PaginationBar';
import { useProductsParams } from '../hooks/useProductsParams';

type ProductList = React.FunctionComponent & {
  Skeleton: React.FunctionComponent;
};

const ProductsList: ProductList = () => {
  const {
    page: [page, setPage],
    limit: [limit],
    order: [order],
    field: [field],
    search: [search],
  } = useProductsParams();

  const handlePageChange = (page: number) => {
    setPage(page);
  };

  const { data } = useGetAllProductsSuspense({
    page,
    limit,
    order,
    field,
    search,
  });

  const products = data?.data.items ?? [];

  return (
    <React.Fragment>
      <ItemGrid minItemWidth="280px">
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
      <Separator />
      <PaginationBar
        page={page}
        totalPages={data?.data.totalPages ?? 1}
        onPageChange={handlePageChange}
      />
    </React.Fragment>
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
