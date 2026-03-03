'use client';

import * as React from 'react';
import clsx from 'clsx';
import './styles.css';
import Well from '../Well/Well';
import SearchBar from '@/components/SearchBar/SearchBar';
import BurgerMenu from '@/components/BurgerMenu/BurgerMenu';
import { SearchIcon, ShoppingCartIcon } from 'lucide-react';
import AnchoredPanel from '../AnchoredPanel/AnchoredPanel';
import ShoppingCart from '@/components/ShoppingCart/ShoppingCart';

interface NavbarProps {
  className?: string;
}

const Navbar: React.FunctionComponent<NavbarProps> = (props) => {
  const [cartOpen, setCartOpen] = React.useState(false);

  return (
    <React.Suspense>
      <Well gap="2xl" className={clsx('navigation', props.className)}>
        <BurgerMenu
          links={[
            {
              id: '1',
              label: 'Avaleht',
              href: '/',
            },
            {
              id: '2',
              label: 'Tooted',
              href: '/products',
            },
          ]}
        />
        <SearchBar style={{ width: '100%' }} className="not-show-mobile" />
        <div className="navigation__actions">
          <AnchoredPanel
            sideOffset={12}
            modal={false}
            className="navigation__search-panel not-show-desktop"
            trigger={
              <button className="navigation__search-button not-show-desktop">
                <SearchIcon />
              </button>
            }
          >
            <Well>
              <SearchBar />
            </Well>
          </AnchoredPanel>
          <button
            onClick={() => setCartOpen(true)}
            className="navigation__cart-button"
            aria-label="Open shopping cart"
          >
            <ShoppingCartIcon size={22} />
          </button>
        </div>
      </Well>
      <ShoppingCart isOpen={cartOpen} onClose={() => setCartOpen(false)} />
    </React.Suspense>
  );
};

export default Navbar;
