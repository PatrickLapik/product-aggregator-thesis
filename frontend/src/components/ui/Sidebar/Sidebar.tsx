'use client';

import * as React from 'react';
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
  // Close on Escape key
  React.useEffect(() => {
    if (!isOpen) return;
    const handler = (e: KeyboardEvent) => {
      if (e.key === 'Escape') onClose();
    };
    document.addEventListener('keydown', handler);
    return () => document.removeEventListener('keydown', handler);
  }, [isOpen, onClose]);

  // Prevent body scroll when open
  React.useEffect(() => {
    if (isOpen) {
      document.body.style.overflow = 'hidden';
    } else {
      document.body.style.overflow = '';
    }
    return () => {
      document.body.style.overflow = '';
    };
  }, [isOpen]);

  return (
    <React.Fragment>
      <div
        className={clsx('sidebar-backdrop', isOpen && 'sidebar-backdrop--open')}
        onClick={onClose}
      />
      <aside
        className={clsx('sidebar', isOpen && 'sidebar--open', className)}
        aria-hidden={!isOpen}
      >
        <div className="sidebar__header">
          {title && <h2 className="sidebar__title">{title}</h2>}
          <button
            className="sidebar__close-button"
            onClick={onClose}
            aria-label="Close"
          >
            <XIcon size={20} />
          </button>
        </div>
        <div className="sidebar__body">{children}</div>
        {footer && <div className="sidebar__footer">{footer}</div>}
      </aside>
    </React.Fragment>
  );
};

export default Sidebar;
