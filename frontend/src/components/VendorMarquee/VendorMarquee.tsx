'use client';

import Vendor from '@/interfaces/Vendor.interface';
import * as React from 'react';
import VendorCard from '../ui/VendorCard/VendorCard';
import Marquee from '../ui/Marquee/Marquee';

const VendorMarquee: React.FunctionComponent = () => {
  const vendors: Vendor[] = [
    {
      id: '1',
      name: 'Rimi',
      imageUrl: '/vendors/rimi-logo.svg',
    },
    {
      id: '2',
      name: 'Prisma',
      imageUrl: '/vendors/prisma-logo.svg',
    },
    {
      id: '3',
      name: 'Selver',
      imageUrl: '/vendors/selver-logo.svg',
    },
    {
      id: '4',
      name: 'Maxima',
      imageUrl: '/vendors/maxima-logo.jpg',
    },
  ];

  return (
    <Marquee>
      {vendors.map((vendor) => (
        <VendorCard key={vendor.id} vendor={vendor} />
      ))}
    </Marquee>
  );
};

export default VendorMarquee;
