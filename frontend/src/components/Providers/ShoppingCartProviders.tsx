'use client';

import {
  getGetShoppingCartQueryKey,
  useAddShoppingCartItem,
  useGetShoppingCart,
  useRemoveShoppingCartItem,
  useUpdateShoppingCartItem,
} from '@/api/cart/cart';
import type { getShoppingCartResponse } from '@/api/cart/cart';
import { ShoppingCartItem } from '@/api/model';
import { useQueryClient, type UseQueryResult } from '@tanstack/react-query';
import * as React from 'react';

interface ShoppingCartContextInterface {
  addItem: (itemId: string, quantity?: number) => void;
  removeItem: (itemId: string) => void;
  updateItemQuantity: (itemId: string, quantity: number) => void;
  getItem: (itemId: string) => ShoppingCartItem | undefined;
  itemCount: number;
  shoppingCart: UseQueryResult<getShoppingCartResponse, unknown>;
}

const ShoppingCartContext = React.createContext<
  ShoppingCartContextInterface | undefined
>(undefined);

export const ShoppingCartProvider: React.FunctionComponent<
  React.PropsWithChildren
> = (props) => {
  const { mutate: addItemToCart } = useAddShoppingCartItem();
  const { mutate: removeItemFromCart } = useRemoveShoppingCartItem();
  const { mutate: updateItemInCart } = useUpdateShoppingCartItem();
  const shoppingCart = useGetShoppingCart();
  const shoppingCartQueryKey = getGetShoppingCartQueryKey();

  const queryClient = useQueryClient();

  const invalidateCart = () => {
    queryClient.invalidateQueries({ queryKey: [shoppingCartQueryKey] });
  };

  const addItem = (itemId: string, quantity?: number) => {
    addItemToCart({ data: { productId: itemId, quantity: quantity ?? 1 } });
    invalidateCart();
  };

  const removeItem = (itemId: string) => {
    removeItemFromCart({ itemId: itemId });
    invalidateCart();
  };

  const updateItemQuantity = (itemId: string, quantity: number) => {
    if (quantity <= 0) {
      removeItem(itemId);
      invalidateCart();
      return;
    }

    updateItemInCart({ itemId: itemId, data: { quantity } });
    invalidateCart();
  };

  const getItem = (itemId: string) => {
    return shoppingCart.data?.data.items.find((item) => item.id === itemId);
  };

  const getItemCount = () => {
    return shoppingCart.data?.data.items.length || 0;
  };

  return (
    <ShoppingCartContext.Provider
      value={{
        addItem,
        removeItem,
        updateItemQuantity,
        getItem,
        itemCount: getItemCount(),
        shoppingCart,
      }}
    >
      {props.children}
    </ShoppingCartContext.Provider>
  );
};

const useShoppingCart = () => {
  const context = React.useContext(ShoppingCartContext);
  if (!context) {
    throw new Error(
      'useShoppingCart must be used within a ShoppingCartProvider',
    );
  }
  return context;
};

export default useShoppingCart;
