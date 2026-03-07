'use client';

import * as React from 'react';
import './styles.css';
import {
  MinusIcon,
  PlusIcon,
  ShoppingCartIcon,
  Trash2Icon,
} from 'lucide-react';
import { ShoppingCartItem } from '@/api/model';
import Image from '../ui/Image/Image';
import Sidebar from '../ui/Sidebar/Sidebar';
import useShoppingCart from '../Providers/ShoppingCartProviders';

interface ShoppingCartProps {
  isOpen: boolean;
  onClose: () => void;
}

const ShoppingCart: React.FunctionComponent<ShoppingCartProps> = ({
  isOpen,
  onClose,
}) => {
  const { itemCount, shoppingCart, updateCartItemQuantity: updateItemQuantity, removeCartItem: removeItem } = useShoppingCart();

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
              displayQuantity={item.quantity}
              onQuantityChange={(delta) => updateItemQuantity(item.id, item.quantity + delta)}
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
  displayQuantity: number;
  onQuantityChange: (delta: number) => void;
  onRemove: () => void;
}

const CartItem: React.FunctionComponent<CartItemProps> = ({
  item,
  displayQuantity,
  onQuantityChange,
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
        <h6 className="cart-item__name">{item.name}</h6>
        <div className="cart-item__actions">
          <div className="cart-item__quantity">
            <button
              className="cart-item__quantity-button"
              onClick={() => onQuantityChange(-1)}
              aria-label="Decrease quantity"
            >
              <MinusIcon size={14} />
            </button>
            <span className="cart-item__quantity-value">{displayQuantity}</span>
            <button
              className="cart-item__quantity-button"
              onClick={() => onQuantityChange(1)}
              aria-label="Increase quantity"
            >
              <PlusIcon size={14} />
            </button>
          </div>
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
