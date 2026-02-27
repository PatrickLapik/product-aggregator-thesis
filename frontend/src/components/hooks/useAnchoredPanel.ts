'use client';

import * as React from 'react';

export function useAnchoredPanel<T extends HTMLElement = HTMLElement>({
  offset = 8,
  closeOnOutsideClick = true,
} = {}) {
  const triggerRef = React.useRef<T>(null);
  const panelRef = React.useRef<HTMLDivElement>(null);
  const [isOpen, setIsOpen] = React.useState(false);
  const [position, setPosition] = React.useState({ top: 0, left: 0, width: 0 });

  const updatePosition = React.useCallback(() => {
    if (!triggerRef.current) return;
    const rect = triggerRef.current.getBoundingClientRect();
    setPosition({
      top: rect.bottom + window.scrollY + offset,
      left: rect.left + window.scrollX,
      width: rect.width,
    });
  }, [offset]);

  const open = React.useCallback(() => {
    updatePosition();
    setIsOpen(true);
  }, [updatePosition]);

  const close = React.useCallback(() => setIsOpen(false), []);
  const toggle = React.useCallback(
    () => (isOpen ? close() : open()),
    [isOpen, open, close],
  );

  // Reposition on scroll/resize
  React.useEffect(() => {
    if (!isOpen) return;
    window.addEventListener('scroll', updatePosition, true);
    window.addEventListener('resize', updatePosition);
    return () => {
      window.removeEventListener('scroll', updatePosition, true);
      window.removeEventListener('resize', updatePosition);
    };
  }, [isOpen, updatePosition]);

  // Close on outside click
  React.useEffect(() => {
    if (!isOpen || !closeOnOutsideClick) return;
    const handler = (e: MouseEvent) => {
      if (
        panelRef.current &&
        !panelRef.current.contains(e.target as Node) &&
        triggerRef.current &&
        !triggerRef.current.contains(e.target as Node)
      ) {
        close();
      }
    };
    document.addEventListener('mousedown', handler);
    return () => document.removeEventListener('mousedown', handler);
  }, [isOpen, close, closeOnOutsideClick]);

  return { triggerRef, panelRef, isOpen, position, open, close, toggle };
}
