'use client';

import * as React from 'react';
import { Popover } from 'radix-ui';
import './styles.css';
import clsx from 'clsx';

interface AnchorPanelProps {
  open?: boolean;
  onOpenChange?: (open: boolean) => void;
  trigger: React.ReactNode;
  children: React.ReactNode;
  side?: 'top' | 'right' | 'bottom' | 'left';
  sideOffset?: number;
  align?: 'start' | 'center' | 'end';
  className?: string;
  contentStyle?: React.CSSProperties;
  modal?: boolean;
}

const AnchoredPanel: React.FunctionComponent<AnchorPanelProps> = ({
  open,
  onOpenChange,
  trigger,
  children,
  side = 'bottom',
  sideOffset = 8,
  align = 'start',
  className,
  contentStyle,
  modal = false,
}) => {
  return (
    <Popover.Root open={open} onOpenChange={onOpenChange} modal={modal}>
      <Popover.Trigger asChild>{trigger}</Popover.Trigger>
      <Popover.Portal>
        <Popover.Content
          className={clsx('anchored-panel', className)}
          side={side}
          sideOffset={sideOffset}
          align={align}
          style={contentStyle}
        >
          {children}
        </Popover.Content>
      </Popover.Portal>
    </Popover.Root>
  );
};

export default AnchoredPanel;
