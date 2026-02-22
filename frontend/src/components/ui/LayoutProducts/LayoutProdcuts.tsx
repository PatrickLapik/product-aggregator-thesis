'use client';

import * as React from 'react';
import './styles.css';

interface LayoutProductsProps extends React.PropsWithChildren {
  leftSide: React.ReactNode;
}

const LayoutProducts: React.FunctionComponent<LayoutProductsProps> = (
  props,
) => (
  <div className="products__layout">
    <div className="products__layout__left">{props.leftSide}</div>
    <div className="products__layout__main">{props.children}</div>
  </div>
);

export default LayoutProducts;
