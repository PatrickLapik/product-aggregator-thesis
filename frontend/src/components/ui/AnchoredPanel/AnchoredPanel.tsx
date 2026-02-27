'use client';

import * as React from 'react';

interface AnchorPanelProps {
  panelRef: React.RefObject<HTMLDivElement | null>;
  isOpen: boolean;
  position: { top: number; left: number; width: number };
  minWidth?: number;
  children: React.ReactNode;
  style?: React.CSSProperties;
  className?: string;
}

const AnchoredPanel: React.FunctionComponent<AnchorPanelProps> = ({
  panelRef,
  isOpen,
  position,
  minWidth,
  children,
  style,
  className,
}) => {
  if (!isOpen) return null;
  return (
    <div
      ref={panelRef}
      className={className}
      style={{
        position: 'absolute',
        top: position.top,
        left: position.left,
        zIndex: 999,
        ...style,
        minWidth: minWidth ?? position.width,
      }}
    >
      {children}
    </div>
  );
};

export default AnchoredPanel;
