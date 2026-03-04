'use client';

import * as React from 'react';
import SelectDropdown from '../ui/SelectDropdown/SelectDropdown';
import { useProductsParams } from '../hooks/useProductsParams';
import Label from '../ui/Label/Label';
import './styles.css';
import { ProductSortableFields, SortOrder } from '@/api/model';
import FormField from '../FormField/FormField';
import Collapsible from '../ui/Collapsible/Collabsible';
import { Filter } from 'lucide-react';
import FormLayout from '../ui/FormLayout/FormLayout';

const DEFAULT_LIMIT_OPTIONS = [
  { label: '20', value: 20 },
  { label: '50', value: 50 },
  { label: '100', value: 100 },
];

const SORT_PRESETS = [
  {
    label: 'Olulisus',
    value: `${ProductSortableFields.Importance}`,
  },
  {
    label: 'Hind kasvav',
    value: `${ProductSortableFields.Price}|${SortOrder.Asc}`,
  },
  {
    label: 'Hind kahanev',
    value: `${ProductSortableFields.Price}|${SortOrder.Desc}`,
  },
  {
    label: 'Ühiku hind kasvav',
    value: `${ProductSortableFields.UnitPrice}|${SortOrder.Asc}`,
  },
  {
    label: 'Ühiku hind kahanev',
    value: `${ProductSortableFields.UnitPrice}|${SortOrder.Desc}`,
  },
  {
    label: 'Nimi kasvav',
    value: `${ProductSortableFields.Title}|${SortOrder.Asc}`,
  },
  {
    label: 'Nimi kahanev',
    value: `${ProductSortableFields.Title}|${SortOrder.Desc}`,
  },
];

const FILTERING_SORTING_OPEN_KEY = 'filteringSortingOpen';

const FilteringSorting: React.FunctionComponent = () => {
  const {
    limit: [limit, setLimit],
    order: [order, setOrder],
    field: [field, setField],
    page: [, setPage],
  } = useProductsParams();

  const [openCollapsible, setOpenCollapsible] = React.useState(false);

  React.useEffect(() => {
    const saved = localStorage.getItem(FILTERING_SORTING_OPEN_KEY) === 'true';
    setOpenCollapsible(saved);
  }, []);

  const handleOpenChange = (open: boolean) => {
    setOpenCollapsible(open);
    localStorage.setItem(FILTERING_SORTING_OPEN_KEY, open.toString());
  };

  const handleSortPresetChange = (value: string) => {
    const [fieldValue, orderValue] = value.split('|');
    if (fieldValue) setField(fieldValue as ProductSortableFields);
    if (orderValue) setOrder(orderValue as SortOrder);
  };

  const handleLimitChange = (value: string) => {
    setLimit(Number(value));
    setPage(1);
  };

  const currentSortValue = () => {
    if (field === ProductSortableFields.Importance) {
      return `${field}`;
    }
    return `${field}|${order}`;
  };

  return (
    <Collapsible
      open={openCollapsible}
      title="Filtrid ja sortimine"
      onOpenChange={handleOpenChange}
      icon={Filter}
    >
      <div className="filtering-sorting__container">
        <FormLayout>
          <FormField>
            <Label htmlFor="limit-dropdown" text="Toodete kogus lehel" />
            <SelectDropdown
              id="limit-dropdown"
              name="limitDropdown"
              options={DEFAULT_LIMIT_OPTIONS}
              placeholder="Toodet lehel"
              value={limit}
              onValueChange={handleLimitChange}
            />
          </FormField>
          <FormField>
            <Label htmlFor="sortpreset-dropdown" text="Järjestus" />
            <SelectDropdown
              id="sortpreset-dropdown"
              name="sortPresetDropdown"
              options={SORT_PRESETS}
              placeholder="Järjesta"
              value={currentSortValue()}
              onValueChange={handleSortPresetChange}
            />
          </FormField>
        </FormLayout>
      </div>
    </Collapsible>
  );
};

export default FilteringSorting;
