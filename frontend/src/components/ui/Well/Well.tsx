'use client';

import * as React from 'react';
import './styles.css';
import clsx from 'clsx';

type GapType = 'xs' | 'sm' | 'md' | 'lg' | 'xl' | '2xl';

interface WellProps extends React.PropsWithChildren {
  gap?: GapType;
  className?: string;
}

const Well: React.FunctionComponent<WellProps> = ({ gap = 'md', ...props }) => {
  const gapClass = `gap-${gap}`;

  return (
    <div className={clsx(gapClass, props.className, 'well')}>
      {props.children}
    </div>
  );
};

export default Well;
