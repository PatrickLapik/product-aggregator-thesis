'use client';

import * as React from 'react';
import './styles.css';
import clsx from 'clsx';
import VendorPill, { VendorName } from '../VendorPill/VendorPill';
import Link from 'next/link';
import { ProductListItem } from '@/api/model';
import Price from '../Price/Price';
import Image from '../ui/Image/Image';
import Button from '../ui/Button/Button';
import { ShoppingCart } from 'lucide-react';
import useShoppingCart from '../Providers/ShoppingCartProviders';
import CartItemQuantitySelector from '../CartItemQuantitySelector/CartItemQuantitySelector';

interface ProductCardProps {
  product: ProductListItem;
  label: string;
  className?: string;
}

const ProductCard: React.FunctionComponent<ProductCardProps> & {
  Skeleton: React.FunctionComponent;
  SearchResult: React.FunctionComponent<ProductSearchResultProps> & {
    Skeleton: React.FunctionComponent;
  };
} = ({ product, label, className }) => {
  const hasDiscount = product.priceBaseAmount > product.priceFinalAmount;

  const { addProduct: addItem, getItemByProductId } = useShoppingCart();
  const [focusQuantity, setFocusQuantity] = React.useState(false);

  const cartItem = getItemByProductId(product.productId);

  return (
    <article className={clsx('product-card', 'hover-lift', className)}>
      <Link href={`/products/${product.productId}`} className='product-card__link-section'>
        <div className="product-card__top">
          <div className="product-card__image-wrapper">
            {product.imageUrl && (
              <Image
                src={product.imageUrl}
                alt={product.name}
                className="product-card__image"
                fill
              />
            )}
          </div>
          <div className="product-card__info">
            <h6 className="product-card__name">
              {product.name.slice(0, 50)}
              {product.name.length > 50 ? '...' : ''}
            </h6>
          </div>
        </div>

        <div className="product-card__bottom">
          <div
            className={clsx(
              'product-card__price-area__wrapper',
              hasDiscount && 'product-card__price-area__wrapper--discount',
            )}
          >
            <div className="product-card__label-area">
              <span className="product-card__label">{label}</span>
              <VendorPill vendor={product.vendor as VendorName} />
            </div>

            <div className="product-card__price-area">
              <div className="product-card__prices">
                <Price
                  direction="column"
                  style={{ alignItems: 'flex-end' }}
                  baseAmount={product.priceBaseAmount}
                  finalAmount={product.priceFinalAmount}
                />
              </div>
              <Price.Unit
                amount={product.unitPriceFinalAmount}
                unit={product.unitPriceUnit}
              />
            </div>
          </div>
          <VendorPill.Group
            style={{
              minHeight: '3rem',
              transform: 'translateY(-5px)',
              zIndex: 0,
            }}
            vendors={product.otherVendors as VendorName[]}
          />
        </div>
      </Link>
      <div
        className="product-card__action-area"
        onClick={(e) => {
          e.preventDefault();
          e.stopPropagation();
        }}
      >
        {cartItem ? (
          <div className="product-card__action-switch" key="quantity">
            <CartItemQuantitySelector
              productId={product.productId}
              autoFocus={focusQuantity}
            />
          </div>
        ) : (
          <div className="product-card__action-switch" key="button">
            <Button
              leftIcon={ShoppingCart}
              theme="ghost"
              fullWidth
              fullHeight
              onClick={(e) => {
                e.preventDefault();
                e.stopPropagation();
                setFocusQuantity(e.nativeEvent.detail === 0);
                addItem(product.productId);
              }}
            >
              Lisa korvi
            </Button>
          </div>
        )}
      </div>
    </article>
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
  onClick?: () => void;
}

const SearchResultSkeleton: React.FunctionComponent = () => {
  return (
    <div className="product__search-result" style={{ pointerEvents: 'none' }}>
      <div className="product__search-result__image__wrapper skeleton" />
      <div
        className="product__search-result__price-area"
        style={{ gap: '0.5rem', width: '100%' }}
      >
        <div
          className="product__search-result__prices"
          style={{
            display: 'flex',
            gap: '1rem',
            alignItems: 'center',
            width: '100%',
          }}
        >
          <div
            className="skeleton"
            style={{ width: '60px', height: '1.5rem', borderRadius: '4px' }}
          />
          <div
            className="skeleton"
            style={{ width: '40%', height: '1rem', borderRadius: '4px' }}
          />
        </div>
        <div
          className="skeleton"
          style={{ width: '40px', height: '1rem', borderRadius: '4px' }}
        />
        <div
          className="product__search-result__vendors"
          style={{ display: 'flex', gap: '0.5rem', marginTop: '0.25rem' }}
        >
          <div
            className="skeleton"
            style={{ width: '45px', height: '1.25rem', borderRadius: '500px' }}
          />
          <div
            className="skeleton"
            style={{ width: '45px', height: '1.25rem', borderRadius: '500px' }}
          />
        </div>
      </div>
    </div>
  );
};

const SearchResult: React.FunctionComponent<ProductSearchResultProps> & {
  Skeleton: React.FunctionComponent;
} = ({ product, onClick }) => {
  const allVendors = [
    product.vendor,
    ...(product.otherVendors || []),
  ] as VendorName[];

  return (
    <Link
      className="product__search-result"
      onClick={onClick}
      href={`/products/${product.productId}`}
    >
      <div className="product__search-result__image__wrapper">
        {product.imageUrl && (
          <Image
            src={product.imageUrl}
            alt={product.name}
            className="product-card__image"
            quality={60}
            fill
          />
        )}
      </div>

      <div className="product__search-result__price-area">
        <div className="product__search-result__prices">
          <Price
            direction="row"
            baseAmount={product.priceBaseAmount}
            finalAmount={product.priceFinalAmount}
          />
          <h6 className="product__search-result__name">{product.name}</h6>
        </div>
        <Price.Unit
          amount={product.unitPriceFinalAmount}
          unit={product.unitPriceUnit}
        />
        <div className="product__search-result__vendors">
          {allVendors.map((vendor) => (
            <VendorPill key={vendor} vendor={vendor} />
          ))}
        </div>
      </div>
    </Link>
  );
};

SearchResult.Skeleton = SearchResultSkeleton;
ProductCard.SearchResult = SearchResult;

export default ProductCard;
