'use client';

import { useGetAllProducts } from '@/api/products/products';
import FilteringSorting from '@/components/FilteringSorting/FilteringSorting';
import { useProductsParams } from '@/components/hooks/useProductsParams';
import PaginationBar from '@/components/PaginationBar/PaginationBar';
import ProductsList from '@/components/ProductsList/ProductsList';
import Separator from '@/components/ui/Separator/Separator';
import { keepPreviousData } from '@tanstack/react-query';
import * as React from 'react';

const ProductsContent: React.FunctionComponent = () => {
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
        staleTime: 5 * 60 * 1000,
        gcTime: 10 * 60 * 1000,
        refetchOnMount: false,
        refetchOnWindowFocus: false,
      },
    },
  );

  const products = data?.status === 200 ? data.data : null;

  return (
    <React.Fragment>
      <FilteringSorting /> <Separator text="Tooted" />
      <ProductsList
        products={products?.items ?? []}
        isFetching={isFetching}
        isLoading={isLoading}
      />
      <Separator />
      <PaginationBar
        page={page}
        totalPages={products?.totalPages ?? 1}
        onPageChange={handlePageChange}
      />
    </React.Fragment>
  );
};

export default ProductsContent;
