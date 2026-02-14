'use client';

import * as React from 'react';
import './styles.css';
import clsx from 'clsx';

type GapType = 'xs' | 'sm' | 'md' | 'lg' | 'xl' | '2xl';

interface WellProps extends React.PropsWithChildren {
  gap?: GapType;
  direction?: 'row' | 'column';
  className?: string;
}

const Well: React.FunctionComponent<WellProps> = ({ gap = 'md', direction = 'row', ...props }) => {
  const gapClass = `gap-${gap}`;

  return (
    <div className={clsx(gapClass, props.className, 'well__component', `direction--${direction}`)}>
      {props.children}
    </div>
  );
};

export default Well;
