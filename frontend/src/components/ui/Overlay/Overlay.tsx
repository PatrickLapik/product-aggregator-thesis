'use client';

import * as React from 'react';
import { Dialog } from 'radix-ui';
import './styles.css';
import clsx from 'clsx';
import { XIcon } from 'lucide-react';

interface OverlayProps {
  isOpen: boolean;
  onClose: () => void;
  title?: string;
  children: React.ReactNode;
  className?: string;
}

const Overlay: React.FunctionComponent<OverlayProps> = ({
  isOpen,
  onClose,
  title,
  children,
  className,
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
          className={clsx(
            'overlay__backdrop',
            !isOpen && 'overlay__backdrop--closing',
          )}
          onAnimationEnd={() => {
            if (!isOpen) setMounted(false);
          }}
        />
        <Dialog.Content
          className={clsx(
            'overlay__content',
            !isOpen && 'overlay__content--closing',
            className,
          )}
          aria-describedby={undefined}
          onAnimationEnd={(e) => e.stopPropagation()}
        >
          <div className="overlay__header">
            {title && (
              <Dialog.Title className="overlay__title">{title}</Dialog.Title>
            )}
            <Dialog.Close asChild>
              <button className="overlay__close-button" aria-label="Close">
                <XIcon size={20} />
              </button>
            </Dialog.Close>
          </div>
          <div className="overlay__body">{children}</div>
        </Dialog.Content>
      </Dialog.Portal>
    </Dialog.Root>
  );
};

export default Overlay;
