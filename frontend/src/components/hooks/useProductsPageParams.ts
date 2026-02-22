import { parseAsInteger, useQueryState } from 'nuqs';

export function useProductsPageParams() {
  const limit = useQueryState('limit', parseAsInteger.withDefault(20));
  const page = useQueryState('page', parseAsInteger.withDefault(1));
  const order = useQueryState('order');
  const field = useQueryState('field');

  return {
    limit,
    page,
    order,
    field,
  };
}
