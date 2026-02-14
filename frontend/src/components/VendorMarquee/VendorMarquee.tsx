'use client';

import * as React from 'react';
import VendorCard from '../VendorCard/VendorCard';
import Marquee from '../ui/Marquee/Marquee';
import { useGetAllVendors } from '@/api/vendors/vendors';

const VendorMarquee: React.FunctionComponent = () => {
  const { data, isLoading } = useGetAllVendors();

  const vendors = data?.data;

  return (
    <Marquee>
      {isLoading
        ? Array.from({ length: 5 }).map((_, index) => (
            <VendorCard.Skeleton key={index} />
          ))
        : vendors?.map((vendor) => (
            <VendorCard key={vendor.id} vendor={vendor} />
          ))}
    </Marquee>
  );
};

export default VendorMarquee;
