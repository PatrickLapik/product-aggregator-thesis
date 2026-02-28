'use client';

import * as React from 'react';
import Link from 'next/link';
import Price from '@/components/Price/Price';
import VendorPill, { VendorName } from '@/components/VendorPill/VendorPill';
import { ExternalLink } from 'lucide-react';
import './styles.css';
import { VendorProduct } from '@/api/model';

interface VendorLinkListProps {
  vendorData?: VendorProduct[];
  unit?: string;
  isLoading?: boolean;
}

const VendorLinkList: React.FunctionComponent<VendorLinkListProps> & {
  Skeleton: React.FunctionComponent<VendorLinkListSkeletonProps>;
} = ({ vendorData, unit, isLoading }) => {
  if (isLoading) {
    return <VendorLinkList.Skeleton count={3} />;
  }
  return (
    <div className="vendor-link-list">
      {vendorData?.map((vp) => (
        <Link href={vp.url} key={vp.vendor} className="vendor-link-list__item">
          <VendorPill vendor={vp.vendor as VendorName} />
          <div>
            <Price
              direction="row"
              baseAmount={vp.priceBaseAmount}
              finalAmount={vp.priceFinalAmount}
            />
            <Price.Unit amount={vp.unitPriceFinalAmount} unit={unit!} />
          </div>
          <ExternalLink />
        </Link>
      ))}
    </div>
  );
};

interface VendorLinkListSkeletonProps {
  count?: number;
}

const Skeleton: React.FunctionComponent<VendorLinkListSkeletonProps> = ({
  count = 3,
}) => (
  <div className="vendor-link-list">
    {Array.from({ length: count }).map((_, i) => (
      <div className="vendor-link-list__item skeleton" key={i} />
    ))}
  </div>
);

VendorLinkList.Skeleton = Skeleton;

export default VendorLinkList;
