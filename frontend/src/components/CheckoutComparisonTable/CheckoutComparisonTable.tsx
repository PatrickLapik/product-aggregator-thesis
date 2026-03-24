'use client';

import * as React from 'react';
import type { CheckoutSummary } from '@/api/model';
import Price from '@/components/Price/Price';
import Table from '@/components/ui/Table/Table';
import VendorPill, { VendorName } from '@/components/VendorPill/VendorPill';

interface CheckoutComparisonTableProps {
  summary: CheckoutSummary;
}

const toVendorPillName = (name: string) =>
  name.toLowerCase().replace(/\s+/g, '') as VendorName;

const CheckoutComparisonTable: React.FunctionComponent<
  CheckoutComparisonTableProps
> = ({ summary }) => {
  const vendorSummaries = summary.vendorSummaries;
  const cartItems = summary.cartItems;

  const vendorColumns = React.useMemo(() => {
    const map = new Map<
      string,
      { vendorId: string; vendorName: string; vendorRank: number }
    >();

    vendorSummaries.forEach((vendor) => {
      map.set(vendor.vendorId, {
        vendorId: vendor.vendorId,
        vendorName: vendor.vendorName,
        vendorRank: vendor.vendorRank,
      });
    });

    cartItems.forEach((item) => {
      item.vendors.forEach((vendor) => {
        if (!map.has(vendor.vendorId)) {
          map.set(vendor.vendorId, {
            vendorId: vendor.vendorId,
            vendorName: vendor.vendorName,
            vendorRank: vendor.vendorRank,
          });
        }
      });
    });

    return Array.from(map.values()).sort((a, b) => a.vendorRank - b.vendorRank);
  }, [vendorSummaries, cartItems]);

  return (
    <Table>
      <thead>
        <Table.Row>
          {vendorColumns.map((vendor) => (
            <Table.Header
              align="center"
              contentAlign="center"
              key={vendor.vendorId}
            >
              <VendorPill vendor={toVendorPillName(vendor.vendorName)} />
            </Table.Header>
          ))}
        </Table.Row>
      </thead>

      <tbody>
        {summary == null && (
          <Table.Row>
            <Table.Cell>Laadimine...</Table.Cell>
            {vendorColumns.map((vendor) => (
              <Table.Cell
                align="center"
                contentAlign="center"
                key={vendor.vendorId}
              >
                -
              </Table.Cell>
            ))}
          </Table.Row>
        )}

        {summary != null &&
          cartItems.map((item) => (
            <Table.Row key={item.cartItemId}>
              {vendorColumns.map((vendor) => {
                const itemVendor = item.vendors.find(
                  (v) => v.vendorId === vendor.vendorId,
                );

                if (!itemVendor) {
                  return (
                    <Table.Cell
                      align="center"
                      contentAlign="center"
                      key={vendor.vendorId}
                    >
                      -
                    </Table.Cell>
                  );
                }

                const finalAmount =
                  itemVendor.priceFinalAmount ?? itemVendor.priceBaseAmount;
                const baseAmount =
                  itemVendor.priceBaseAmount ?? itemVendor.priceFinalAmount;

                if (finalAmount == null || baseAmount == null) {
                  return (
                    <Table.Cell
                      align="center"
                      contentAlign="center"
                      key={vendor.vendorId}
                    >
                      -
                    </Table.Cell>
                  );
                }

                const matchLabel =
                  itemVendor.matchType === 'Exact' ? 'Täpne vaste' : 'Asendus';

                return (
                  <Table.Cell
                    align="center"
                    contentAlign="center"
                    key={vendor.vendorId}
                  >
                    <Price baseAmount={baseAmount} finalAmount={finalAmount} />
                    <small>{matchLabel}</small>
                  </Table.Cell>
                );
              })}
            </Table.Row>
          ))}
      </tbody>
    </Table>
  );
};

export default CheckoutComparisonTable;
