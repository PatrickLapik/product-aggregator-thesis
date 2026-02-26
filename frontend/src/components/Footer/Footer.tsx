'use client';

import * as React from 'react';
import Well from '../ui/Well/Well';
import './styles.css';
import Link from 'next/link';

const Footer: React.FunctionComponent = () => {
  return (
    <Well className="footer__component">
      <Link href="https://odavamalt.ee/">&copy;2026 Odavamalt</Link>
    </Well>
  );
};

export default Footer;
