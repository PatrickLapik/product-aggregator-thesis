'use client';

import * as React from 'react';
import { Dialog, VisuallyHidden } from 'radix-ui';
import './styles.css';
import clsx from 'clsx';
import { XIcon } from 'lucide-react';

interface OverlayContentProps {
  bare: boolean;
  title?: string;
  titleHidden: boolean;
  children: React.ReactNode;
}

const OverlayContent: React.FunctionComponent<OverlayContentProps> = ({
  bare,
  title,
  titleHidden,
  children,
}) => {
  if (bare) {
    return (
      <React.Fragment>
        <VisuallyHidden.Root>
          <Dialog.Title>{title ?? 'Dialog'}</Dialog.Title>
        </VisuallyHidden.Root>
        {children}
      </React.Fragment>
    );
  }

  return (
    <React.Fragment>
      <div className="overlay__header">
        {title && titleHidden && (
          <VisuallyHidden.Root>
            <Dialog.Title className="overlay__title">{title}</Dialog.Title>
          </VisuallyHidden.Root>
        )}
        {title && !titleHidden && (
          <Dialog.Title className="overlay__title">{title}</Dialog.Title>
        )}
        <Dialog.Close asChild>
          <button className="overlay__close-button" aria-label="Close">
            <XIcon size={20} />
          </button>
        </Dialog.Close>
      </div>
      <div className="overlay__body">{children}</div>
    </React.Fragment>
  );
};

interface OverlayProps {
  isOpen: boolean;
  onClose: () => void;
  titleHidden?: boolean;
  title?: string;
  children: React.ReactNode;
  className?: string;
  /** Render only the children — no header, close button, or padding. */
  bare?: boolean;
}

const Overlay: React.FunctionComponent<OverlayProps> = ({
  isOpen,
  onClose,
  title,
  children,
  className,
  titleHidden = false,
  bare = false,
}) => {
  const [mounted, setMounted] = React.useState(false);

  React.useEffect(() => {
    if (isOpen) setMounted(true);
  }, [isOpen]);

  const handleAnimationEnd = () => {
    if (!isOpen) setMounted(false);
  };

  if (!mounted) return null;

  return (
    <Dialog.Root open={isOpen} onOpenChange={(open) => !open && onClose()}>
      <Dialog.Portal forceMount>
        <Dialog.Overlay
          className={clsx(
            'overlay__backdrop',
            !isOpen && 'overlay__backdrop--closing',
          )}
          onAnimationEnd={handleAnimationEnd}
        />
        <Dialog.Content
          className={clsx(
            'overlay__content',
            !isOpen && 'overlay__content--closing',
            bare && 'overlay__content--bare',
            className,
          )}
        >
          <OverlayContent bare={bare} title={title} titleHidden={titleHidden}>
            {children}
          </OverlayContent>
        </Dialog.Content>
      </Dialog.Portal>
    </Dialog.Root>
  );
};

export default Overlay;
