'use client';

import * as React from 'react';
import Block from '../../components/ui/Block/Block';
import Input from '../../components/ui/Input/Input';
import Well from '../../components/ui/Well/Well';
import Button from '@/components/ui/Button/Button';
import { Search } from 'lucide-react';
import Row from '@/components/ui/Row/Row';
import VendorMarquee from '@/components/VendorMarquee/VendorMarquee';
import Separator from '@/components/ui/Separator/Separator';
import SearchBar from '@/components/SearchBar/SearchBar';

const Landing: React.FunctionComponent = () => {
  return (
    <React.Fragment>
      <Block style={{ textAlign: 'center' }}>
        <Well gap="xl" direction="column">
          <h1>Odavamalt</h1>
          <p>Leia parim hind lemmikutele toidukaupadele</p>
          <Row>
            <Input className="expand" placeholder="Otsi ägedat toodet" />
            <Button icon={Search} size="md">
              Otsi
            </Button>
          </Row>
          <Separator text="Poodides" />
          <VendorMarquee />
          <SearchBar />
        </Well>
      </Block>
    </React.Fragment>
  );
};

export default Landing;
