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
import { useDebouncedCallback } from '@tanstack/react-pacer';
import {
  keepPreviousData,
  useQueryClient,
  type UseQueryResult,
} from '@tanstack/react-query';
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
  const shoppingCartQueryKey = getGetShoppingCartQueryKey();

  const queryClient = useQueryClient();

  const invalidateCart = async () => {
    await queryClient.invalidateQueries({ queryKey: shoppingCartQueryKey });
  };

  const { mutateAsync: addItemToCart } = useAddShoppingCartItem({
    fetch: { credentials: 'include' },
    mutation: {
      onSettled: invalidateCart,
    },
  });

  const addItem = async (itemId: string, quantity?: number) => {
    await addItemToCart({
      data: { productId: itemId, quantity: quantity ?? 1 },
    });
  };

  const { mutateAsync: removeItemFromCart } = useRemoveShoppingCartItem({
    fetch: { credentials: 'include' },
    mutation: {
      onSettled: invalidateCart,
    },
  });

  const removeItem = async (itemId: string) => {
    await removeItemFromCart({ itemId: itemId });
  };

  const { mutateAsync: updateItemInCart } = useUpdateShoppingCartItem({
    fetch: { credentials: 'include' },
    mutation: {
      onSettled: invalidateCart,
    },
  });

  const debouncedUpdateItemInCart = useDebouncedCallback(updateItemInCart, {
    wait: 500,
  });

  const updateItemQuantity = async (itemId: string, quantity: number) => {
    if (quantity <= 0) {
      await removeItem(itemId);
      return;
    }

    await queryClient.cancelQueries({ queryKey: shoppingCartQueryKey });

    const pervShoppingCart =
      queryClient.getQueryData<getShoppingCartResponse>(shoppingCartQueryKey);

    queryClient.setQueryData<getShoppingCartResponse>(
      shoppingCartQueryKey,
      (oldData) => {
        if (!oldData) return oldData;

        const items = oldData.data.items.map((item) => {
          if (item.id === itemId) {
            return { ...item, quantity };
          }
          return item;
        });

        return {
          ...oldData,
          data: {
            ...oldData.data,
            items,
          },
        };
      },
    );

    try {
      debouncedUpdateItemInCart({ itemId: itemId, data: { quantity } });
    } catch {
      queryClient.setQueryData<getShoppingCartResponse>(
        shoppingCartQueryKey,
        pervShoppingCart,
      );
    }
  };

  const shoppingCart = useGetShoppingCart({
    fetch: { credentials: 'include' },
    query: {
      placeholderData: keepPreviousData,
    },
  });

  const getItem = (itemId: string) => {
    return shoppingCart.data?.data.items.find((item) => item.id === itemId);
  };

  const getItemCount = () => {
    return shoppingCart.data?.data?.items?.length || 0;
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
