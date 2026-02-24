'use client';

import * as React from 'react';
import Block from '../../components/ui/Block/Block';
import Well from '../../components/ui/Well/Well';
import VendorMarquee from '@/components/VendorMarquee/VendorMarquee';
import Separator from '@/components/ui/Separator/Separator';

const Landing: React.FunctionComponent = () => {
  return (
    <React.Fragment>
      <Block style={{ textAlign: 'center' }}>
        <Well gap="xl" direction="column">
          <h1>Odavamalt</h1>
          <p>Leia parim pood kust ostukorv osta</p>
          <Separator text="Praegu toetatud poed" />
          <VendorMarquee />
        </Well>
      </Block>
    </React.Fragment>
  );
};

export default Landing;
