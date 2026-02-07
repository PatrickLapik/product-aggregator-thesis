'use client';

import * as React from 'react';
import Block from '../../components/ui/Block/Block';
import Input from '../../components/ui/Input/Input';
import Well from '../../components/ui/Well/Well';
import Button from '@/components/ui/Button/Button';
import { Search } from 'lucide-react';
import Row from '@/components/ui/Row/Row';
import Marquee from '@/components/ui/Marquee/Marquee';

const Landing: React.FunctionComponent = () => {
  return (
    <React.Fragment>
      <Block style={{ textAlign: 'center' }}>
        <Well>
          <h1>Odavamalt</h1>
          <p>Leia parim hind toidukaupadele</p>
          <Row>
            <Input className="expand" placeholder="Otsi mingit ägedat toodet" />
            <Button icon={Search} size="md" className="expand-mobile">
              Otsi
            </Button>
          </Row>
        </Well>
      </Block>
      <Block>
        <Well>
          <Marquee>
            <div>Rimi</div>
            <div>Coop</div>
            <div>Selver</div>
            <div>Prisma</div>
            <div>Maxima</div>
          </Marquee>
        </Well>
      </Block>
    </React.Fragment>
  );
};

export default Landing;
