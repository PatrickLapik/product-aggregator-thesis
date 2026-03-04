'use client';

import * as React from 'react';
import './styles.css';
import { Menu } from 'lucide-react';
import Sidebar from '../ui/Sidebar/Sidebar';
import ThemeSwitcher from '../ui/ThemeSwitcher/ThemeSwitcher';
import Link from 'next/link';

export interface Navlink {
  id: string;
  label: string;
  href: string;
}

interface BurgerMenuProps {
  links?: Navlink[];
}

const BurgerMenu: React.FunctionComponent<BurgerMenuProps> = (props) => {
  const [isOpen, setIsOpen] = React.useState(false);

  return (
    <React.Fragment>
      <button
        className="burger-menu__button not-show-desktop"
        onClick={() => setIsOpen(true)}
        aria-label="Open menu"
      >
        <Menu />
      </button>
      <Sidebar isOpen={isOpen} onClose={() => setIsOpen(false)} title="Menüü" position='left' style={{ maxWidth: '16rem'}} >
        <nav className="burger-menu__content">
          {props.links?.map((link) => (
            <Link
              key={link.id}
              href={link.href}
              className="burger-menu__link"
              onClick={() => setIsOpen(false)}
            >
              {link.label}
            </Link>
          ))}
          <ThemeSwitcher />
        </nav>
      </Sidebar>
    </React.Fragment>
  );
};

export default BurgerMenu;
