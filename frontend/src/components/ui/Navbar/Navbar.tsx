'use client';

import Link from 'next/link';
import * as React from 'react';
import clsx from 'clsx';
import './styles.css';
import Well from '../Well/Well';
import ThemeSwitcher from '../ThemeSwitcher/ThemeSwitcher';
import SearchBar from '@/components/SearchBar/SearchBar';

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
    <React.Suspense>
      <Well gap="2xl" className={clsx('navigation', props.className)}>
        <div className="navigation-links">
          {props.links.map((link) => (
            <Link key={link.id} href={link.href}>
              {link.label}
            </Link>
          ))}
        </div>
        <SearchBar />
        <ThemeSwitcher />
      </Well>
    </React.Suspense>
  );
};

export default Navbar;
