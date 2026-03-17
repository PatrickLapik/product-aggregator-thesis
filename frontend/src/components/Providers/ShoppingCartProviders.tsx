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
import {
  useBatchedCallback,
  useDebouncedCallback,
  useDebouncer,
} from '@tanstack/react-pacer';
import {
  keepPreviousData,
  useQueryClient,
  type UseQueryResult,
} from '@tanstack/react-query';
import * as React from 'react';

interface ShoppingCartContextInterface {
  addProduct: (productId: string, quantity?: number) => void;
  removeCartItem: (itemId: string) => void;
  updateCartItemQuantity: (itemId: string, quantity: number) => void;
  getItemById: (itemId: string) => ShoppingCartItem | undefined;
  getItemByProductId: (productId: string) => ShoppingCartItem | undefined;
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

  const debouncedInvalidateCart = useDebouncer(
    async () => {
      await queryClient.invalidateQueries({ queryKey: shoppingCartQueryKey });
    },
    { wait: 300 },
  );

  const shoppingCart = useGetShoppingCart({
    fetch: { credentials: 'include' },
    query: {
      placeholderData: keepPreviousData,
    },
  });

  const getItemById = (itemId: string) => {
    return shoppingCart.data?.data.items.find((item) => item.id === itemId);
  };

  const getItemByProductId = (productId: string) => {
    return shoppingCart.data?.data.items.find(
      (item) => item.productId === productId,
    );
  };

  const getItemCount = () => {
    return shoppingCart.data?.data?.items?.length || 0;
  };

  const { mutateAsync: addItemToCart } = useAddShoppingCartItem({
    fetch: { credentials: 'include' },
    mutation: {
      onSettled: debouncedInvalidateCart.maybeExecute,
    },
  });

  const addProduct = async (productId: string, quantity?: number) => {
    const { data } = shoppingCart;

    if (data?.data) {
      const existingItem = getItemByProductId(productId);

      if (existingItem) {
        await updateCartItemQuantity(
          existingItem.id,
          existingItem.quantity + (quantity ?? 1),
        );
        return;
      }
    }

    await queryClient.cancelQueries({ queryKey: shoppingCartQueryKey });

    const prevShoppingCart =
      queryClient.getQueryData<getShoppingCartResponse>(shoppingCartQueryKey);

    queryClient.setQueryData<getShoppingCartResponse>(
      shoppingCartQueryKey,
      (oldData) => {
        if (!oldData) return oldData;

        const optimisticItem: ShoppingCartItem = {
          id: crypto.randomUUID(),
          productId,
          quantity: quantity ?? 1,
          name: '',
          imageUrl: null,
        };

        return {
          ...oldData,
          data: {
            ...oldData.data,
            items: [...oldData.data.items, optimisticItem],
          },
        };
      },
    );

    try {
      await addItemToCart({
        data: { productId: productId, quantity: quantity ?? 1 },
      });
    } catch {
      queryClient.setQueryData<getShoppingCartResponse>(
        shoppingCartQueryKey,
        prevShoppingCart,
      );
    }
  };

  const { mutateAsync: removeItemFromCart } = useRemoveShoppingCartItem({
    fetch: { credentials: 'include' },
    mutation: {
      onSettled: debouncedInvalidateCart.maybeExecute,
    },
  });

  type RemoveItemFromCartType = Parameters<typeof removeItemFromCart>[0];

  const cartItemDeleteBatcher = useBatchedCallback<RemoveItemFromCartType>(
    (deletes) => {
      const latestDeletes = new Map<string, RemoveItemFromCartType>();
      deletes.forEach((deleteAction) => {
        latestDeletes.set(deleteAction.itemId, deleteAction);
      });

      latestDeletes.forEach(({ itemId }) => {
        removeItemFromCart({ itemId });
      });
    },
    {
      wait: 500,
    },
  );

  const removeCartItem = async (itemId: string) => {
    await queryClient.cancelQueries({ queryKey: shoppingCartQueryKey });

    const prevShoppingCart =
      queryClient.getQueryData<getShoppingCartResponse>(shoppingCartQueryKey);

    queryClient.setQueryData<getShoppingCartResponse>(
      shoppingCartQueryKey,
      (oldData) => {
        if (!oldData) return oldData;

        const items = oldData.data.items.filter((item) => item.id !== itemId);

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
      cartItemDeleteBatcher({ itemId: itemId });
    } catch {
      queryClient.setQueryData<getShoppingCartResponse>(
        shoppingCartQueryKey,
        prevShoppingCart,
      );
    }
  };

  const { mutateAsync: updateItemInCart } = useUpdateShoppingCartItem({
    fetch: { credentials: 'include' },
    mutation: {
      onSettled: debouncedInvalidateCart.maybeExecute,
    },
  });

  type UpdateItemInCartType = Parameters<typeof updateItemInCart>[0];

  const canceledUpdates = React.useRef(new Set<string>());

  const cartItemUpdateBatcher = useBatchedCallback<UpdateItemInCartType>(
    (updates) => {
      const latestUpdate = new Map<string, UpdateItemInCartType>();
      updates.forEach((update) => {
        latestUpdate.set(update.itemId, update);
      });

      latestUpdate.forEach(({ itemId, data }) => {
        if (canceledUpdates.current.has(itemId)) {
          canceledUpdates.current.delete(itemId);
          return;
        }
        updateItemInCart({ itemId, data });
      });
    },
    {
      wait: 500,
    },
  );

  const updateCartItemQuantity = async (itemId: string, quantity: number) => {
    if (quantity <= 0) {
      canceledUpdates.current.add(itemId);
      await removeCartItem(itemId);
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
      cartItemUpdateBatcher({ itemId, data: { quantity } });
    } catch {
      queryClient.setQueryData<getShoppingCartResponse>(
        shoppingCartQueryKey,
        pervShoppingCart,
      );
    }
  };

  return (
    <ShoppingCartContext.Provider
      value={{
        addProduct,
        removeCartItem,
        updateCartItemQuantity,
        getItemById,
        getItemByProductId,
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
