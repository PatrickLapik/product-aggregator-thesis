'use client';

import * as React from 'react';
import { Label as RadixLabel } from 'radix-ui';
import './styles.css';
import clsx from 'clsx';

interface LabelProps extends React.ComponentPropsWithoutRef<typeof RadixLabel.Root> {
  text: string;
}

const Label: React.FunctionComponent<LabelProps> = ({ text, className, ...props }) => {
  return (
    <RadixLabel.Root className={clsx(className, 'label__component')} {...props}>
      {text}
    </RadixLabel.Root>
  );
};

export default Label;
