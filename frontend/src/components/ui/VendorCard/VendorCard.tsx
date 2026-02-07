'use client';

import * as React from 'react';
import './styles.css';
import Vendor from '@/interfaces/Vendor.interface';
import clsx from 'clsx';
import Image from 'next/image';

interface VendorCardProps {
    vendor: Vendor;
    className?: string;
} 

const VendorCard: React.FunctionComponent<VendorCardProps> = (props) => {
  return (
    <div className={clsx('vendor-card', props.className)}>
      <Image src={props.vendor.imageUrl} alt={props.vendor.name} width={100} height={100} />
    </div>
  );
};

export default VendorCard;
