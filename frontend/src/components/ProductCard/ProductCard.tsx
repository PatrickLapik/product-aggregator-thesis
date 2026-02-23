'use client';

import * as React from 'react';
import './styles.css';
import clsx from 'clsx';
import Image from 'next/image';
import VendorPill, { VendorName } from '../VendorPill/VendorPill';
import Link from 'next/link';
import { ProductListItem } from '@/api/model';

type ProductCardComponent = React.FunctionComponent<ProductCardProps> & {
  Skeleton: React.FunctionComponent;
  SearchResult: React.FunctionComponent<ProductSearchResultProps>;
};

interface ProductCardProps {
  imageUrl?: string | null;
  name: string;
  weight: string;
  price: number;
  basePrice?: number;
  unitPrice: string;
  label: string;
  vendorName: string;
  otherVendorNames?: string[];
  className?: string;
}

const ProductCard: ProductCardComponent = ({
  imageUrl,
  name,
  weight,
  price,
  basePrice,
  unitPrice,
  label,
  vendorName,
  className,
  ...props
}) => {
  const hasDiscount = basePrice !== undefined && basePrice > price;

  return (
    <Link href={`/products/${name}`}>
      <article className={clsx('product-card', className)}>
        <div className="product-card__top">
          <div className="product-card__image-wrapper">
            {imageUrl && (
              <Image
                src={imageUrl}
                alt={name}
                className="product-card__image"
                width={100}
                height={100}
              />
            )}
          </div>
          <div className="product-card__info">
            <h6 className="product-card__name">{name}</h6>
            <span className="product-card__weight">{weight}</span>
          </div>
        </div>

        <div
          className={clsx(
            'product-card__bottom',
            hasDiscount && 'product-card__bottom--discount',
          )}
        >
          <div className="product-card__label-area">
            <span className="product-card__label">{label}</span>
            <VendorPill vendor={vendorName as VendorName} />
          </div>

          <div className="product-card__price-area">
            <div className="product-card__prices">
              <span className="product-card__price">€{price.toFixed(2)}</span>
              {hasDiscount && basePrice && (
                <span className="product-card__old-price">
                  €{basePrice.toFixed(2)}
                </span>
              )}
            </div>
            <span className="product-card__unit-price">{unitPrice}</span>
          </div>
        </div>

        {props.otherVendorNames && props.otherVendorNames.length > 0 && (
          <VendorPill.Group vendors={props.otherVendorNames as VendorName[]} />
        )}
      </article>
    </Link>
  );
};

const Skeleton: React.FunctionComponent = () => {
  return (
    <article className={clsx('product-card', 'product-card--skeleton')}>
      <div className="product-card__top skeleton" />

      <div className="product-card__bottom skeleton" />
      <div className="vendor-pill__group skeleton" />
    </article>
  );
};

ProductCard.Skeleton = Skeleton;

interface ProductSearchResultProps {
  product: ProductListItem;
}

const SearchResult: React.FunctionComponent<ProductSearchResultProps> = ({
  product,
}) => {
  const allVendors = [
    product.vendor,
    ...(product.otherVendors || []),
  ] as VendorName[];

  return (
    <Link href={`/products/${product.name}`}>
      <article className="product__search-result">
        <div className="product__search-result__image__wrapper">
          {product.imageUrl && (
            <Image
              src={product.imageUrl}
              alt={product.name}
              className="product-card__image"
              width={100}
              height={100}
              placeholder="empty"
            />
          )}
        </div>

        <div className="product__search-result__price-area">
          <div className="product-card__prices">
            <span className="product-card__price">
              €{product.priceFinalAmount.toFixed(2)}
            </span>
          </div>
          <span className="product-card__unit-price">
            {product.unitPriceFinalAmount}/{product.unitPriceUnit}
          </span>
        </div>

        <h6 className="product__search-result__name">{product.name}</h6>

        <div className="product__search-result__vendors">
          {allVendors.map((vendor) => (
            <VendorPill key={vendor} vendor={vendor} />
          ))}
        </div>
      </article>
    </Link>
  );
};

ProductCard.SearchResult = SearchResult;

export default ProductCard;
