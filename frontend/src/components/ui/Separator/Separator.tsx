'use client';

import * as React from 'react';
import { Separator as RadixSeparator } from 'radix-ui';
import './styles.css';
import clsx from 'clsx';

interface SeparatorProps {
  text?: string;
  className?: string;
  orientation?: 'horizontal' | 'vertical';
  decorative?: boolean;
}

const Separator: React.FunctionComponent<SeparatorProps> = ({
  text,
  className,
  orientation = 'horizontal',
  decorative = true,
}) => {
  if (text) {
    return (
      <div className={clsx('separator', className)}>
        <RadixSeparator.Root
          className="separator__line"
          orientation={orientation}
          decorative={decorative}
        />
        <span className="separator-text">{text}</span>
        <RadixSeparator.Root
          className="separator__line"
          orientation={orientation}
          decorative={decorative}
        />
      </div>
    );
  }

  return (
    <div className={clsx('separator', className)}>
      <RadixSeparator.Root
        className="separator__line"
        orientation={orientation}
        decorative={decorative}
      />
    </div>
  );
};

export default Separator;
