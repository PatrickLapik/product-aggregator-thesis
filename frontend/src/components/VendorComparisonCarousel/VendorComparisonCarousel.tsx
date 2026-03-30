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
}> = ({ cartItems, vendorSummary }) => {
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
                  -
                </Table.Cell>
              </Table.Row>
            );
          }

          const finalAmount =
            itemVendor.priceFinalAmount ?? itemVendor.priceBaseAmount;
          const baseAmount =
            itemVendor.priceBaseAmount ?? itemVendor.priceFinalAmount;

          if (finalAmount == null || baseAmount == null) {
            return (
              <Table.Row key={item.cartItemId}>
                <Table.Cell>
                  -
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

const VendorComparisonCarousel: React.FunctionComponent<
  CheckoutComparisonTableProps
> = ({ summary }) => {
  return (
    <Carousel slideCount={3}>
      {summary.vendorSummaries.map((vendor) => (
        <Row key={vendor.vendorId}>
          <VendorComparisonCard vendor={vendor} />
          <VendorTable vendorSummary={vendor} cartItems={summary.cartItems} />
        </Row>
      ))}
    </Carousel>
  );
};

export default VendorComparisonCarousel;
