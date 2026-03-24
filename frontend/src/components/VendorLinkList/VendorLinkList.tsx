'use client';

import * as React from 'react';
import Link from 'next/link';
import Price from '@/components/Price/Price';
import VendorPill, { VendorName } from '@/components/VendorPill/VendorPill';
import { ExternalLink, TriangleAlert } from 'lucide-react';
import './styles.css';
import { VendorProduct } from '@/api/model';
import clsx from 'clsx';
import { differenceInDays } from 'date-fns';

interface VendorLinkListProps {
  vendorData?: VendorProduct[];
  unit?: string;
  isLoading?: boolean;
}

const SHOW_LAST_UPDATED_WARNING_DAYS = 31;

const VendorLinkList: React.FunctionComponent<VendorLinkListProps> & {
  Skeleton: React.FunctionComponent<VendorLinkListSkeletonProps>;
} = ({ vendorData, unit, isLoading }) => {
  if (isLoading) return <VendorLinkList.Skeleton count={7} />;

  return (
    <div className="vendor-link-list">
      {vendorData?.map((vp) => {
        const lastUpdated = differenceInDays(
          new Date(),
          new Date(vp.lastUpdated),
        );

        const showWarning = lastUpdated >= SHOW_LAST_UPDATED_WARNING_DAYS;

        const hasDiscount = vp.priceBaseAmount > vp.priceFinalAmount;

        const showMetaRow = showWarning;

        return (
          <div className="vendor-link-list__item" key={vp.vendor}>
            <Link
              href={vp.url}
              className={clsx(
                'vendor-link-list__main-link',
                'hover-lift',
                hasDiscount && 'discount',
              )}
            >
              <VendorPill vendor={vp.vendor as VendorName} />
              <div className="vendor-link-list__price-block">
                <Price
                  direction="row"
                  baseAmount={vp.priceBaseAmount}
                  finalAmount={vp.priceFinalAmount}
                />
                <Price.Unit amount={vp.unitPriceFinalAmount} unit={unit!} />
              </div>
              <ExternalLink className="vendor-link-list__external-icon" />
            </Link>

            {showMetaRow && (
              <div className="vendor-link-list__meta-row">
                {showWarning && (
                  <div className="vendor-link-list__last-updated">
                    <TriangleAlert size={12} />
                    <span>Viimati uuendatud {lastUpdated} päeva tagasi</span>
                  </div>
                )}
              </div>
            )}
          </div>
        );
      })}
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
      <div className="vendor-link-list__item" key={i}>
        <div className="vendor-link-list__main-link skeleton" />
      </div>
    ))}
  </div>
);

VendorLinkList.Skeleton = Skeleton;

export default VendorLinkList;
