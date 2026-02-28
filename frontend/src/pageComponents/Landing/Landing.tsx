'use client';

import * as React from 'react';
import Block from '../../components/ui/Block/Block';
import Well from '../../components/ui/Well/Well';
import VendorMarquee from '@/components/VendorMarquee/VendorMarquee';
import Separator from '@/components/ui/Separator/Separator';

const Landing: React.FunctionComponent = () => {
  return (
    <Block style={{ textAlign: 'center' }}>
      <Well gap="xl" direction="column">
        <h1>Odavamalt</h1>
        <p>Leia odavaim pood, kust oma ostukorvi eest tasuda</p>
        <Separator text="Toetatud poed" />
        <VendorMarquee />
      </Well>
    </Block>
  );
};

export default Landing;
