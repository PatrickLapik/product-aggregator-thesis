'use client';

import * as React from 'react';
import { useGetAllProductsSuspense } from '@/api/products/products';
import ItemGrid from '../ui/ItemGrid/ItemGrid';
import ProductCard from '../ProductCard/ProductCard';
import Separator from '../ui/Separator/Separator';
import PaginationBar from '../PaginationBar/PaginationBar';
import { useProductsPageParams } from '../hooks/useProductsPageParams';

const ProductsList: React.FunctionComponent = () => {
  const {
    page: [page, setPage],
    limit: [limit, setLimit],
  } = useProductsPageParams();

  const handlePageChange = (page: number) => {
    setPage(page);
  };

  const handleLimitChange = (limit: number) => {
    setPage(1);
    setLimit(limit);
  };

  const { data } = useGetAllProductsSuspense({
    page: page,
    limit: limit,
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
              unitPrice={`${product.unitPriceFinalAmount}/${product.unitPriceUnit} `}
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
        limit={limit}
        onPageChange={handlePageChange}
        onLimitChange={handleLimitChange}
      />
    </React.Fragment>
  );
};

export default ProductsList;
