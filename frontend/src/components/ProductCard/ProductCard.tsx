'use client';

import * as React from 'react';
import './styles.css';
import clsx from 'clsx';
import Image from 'next/image';
import VendorPill from '../VendorPill/VendorPill';
import { VendorEnum } from '@/enums/vendors.enum';

interface ProductCardProps {
  imageUrl: string;
  name: string;
  weight: string;
  price: number;
  oldPrice?: number;
  unitPrice: string;
  label: string;
  vendorName: string;
  className?: string;
}

const ProductCard: React.FunctionComponent<ProductCardProps> = ({
  imageUrl,
  name,
  weight,
  price,
  oldPrice,
  unitPrice,
  label,
  vendorName,
  className,
}) => {
  const hasDiscount = oldPrice !== undefined;

  return (
    <article className={clsx('product-card', className)}>
      <div className="product-card__top">
        <div className="product-card__image-wrapper">
          <Image
            src={imageUrl}
            alt={name}
            className="product-card__image"
            width={160}
            height={160}
          />
        </div>
        <div className="product-card__info">
          <h3 className="product-card__name">{name}</h3>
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
          <VendorPill kind={VendorEnum.PRISMA} />
        </div>
        <div className="product-card__price-area">
          <div className="product-card__prices">
            <span className="product-card__price">
              €{price.toFixed(2)}
            </span>
            {oldPrice && (
              <span className="product-card__old-price">
                €{oldPrice.toFixed(2)}
              </span>
            )}
          </div>
          <span className="product-card__unit-price">{unitPrice}</span>
        </div>
      </div>
    </article>
  );
};

export default ProductCard;