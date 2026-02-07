'use client';

import clsx from 'clsx';
import * as React from 'react';
import './styles.css';

type GapType = 'sm' | 'md' | 'lg';
type AlignType = 'stretch' | 'center' | 'start' | 'end';

interface RowProps extends React.PropsWithChildren {
  gap?: GapType;
  align?: AlignType;
  nowrap?: boolean;
  className?: string;
}

const Row: React.FunctionComponent<RowProps> = ({
  gap = 'sm',
  align = 'stretch',
  nowrap = false,
  className,
  children,
}) => {
  return (
    <div
      className={clsx(
        'row',
        `gap-${gap}`,
        align !== 'stretch' && `align-${align}`,
        { nowrap },
        className,
      )}
    >
      {children}
    </div>
  );
};

export default Row;
