'use client';

import * as React from 'react';
import './styles.css';
import { ShoppingCartIcon, Trash2Icon } from 'lucide-react';
import { ShoppingCartItem } from '@/api/model';
import Image from '../ui/Image/Image';
import Sidebar from '../ui/Sidebar/Sidebar';
import useShoppingCart from '../Providers/ShoppingCartProviders';
import CartItemQuantitySelector from '../CartItemQuantitySelector/CartItemQuantitySelector';
import Link from 'next/link';

interface ShoppingCartProps {
  isOpen: boolean;
  onClose: () => void;
}

const ShoppingCart: React.FunctionComponent<ShoppingCartProps> = ({
  isOpen,
  onClose,
}) => {
  const {
    itemCount,
    shoppingCart,
    removeCartItem: removeItem,
  } = useShoppingCart();

  const shoppingCartData = shoppingCart.data?.data;

  return (
    <Sidebar
      isOpen={isOpen}
      onClose={onClose}
      title={`Ostukorv${itemCount > 0 ? ` (${itemCount})` : ''}`}
    >
      <div className="shopping-cart">
        {shoppingCart.isLoading ? (
          <CartSkeleton />
        ) : !shoppingCartData?.items || shoppingCartData.items.length === 0 ? (
          <div className="shopping-cart__empty">
            <ShoppingCartIcon size={48} className="shopping-cart__empty-icon" />
            <span className="shopping-cart__empty-text">Ostukorv on tühi</span>
          </div>
        ) : (
          shoppingCartData.items.map((item) => (
            <CartItem
              key={item.id}
              item={item}
              onRemove={() => removeItem(item.id)}
            />
          ))
        )}
      </div>
    </Sidebar>
  );
};

interface CartItemProps {
  item: ShoppingCartItem;
  onRemove: () => void;
}

const CartItem: React.FunctionComponent<CartItemProps> = ({
  item,
  onRemove,
}) => {
  return (
    <div className="cart-item">
      <div className="cart-item__image-wrapper">
        {item.imageUrl && (
          <Image src={item.imageUrl} alt={item.name} fill quality={60} />
        )}
      </div>
      <div className="cart-item__details">
        <Link href={`/products/${item.productId}`}>
          <h6 className="cart-item__name">{item.name}</h6>
        </Link>
        <div className="cart-item__actions">
          <CartItemQuantitySelector
            productId={item.productId}
            inputWidth="md"
          />
          <button
            className="cart-item__remove-button"
            onClick={onRemove}
            aria-label="Remove item"
          >
            <Trash2Icon size={16} />
          </button>
        </div>
      </div>
    </div>
  );
};

const CartSkeleton: React.FunctionComponent = () => {
  return (
    <div className="shopping-cart__loading">
      {[1, 2, 3].map((i) => (
        <div key={i} className="cart-item--skeleton">
          <div className="cart-item--skeleton__image skeleton" />
          <div className="cart-item--skeleton__details">
            <div className="cart-item--skeleton__name skeleton" />
            <div className="cart-item--skeleton__actions skeleton" />
          </div>
        </div>
      ))}
    </div>
  );
};

export default ShoppingCart;
