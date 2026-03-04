'use client';

import * as React from 'react';
import { Collapsible as RadixCollapsible } from 'radix-ui';
import './styles.css';
import clsx from 'clsx';

interface CollapsibleProps {
  open?: boolean;
  onOpenChange?: (open: boolean) => void;
  defaultOpen?: boolean;
  title: string;
  icon?: React.ElementType;
  children: React.ReactNode;
  className?: string;
}

const Collapsible: React.FunctionComponent<CollapsibleProps> = ({
  icon: Icon,
  title,
  children,
  open,
  onOpenChange,
  defaultOpen,
  className,
}) => {
  return (
    <RadixCollapsible.Root
      open={open}
      onOpenChange={onOpenChange}
      defaultOpen={defaultOpen}
      className={clsx('collapsible__component', className)}
    >
      <RadixCollapsible.Trigger className="collapsible__summary">
        {Icon && <Icon className="collapsible__icon" />}
        {title}
      </RadixCollapsible.Trigger>
      <RadixCollapsible.Content className="collapsible__content">
        {children}
      </RadixCollapsible.Content>
    </RadixCollapsible.Root>
  );
};

export default Collapsible;
