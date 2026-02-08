'use client';

import * as React from 'react';
import VendorCard from '../ui/VendorCard/VendorCard';
import Marquee from '../ui/Marquee/Marquee';
import { useGetVendors } from '@/api/vendors/vendors';

const VendorMarquee: React.FunctionComponent = () => {
  const { data, isLoading } = useGetVendors();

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
