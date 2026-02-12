'use client';

import * as React from 'react';
import './styles.css';
import clsx from 'clsx';
import Image from 'next/image';
import { Vendor } from '@/api/model';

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
        width={100}
        height={100}
      />
    </div>
  );
};

VendorCard.Skeleton = () => {
  return <div className="vendor-card skeleton" />;
};

VendorCard.Skeleton.displayName = 'VendorCard.Skeleton';

export default VendorCard;
