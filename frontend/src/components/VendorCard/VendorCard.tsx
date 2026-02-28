'use client';

import * as React from 'react';
import './styles.css';
import clsx from 'clsx';
import { Vendor } from '@/api/model';
import Image from '../ui/Image/Image';

interface VendorCardProps {
  vendor: Vendor;
  className?: string;
}

type VendorCardComponent = React.FunctionComponent<VendorCardProps> & {
  Skeleton: React.FunctionComponent;
};

const VendorCard: VendorCardComponent = (props) => {
  return (
    <div className={clsx('vendor-card', props.className)}>
      <Image
        src={props.vendor.logoUrl}
        alt={props.vendor.name}
        className="vendor-logo"
        fill
      />
    </div>
  );
};

VendorCard.Skeleton = () => {
  return <div className="vendor-card skeleton" />;
};

VendorCard.Skeleton.displayName = 'VendorCard.Skeleton';

export default VendorCard;
