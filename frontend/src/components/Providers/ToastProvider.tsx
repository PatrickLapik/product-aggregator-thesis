'use client';

import * as React from 'react';
import { Toast } from 'radix-ui';

type ToastItem = {
  id: number;
  title?: string;
  description: string;
  variant?: 'default' | 'error' | 'success';
};

type ToastContextValue = {
  add: (toast: Omit<ToastItem, 'id'>) => void;
};

const ToastContext = React.createContext<ToastContextValue | null>(null);

let _id = 0;

export function ToastProvider({ children }: { children: React.ReactNode }) {
  const [toasts, setToasts] = React.useState<ToastItem[]>([]);

  const add = React.useCallback((toast: Omit<ToastItem, 'id'>) => {
    setToasts((prev) => [...prev, { ...toast, id: ++_id }]);
  }, []);

  return (
    <ToastContext.Provider value={{ add }}>
      <Toast.Provider swipeDirection="right">
        {children}

        {toasts.map((t) => (
          <Toast.Root
            key={t.id}
            onOpenChange={(open) => {
              if (!open) setToasts((prev) => prev.filter((x) => x.id !== t.id));
            }}
            data-variant={t.variant}
          >
            {t.title && <Toast.Title>{t.title}</Toast.Title>}
            <Toast.Description>{t.description}</Toast.Description>
            <Toast.Close aria-label="Close">
              <span aria-hidden>×</span>
            </Toast.Close>
          </Toast.Root>
        ))}

        <Toast.Viewport />
      </Toast.Provider>
    </ToastContext.Provider>
  );
}

export function useToast() {
  const ctx = React.useContext(ToastContext);
  if (!ctx) throw new Error('useToast must be used within ToastProvider');
  return ctx.add;
}