'use client';

import * as React from 'react';
import './styles.css';
import { Menu } from 'lucide-react';
import AnchoredPanel from '../ui/AnchoredPanel/AnchoredPanel';
import Well from '../ui/Well/Well';
import ThemeSwitcher from '../ui/ThemeSwitcher/ThemeSwitcher';

export interface Navlink {
  id: string;
  label: string;
  href: string;
}

interface BurgerMenuProps {
  links?: Navlink[];
}

const BurgerMenu: React.FunctionComponent<BurgerMenuProps> = (props) => {
  return (
    <AnchoredPanel
      sideOffset={12}
      modal={false}
      className="burger-menu__panel"
      trigger={
        <button className="burger-menu__button">
          <Menu />
        </button>
      }
    >
      <Well className="burger-menu__content">
        {props.links?.map((link) => (
          <a key={link.id} href={link.href} className="burger-menu__link">
            {link.label}
          </a>
        ))}
        <ThemeSwitcher />
      </Well>
    </AnchoredPanel>
  );
};

export default BurgerMenu;
