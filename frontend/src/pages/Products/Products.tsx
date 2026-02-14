'use client';

import { useGetAllProducts } from '@/api/products/products';
import { useSearchParams } from '@/components/hooks/useSearchParams';
import ProductCard from '@/components/ProductCard/ProductCard';
import Block from '@/components/ui/Block/Block';
import ItemGrid from '@/components/ui/ItemGrid/ItemGrid';
import Pagination from '@/components/ui/Pagination/Pagination';
import Row from '@/components/ui/Row/Row';
import Separator from '@/components/ui/Separator/Separator';
import Well from '@/components/ui/Well/Well';
import * as React from 'react';

const Products: React.FunctionComponent = () => {
  const [params, setParams] = useSearchParams({
    defaultValues: {
      page: 1,
      limit: 20,
    },
  });

  const handlePageChange = (page: number) => {
    setParams({ page });
  };

  const { data } = useGetAllProducts({
    page: params.page,
    limit: params.limit,
  });

  const products = data?.data.items ?? [];

  return (
    <React.Fragment>
      <Block>
        <Well direction="column" gap="lg">
          <Separator text="Tooted" />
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
          <Row justify="center">
            <Pagination
              page={params.page}
              totalPages={data?.data.totalPages ?? 1}
              onPageChange={handlePageChange}
            />
          </Row>
        </Well>
      </Block>
    </React.Fragment>
  );
};

export default Products;
