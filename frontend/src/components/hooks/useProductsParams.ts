'use client';

import { ProductSortableFields, SortOrder } from '@/api/model';
import { useSearchParams } from 'next/navigation';
import {
  parseAsInteger,
  parseAsString,
  parseAsStringEnum,
  useQueryState,
} from 'nuqs';

export function useProductsParams() {
  const searchParams = useSearchParams();

  const limit = useQueryState('limit', parseAsInteger.withDefault(20));
  const [, setPage] = useQueryState(
    'page',
    parseAsInteger
      .withDefault(1)
      .withOptions({ history: 'push', shallow: false }),
  );

  // Read page from useSearchParams so it reacts to browser back/forward navigation
  const page = Number(searchParams.get('page')) || 1;
  const order = useQueryState(
    'order',
    parseAsStringEnum(Object.values(SortOrder)).withDefault(SortOrder.Desc),
  );
  const field = useQueryState(
    'field',
    parseAsStringEnum(Object.values(ProductSortableFields)).withDefault(
      ProductSortableFields.Importance,
    ),
  );
  const search = useQueryState('search', parseAsString.withDefault(''));
  const searchBar = useQueryState('searchBar', parseAsString.withDefault(''));

  return {
    limit,
    page: [page, setPage] as const,
    order,
    field,
    search,
    searchBar,
  };
}
