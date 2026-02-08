'use client';

import Link from 'next/link';
import * as React from 'react';
import clsx from 'clsx';
import './styles.css';
import Well from '../Well/Well';
import ThemeSwitcher from '../ThemeSwitcher/ThemeSwitcher';

interface Navlink {
  id: string;
  label: string;
  href: string;
}

interface NavbarProps {
  links: Navlink[];
  className?: string;
}

const Navbar: React.FunctionComponent<NavbarProps> = (props) => {
  return (
    <Well className={clsx('navigation', props.className)}>
      <div className='navigation-links'>
        {props.links.map((link) => (
          <Link key={link.id} href={link.href}>
            {link.label}
          </Link>
        ))}
      </div>
      <ThemeSwitcher />
    </Well>
  );
};

export default Navbar;
