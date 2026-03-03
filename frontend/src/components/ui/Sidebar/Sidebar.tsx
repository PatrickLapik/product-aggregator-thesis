'use client';

import * as React from 'react';
import { Dialog } from 'radix-ui';
import './styles.css';
import clsx from 'clsx';
import { XIcon } from 'lucide-react';

interface SidebarProps {
  isOpen: boolean;
  onClose: () => void;
  title?: string;
  children: React.ReactNode;
  footer?: React.ReactNode;
  className?: string;
}

const Sidebar: React.FunctionComponent<SidebarProps> = ({
  isOpen,
  onClose,
  title,
  children,
  footer,
  className,
}) => {
  return (
    <Dialog.Root open={isOpen} onOpenChange={(open) => !open && onClose()}>
      <Dialog.Portal>
        <Dialog.Overlay className="sidebar-backdrop" />
        <Dialog.Content
          className={clsx('sidebar', className)}
          aria-describedby={undefined}
        >
          <div className="sidebar__header">
            {title && (
              <Dialog.Title className="sidebar__title">{title}</Dialog.Title>
            )}
            <Dialog.Close asChild>
              <button
                className="sidebar__close-button"
                aria-label="Close"
              >
                <XIcon size={20} />
              </button>
            </Dialog.Close>
          </div>
          <div className="sidebar__body">{children}</div>
          {footer && <div className="sidebar__footer">{footer}</div>}
        </Dialog.Content>
      </Dialog.Portal>
    </Dialog.Root>
  );
};

export default Sidebar;
