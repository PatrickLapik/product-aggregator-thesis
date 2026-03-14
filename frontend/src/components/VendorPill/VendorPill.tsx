'use client';

import clsx from 'clsx';
import * as React from 'react';
import './styles.css';

export type VendorName = 'prisma' | 'rimi' | 'maxima' | 'selver' | 'coop';

interface VendorPillProps {
  vendor: VendorName;
  showName?: boolean;
  className?: string;
}

interface VendorPillGroupProps extends React.HtmlHTMLAttributes<HTMLDivElement> {
  vendors: VendorName[];
}

type VendorPillComponent = React.FunctionComponent<VendorPillProps> & {
  Group: React.FunctionComponent<VendorPillGroupProps>;
};

const VendorPill: VendorPillComponent = ({ showName = true, ...props }) => {
  return (
    <span
      className={clsx('vendor-pill', props.className)}
      style={
        { '--vendor-bg': `var(--${props.vendor}-bg)`, '--vendor-fg': `var(--${props.vendor}-fg)` } as React.CSSProperties
      }
    >
      {showName && props.vendor}
    </span>
  );
};

const VendorPillGroup: React.FunctionComponent<VendorPillGroupProps> = (
  props,
) => {
  return (
    <div className="vendor-pill__group" {...props}>
      {props.vendors.map((vendor) => (
        <VendorPill key={vendor} vendor={vendor} />
      ))}
    </div>
  );
};

VendorPill.Group = VendorPillGroup;

export default VendorPill;
