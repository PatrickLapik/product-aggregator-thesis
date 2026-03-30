'use client';

import { CheckoutSummaryCartItemVendor, CartItemMatchType } from '@/api/model';
import * as React from 'react';
import Price from '../Price/Price';
import Link from 'next/link';
import './styles.css';
import Image from '../ui/Image/Image';
import clsx from 'clsx';
import { CircleX } from 'lucide-react';

interface CartItemVendorCardProps {
  vendor: CheckoutSummaryCartItemVendor;
}

const CartItemVendorCard: React.FunctionComponent<CartItemVendorCardProps> & {
  Skeleton: React.FunctionComponent;
  NoSubstitute: React.FunctionComponent;
} = ({ vendor }) => {
  const finalAmount = vendor.priceFinalAmount ?? vendor.priceBaseAmount;
  const baseAmount = vendor.priceBaseAmount ?? vendor.priceFinalAmount;
  const unitFinalAmount =
    vendor.unitPriceFinalAmount ?? vendor.unitPriceBaseAmount;

  const matchLabel =
    vendor.matchType === CartItemMatchType.Exact ? 'Täpne vaste' : 'Asendus';

  return (
    <Link className="cart-item-vendor-card" href={vendor.productUrl}>
      <div className="cart-item-vendor-card__image-wrapper">
        <Image
          src={vendor.imageUrl ?? ''}
          alt={vendor.productName}
          className="cart-item-vendor-card__image"
          quality={60}
          fill
        />
      </div>
      <div>
        <div className="cart-item-vendor-card__content">
          <div className="cart-item-vendor-card__prices">
            <Price
              direction="row"
              baseAmount={baseAmount}
              finalAmount={finalAmount}
            />
            <Price.Unit amount={unitFinalAmount} unit={vendor.baseUnit} />
          </div>
          <h6 className="cart-item-vendor-card__name">{vendor.productName}</h6>
        </div>
        <small
          className={clsx(
            'cart-item-vendor-card__match-label',
            vendor.matchType === CartItemMatchType.Exact
              ? 'exact'
              : 'substitute',
          )}
        >
          {matchLabel}
        </small>
      </div>
    </Link>
  );
};

const CartItemVendorCardSkeleton: React.FunctionComponent = () => {
  return (
    <div className="cart-item-vendor-card skeleton">
      <div className="cart-item-vendor-card__image-wrapper skeleton" />
      <div className="cart-item-vendor-card__content skeleton">
        <div className="cart-item-vendor-card__prices skeleton" />
        <h6 className="cart-item-vendor-card__name skeleton" />
      </div>
      <small className="cart-item-vendor-card__match-label skeleton" />
    </div>
  );
};

const CartItemVendorCardNoSubstitute: React.FunctionComponent = () => {
  return (
    <div className="cart-item-vendor-card align-center">
      <CircleX size={32} className='cart-item-vendor-card__x' />
    </div>
  );
};

CartItemVendorCard.Skeleton = CartItemVendorCardSkeleton;
CartItemVendorCard.NoSubstitute = CartItemVendorCardNoSubstitute;

export default CartItemVendorCard;
