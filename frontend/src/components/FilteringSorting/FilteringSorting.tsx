'use client';

import * as React from 'react';
import SelectDropdown from '../ui/SelectDropdown/SelectDropdown';
import { useProductsPageParams } from '../hooks/useProductsPageParams';
import Label from '../ui/Label/Label';
import './styles.css';
import { ProductSortableFields, SortOrder } from '@/api/model';
import FormField from '../FormField/FormField';

const DEFAULT_LIMIT_OPTIONS = [
  { label: '20', value: 20 },
  { label: '50', value: 50 },
  { label: '100', value: 100 },
];

const DEFAULT_ORDER_OPTIONS = [
  { label: 'Tõusev', value: SortOrder.Asc },
  { label: 'Langev', value: SortOrder.Desc },
];

const DEFAULT_FIELD_OPTIONS = [
  { label: 'Hind', value: ProductSortableFields.Price },
  { label: 'Nimi', value: ProductSortableFields.Title },
  { label: 'Ühiku hind', value: ProductSortableFields.UnitPrice },
];

const FilteringSorting: React.FunctionComponent = () => {
  const {
    limit: [limit, setLimit],
    order: [order, setOrder],
    field: [field, setField],
  } = useProductsPageParams();

  return (
    <div className="filtering-sorting__container">
      <h5>Filtrid, sortimine</h5>
      <FormField>
        <Label htmlFor="limit-dropdown" text="Toodete kogus lehel" />
        <SelectDropdown
          id="limit-dropdown"
          name="limitDropdown"
          options={DEFAULT_LIMIT_OPTIONS}
          placeholder="Toodet lehel"
          value={limit}
          onChange={(e) => setLimit(Number(e.target.value))}
        />
      </FormField>
      <FormField>
        <Label htmlFor="sortorder-dropdown" text="Järjestus" />
        <SelectDropdown
          id="sortorder-dropdown"
          name="sortOrderDropdown"
          options={DEFAULT_ORDER_OPTIONS}
          placeholder="Sortimise järjestus"
          value={order}
          onChange={(e) => setOrder(e.target.value as SortOrder)}
        />
      </FormField>
      <FormField>
        <Label htmlFor="sortfield-dropdown" text="Sortimise väli" />
        <SelectDropdown
          id="sortfield-dropdown"
          name="sortFieldDropdown"
          options={DEFAULT_FIELD_OPTIONS}
          placeholder="Sortimise väli"
          value={field}
          onChange={(e) => setField(e.target.value as ProductSortableFields)}
        />
      </FormField>
    </div>
  );
};

export default FilteringSorting;
