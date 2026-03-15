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
  autoFocus?: boolean;
}

const CartItemQuantitySelector: React.FunctionComponent<
  CartItemQuantitySelectorProps
> = ({ productId, inputWidth, autoFocus }) => {
  const { updateCartItemQuantity, getItemByProductId } = useShoppingCart();
  const cartItem = getItemByProductId(productId);

  const [inputValue, setInputValue] = React.useState<string | number>(
    cartItem?.quantity || 1
  );

  React.useEffect(() => {
    if (cartItem) {
      setInputValue(cartItem.quantity);
    }
  }, [cartItem, cartItem?.quantity]);

  if (!cartItem) return null;

  const handleBlur = () => {
    const parsed = parseInt(String(inputValue), 10);
    const newQuantity = isNaN(parsed) ? 0 : parsed;
    if (newQuantity !== cartItem.quantity) {
      updateCartItemQuantity(cartItem.id, newQuantity);
    } else {
      setInputValue(cartItem.quantity);
    }
  };

  const handleKeyDown = (e: React.KeyboardEvent<HTMLInputElement>) => {
    if (e.key === 'Enter') {
      e.currentTarget.blur();
    }
  };

  return (
    <div
      className={clsx('cart-item__quantity', `input__${inputWidth || 'full'}`)}
    >
      <button
        className="cart-item__quantity-button__left cart-item__quantity-button"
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
        autoFocus={autoFocus}
        value={inputValue}
        onChange={(e) => setInputValue(e.target.value)}
        onBlur={handleBlur}
        onKeyDown={handleKeyDown}
      />
      <button
        className="cart-item__quantity-button__right cart-item__quantity-button"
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
