'use client';

import Block from '@/components/ui/Block/Block';
import Separator from '@/components/ui/Separator/Separator';
import Well from '@/components/ui/Well/Well';
import * as React from 'react';
import ProductsList from '@/components/ProductsList/ProductsList';
import FilteringSorting from '@/components/FilteringSorting/FilteringSorting';
import { useProductsParams } from '@/components/hooks/useProductsParams';
import { useGetAllProducts } from '@/api/products/products';
import { keepPreviousData } from '@tanstack/react-query';
import PaginationBar from '@/components/PaginationBar/PaginationBar';

const Products: React.FunctionComponent = () => {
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

  const { data, isFetching, isLoading } = useGetAllProducts(
    {
      page,
      limit,
      order,
      field,
      search,
    },
    {
      query: {
        placeholderData: keepPreviousData,
      },
    },
  );

  const products = data?.data.items ?? [];

  return (
    <React.Suspense>
      <Block>
        <Well direction="column" gap="lg">
          <FilteringSorting />
          <Separator text="Tooted" />
          <ProductsList
            products={products}
            isFetching={isFetching}
            isLoading={isLoading}
          />

          <Separator />
          <PaginationBar
            page={page}
            totalPages={data?.data.totalPages ?? 1}
            onPageChange={handlePageChange}
          />
        </Well>
      </Block>
    </React.Suspense>
  );
};

export default Products;
