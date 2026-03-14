'use client';

import { MinusIcon, PlusIcon } from 'lucide-react';
import * as React from 'react';
import useShoppingCart from '../Providers/ShoppingCartProviders';
import './styles.css';
import clsx from 'clsx';

type InputWidth = 'full' | 'sm' | 'md' | 'lg';

interface CartItemQuantitySelectorProps {
  productId: string;
  inputWidth?: InputWidth;
}

const CartItemQuantitySelector: React.FunctionComponent<
  CartItemQuantitySelectorProps
> = ({ productId, inputWidth }) => {
  const { updateCartItemQuantity, getItemByProductId } = useShoppingCart();
  const cartItem = getItemByProductId(productId);

  if (!cartItem) return null;

  return (
    <div
      className={clsx('cart-item__quantity', `input__${inputWidth || 'full'}`)}
    >
      <button
        className="cart-item__quantity-button"
        onClick={() =>
          updateCartItemQuantity(cartItem.id, cartItem.quantity - 1)
        }
        aria-label="Decrease quantity"
      >
        <MinusIcon size={14} />
      </button>
      <input
        className="cart-item__quantity-value"
        type="number"
        value={cartItem.quantity}
        onChange={(e) =>
          updateCartItemQuantity(cartItem.id, parseInt(e.target.value) || 0)
        }
      />
      <button
        className="cart-item__quantity-button"
        onClick={() =>
          updateCartItemQuantity(cartItem.id, cartItem.quantity + 1)
        }
        aria-label="Increase quantity"
      >
        <PlusIcon size={14} />
      </button>
    </div>
  );
};

export default CartItemQuantitySelector;
