'use client';

import { useGetAllProductsSuspense } from '@/api/products/products';
import { useSearchParams } from '@/components/hooks/useSearchParams';
import ProductCard from '@/components/ProductCard/ProductCard';
import PaginationBar from '@/components/PaginationBar/PaginationBar';
import Block from '@/components/ui/Block/Block';
import ItemGrid from '@/components/ui/ItemGrid/ItemGrid';
import Separator from '@/components/ui/Separator/Separator';
import Well from '@/components/ui/Well/Well';
import * as React from 'react';

const Products: React.FunctionComponent = () => {
  const [params] = useSearchParams({
    defaultValues: {
      limit: 20,
    },
  });

  return (
    <React.Fragment>
      <Block>
        <Well direction="column" gap="lg">
          <Separator text="Tooted" />
          <React.Suspense
            fallback={
              <ItemGrid minItemWidth="280px">
                {Array.from({ length: params.limit }).map((_, i) => (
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

const ProductsList: React.FunctionComponent = () => {
  const [params, setParams] = useSearchParams({
    defaultValues: {
      page: 1,
      limit: 20,
    },
  });

  const handlePageChange = (page: number) => {
    window.scroll({ top: 0, behavior: 'smooth'});
    setParams({ page });
  };

  const handleLimitChange = (limit: number) => {
    setParams({ limit, page: 1 });
  };

  const { data } = useGetAllProductsSuspense({
    page: params.page,
    limit: params.limit,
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
              price={product.bestPrice}
              basePrice={product.bestPriceBaseAmount}
              otherVendorNames={product.otherVendors}
              unitPrice={product.unitPrice}
              label="Soodsaim valik"
              vendorName={product.bestPriceVendor}
            />
          );
        })}
      </ItemGrid>
      <Separator />
      <PaginationBar
        page={params.page}
        totalPages={data?.data.totalPages ?? 1}
        limit={params.limit}
        onPageChange={handlePageChange}
        onLimitChange={handleLimitChange}
      />
    </React.Fragment>
  );
};

export default Products;
