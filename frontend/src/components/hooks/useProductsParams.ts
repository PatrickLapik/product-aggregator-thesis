'use client';

import { ProductSortableFields, SortOrder } from '@/api/model';
import {
  parseAsInteger,
  parseAsString,
  parseAsStringEnum,
  useQueryState,
} from 'nuqs';

export function useProductsParams() {
  const limit = useQueryState('limit', parseAsInteger.withDefault(20));
  const page = useQueryState(
    'page',
    parseAsInteger.withDefault(1).withOptions({ history: 'push' }),
  );
  const order = useQueryState(
    'order',
    parseAsStringEnum(Object.values(SortOrder)).withDefault(SortOrder.Asc),
  );
  const field = useQueryState(
    'field',
    parseAsStringEnum(Object.values(ProductSortableFields)).withDefault(
      ProductSortableFields.Price,
    ),
  );
  const search = useQueryState('search', parseAsString.withDefault(''));
  const searchBar = useQueryState('searchBar', parseAsString.withDefault(''));

  return {
    limit,
    page,
    order,
    field,
    search,
    searchBar,
  };
}
