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
  position?: 'left' | 'right';
  style?: React.CSSProperties;
}

const Sidebar: React.FunctionComponent<SidebarProps> = ({
  isOpen,
  onClose,
  title,
  children,
  footer,
  className,
  position = 'right',
  style,
}) => {
  const [mounted, setMounted] = React.useState(false);

  React.useEffect(() => {
    if (isOpen) setMounted(true);
  }, [isOpen]);

  if (!mounted) return null;

  return (
    <Dialog.Root open={isOpen} onOpenChange={(open) => !open && onClose()}>
      <Dialog.Portal forceMount>
        <Dialog.Overlay
          className={clsx('sidebar-backdrop', !isOpen && 'sidebar-backdrop--closing')}
          onAnimationEnd={() => {
            if (!isOpen) setMounted(false);
          }}
        />
        <Dialog.Content
          className={clsx('sidebar', `sidebar__${position}`, !isOpen && 'sidebar--closing', className)}
          style={style}
          aria-describedby={undefined}
          onAnimationEnd={(e) => e.stopPropagation()}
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
