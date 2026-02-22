import { ProductSortableFields, SortOrder } from '@/api/model';
import { parseAsInteger, parseAsStringEnum, useQueryState } from 'nuqs';

export function useProductsPageParams() {
  const limit = useQueryState('limit', parseAsInteger.withDefault(20));
  const page = useQueryState('page', parseAsInteger.withDefault(1));
  const order = useQueryState('order', parseAsStringEnum(Object.values(SortOrder)).withDefault(SortOrder.Asc));
  const field = useQueryState('field', parseAsStringEnum(Object.values(ProductSortableFields)).withDefault(ProductSortableFields.Price));

  return {
    limit,
    page,
    order,
    field,
  };
}
