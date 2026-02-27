'use client';

import * as React from 'react';
import './styles.css';
import { Menu } from 'lucide-react';
import { useAnchoredPanel } from '../hooks/useAnchoredPanel';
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
  const { triggerRef, panelRef, ...rest } = useAnchoredPanel<HTMLButtonElement>(
    {
      offset: 12,
      closeOnOutsideClick: false,
    },
  );

  return (
    <React.Fragment>
      <button
        className="burger-menu__button"
        ref={triggerRef}
        onClick={rest.toggle}
      >
        <Menu />
      </button>
      <AnchoredPanel
        panelRef={panelRef}
        className="burger-menu__panel"
        isOpen={rest.isOpen}
        position={rest.position}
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
    </React.Fragment>
  );
};

export default BurgerMenu;
