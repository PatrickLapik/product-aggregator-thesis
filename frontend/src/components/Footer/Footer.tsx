'use client';

import * as React from 'react';
import Well from '../ui/Well/Well';
import './styles.css';
import Link from 'next/link';
import ThemeSwitcher from '../ui/ThemeSwitcher/ThemeSwitcher';

const Footer: React.FunctionComponent = () => {
  return (
    <Well className="footer__component">
      <ThemeSwitcher className='not-show-mobile' />
      <Link href="/">&copy;2026 Odavamalt</Link>
    </Well>
  );
};

export default Footer;
