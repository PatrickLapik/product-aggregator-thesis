'use client';

import * as React from 'react';
import './styles.css';
import { VendorSummary } from '@/api/model';
import clsx from 'clsx';
import Price from '../Price/Price';

interface VendorComparisonCardProps {
  vendor: VendorSummary;
  className?: string;
}

const VendorComparisonCard: React.FunctionComponent<
  VendorComparisonCardProps
> = ({ vendor, className }) => {
  const vendorKey = vendor.vendorName.toLowerCase().replace(/\s+/g, '');
  const rankLabel = `${vendor.vendorRank}.`;
  const coveragePercent =
    vendor.totalItems > 0
      ? Math.round((vendor.coveredItems / vendor.totalItems) * 100)
      : 0;
  const missingItems = Math.max(vendor.totalItems - vendor.coveredItems, 0);

  return (
    <article
      className={clsx('vendor-comparison-card', 'hover-lift', className)}
      style={
        {
          '--vendor-bg': `var(--${vendorKey}-bg)`,
        } as React.CSSProperties
      }
    >
      <header className="vendor-comparison-card__head">
        <h5 className="vendor-comparison-card__name">{rankLabel} {vendor.vendorName}</h5>
      </header>

      <div className="vendor-comparison-card__price-wrap">
        <Price baseAmount={vendor.totalCost} finalAmount={vendor.totalCost} />
      </div>

      <div className="vendor-comparison-card__metrics">
        <div className="vendor-comparison-card__metric">
          <span className="vendor-comparison-card__metric-label">Kaetus</span>
          <span className="vendor-comparison-card__metric-value">
            {vendor.coveredItems}/{vendor.totalItems} ({coveragePercent}%)
          </span>
        </div>

        <div className="vendor-comparison-card__metric">
          <span className="vendor-comparison-card__metric-label">Täpsed vasted</span>
          <span className="vendor-comparison-card__metric-value">
            {vendor.exactCount}
          </span>
        </div>

        <div className="vendor-comparison-card__metric">
          <span className="vendor-comparison-card__metric-label">Asendused</span>
          <span className="vendor-comparison-card__metric-value">
            {vendor.substituteCount}
          </span>
        </div>

        <div className="vendor-comparison-card__metric">
          <span className="vendor-comparison-card__metric-label">Puuduvad</span>
          <span className="vendor-comparison-card__metric-value">{missingItems}</span>
        </div>
      </div>
    </article>
  );
};

export default VendorComparisonCard;
