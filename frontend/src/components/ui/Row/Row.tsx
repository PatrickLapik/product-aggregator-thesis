'use client';

import clsx from 'clsx';
import * as React from 'react';
import './styles.css';

type GapType = 'sm' | 'md' | 'lg';
type AlignType = 'stretch' | 'center' | 'start' | 'end';

interface RowProps extends React.HTMLAttributes<HTMLDivElement> {
  gap?: GapType;
  align?: AlignType;
  justify?: AlignType;
  nowrap?: boolean;
  className?: string;
}

const Row: React.FunctionComponent<RowProps> = ({
  gap = 'sm',
  align = 'stretch',
  justify = 'start',
  nowrap = false,
  className,
  children,
  ...rest
}) => {
  return (
    <div
      {...rest}
      className={clsx(
        'row__container',
        `gap-${gap}`,
        align !== 'stretch' && `align-${align}`,
        justify !== 'start' && `justify-${justify}`,
        { nowrap },
        className,
      )}
    >
      {children}
    </div>
  );
};

export default Row;
