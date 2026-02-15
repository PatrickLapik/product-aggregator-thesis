'use client';

import * as React from 'react';
import './styles.css';
import clsx from 'clsx';

interface ItemGridProps extends React.HtmlHTMLAttributes<HTMLDivElement> {
  className?: string;
  minItemWidth?: string;
}

const ItemGrid: React.FunctionComponent<ItemGridProps> = ({
  className,
  children,
  minItemWidth = '280px',
  style,
  ...rest
}) => {
  return (
    <div
      className={clsx('item-grid', className)}
      style={{ '--item-min-width': minItemWidth, ...style } as React.CSSProperties}
      {...rest}
    >
      {children}
    </div>
  );
};

export default ItemGrid;