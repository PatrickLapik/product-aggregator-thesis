import { VendorEnum } from '@/enums/vendors.enum';
import clsx from 'clsx';
import * as React from 'react';
import './styles.css';

interface VendorPillProps {
  kind: VendorEnum;
  className?: string;
}

const VendorPill: React.FunctionComponent<VendorPillProps> = (props) => {
  return (
    <span className={clsx('vendor-pill', props.kind, props.className)}>
      {props.kind}
    </span>
  );
};

export default VendorPill;
