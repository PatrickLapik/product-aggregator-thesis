'use client';

import { useGetProduct } from '@/api/products/products';
import Block from '@/components/ui/Block/Block';
import Well from '@/components/ui/Well/Well';
import * as React from 'react';
import './styles.css';
import Image from '@/components/ui/Image/Image';
import VendorLinkList from '@/components/VendorLinkList/VendorLinkList';
import { notFound } from 'next/navigation';

interface ProductDetailsProps {
  productId: string;
}

const ProductDetails: React.FunctionComponent<ProductDetailsProps> = (
  props,
) => {
  const productQuery = useGetProduct(props.productId);

  const product =
    productQuery.data?.status === 200 ? productQuery.data.data : null;

  if (productQuery.isLoading) return null;

  if (!product && !productQuery.isLoading) notFound();

  return (
    <React.Fragment>
      <Block>
        <Well className="product-details">
          <div className="product-details__image-wrapper">
            <Image
              src={product?.imageUrl || '/placeholder.png'}
              alt={product?.name || 'Toote pilt'}
              className="product-details__image"
              fill
            />
          </div>
          <div className="product-details__content">
            {productQuery.isLoading ? (
              <h4 className="skeleton" style={{ width: '100%', height: 36 }} />
            ) : (
              <h4>{product?.name}</h4>
            )}
            <VendorLinkList
              vendorData={product?.vendorData}
              unit={product?.volumeUnit}
              isLoading={productQuery.isLoading}
            />
          </div>
        </Well>
      </Block>
    </React.Fragment>
  );
};

export default ProductDetails;
