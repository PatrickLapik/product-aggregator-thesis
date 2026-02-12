'use client';

import * as React from 'react';
import './styles.css';
import clsx from 'clsx';

interface ItemGridProps extends React.PropsWithChildren {
  className?: string;
  minItemWidth?: string;
}

const ItemGrid: React.FunctionComponent<ItemGridProps> = ({
  className,
  children,
  minItemWidth = '280px',
}) => {
  return (
    <div
      className={clsx('item-grid', className)}
      style={{ '--item-min-width': minItemWidth } as React.CSSProperties}
    >
      {children}
    </div>
  );
};

export default ItemGrid;