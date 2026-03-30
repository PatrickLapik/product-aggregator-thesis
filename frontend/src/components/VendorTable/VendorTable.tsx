'use client';

import * as React from 'react';
import { CheckoutSummaryCartItem, VendorSummary } from '@/api/model';
import Table from '@/components/ui/Table/Table';
import CartItemVendorCard from '../CartItemVendorCard/CartItemVendorCard';

const VendorTable: React.FunctionComponent<{
  cartItems: CheckoutSummaryCartItem[];
  vendorSummary: VendorSummary;
}> & {
  Skeleton: React.FunctionComponent<{ rowCount: number }>;
} = ({ cartItems, vendorSummary }) => {
  return (
    <Table>
      <tbody>
        {cartItems.map((item) => {
          const itemVendor = item.vendors.find(
            (v) => v.vendorId === vendorSummary.vendorId,
          );

          if (!itemVendor) {
            return (
              <Table.Row key={item.cartItemId}>
                <Table.Cell>
                  <CartItemVendorCard.NoSubstitute />
                </Table.Cell>
              </Table.Row>
            );
          }

          return (
            <Table.Row key={item.cartItemId}>
              <Table.Cell>
                <CartItemVendorCard vendor={itemVendor} />
              </Table.Cell>
            </Table.Row>
          );
        })}
      </tbody>
    </Table>
  );
};

const VendorTableSkeleton: React.FunctionComponent<{ rowCount: number }> = ({
  rowCount,
}) => {
  return (
    <Table>
      <tbody>
        {Array.from({ length: rowCount }).map((_, i) => (
          <Table.Row key={i}>
            <Table.Cell>
              <CartItemVendorCard.Skeleton />
            </Table.Cell>
          </Table.Row>
        ))}
      </tbody>
    </Table>
  );
};

VendorTable.Skeleton = VendorTableSkeleton;

export default VendorTable;