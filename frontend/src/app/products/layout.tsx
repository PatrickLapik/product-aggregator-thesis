import FilteringSorting from '@/components/FilteringSorting/FilteringSorting';
import LayoutProducts from '@/components/ui/LayoutProducts/LayoutProdcuts';
import * as React from 'react';

export default function Layout({ children }: { children: React.ReactNode }) {
  return (
    <LayoutProducts leftSide={<FilteringSorting />}>{children}</LayoutProducts>
  );
}
