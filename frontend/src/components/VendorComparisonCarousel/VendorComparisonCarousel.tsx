'use client';

import * as React from 'react';
import {
  CheckoutSummaryCartItem,
  VendorSummary,
  type CheckoutSummary,
} from '@/api/model';
import Table from '@/components/ui/Table/Table';
import VendorComparisonCard from '../VendorComparisonCard/VendorComparisonCard';
import Carousel from '../ui/Carousel/Carousel';
import Row from '../ui/Row/Row';
import CartItemVendorCard from '../CartItemVendorCard/CartItemVendorCard';

interface CheckoutComparisonTableProps {
  summary: CheckoutSummary;
  isLoading?: boolean;
}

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
                <Table.Cell>-</Table.Cell>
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

const VendorComparisonCarousel: React.FunctionComponent<
  CheckoutComparisonTableProps
> = ({ summary, isLoading }) => {

  return (
    <Carousel slideCount={3}>
      {!isLoading
        ? summary.vendorSummaries.map((vendor) => (
            <Row key={vendor.vendorId}>
              <VendorComparisonCard vendor={vendor} />
              <VendorTable
                vendorSummary={vendor}
                cartItems={summary.cartItems}
              />
            </Row>
          ))
        : Array.from({ length: 5 }).map((_, i) => (
            <Row key={i}>
              <VendorComparisonCard.Skeleton />
              <VendorTable.Skeleton rowCount={6} />
            </Row>
          ))}
    </Carousel>
  );
};

export default VendorComparisonCarousel;
