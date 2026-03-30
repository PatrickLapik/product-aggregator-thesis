'use client';

import * as React from 'react';
import clsx from 'clsx';
import './styles.css';
import Well from '../Well/Well';
import BurgerMenu from '@/components/BurgerMenu/BurgerMenu';
import { ShoppingCartIcon } from 'lucide-react';
import ShoppingCart from '@/components/ShoppingCart/ShoppingCart';
import Link from 'next/link';
import {
  SearchOverlay,
  SearchTrigger,
} from '@/components/SearchOverlay/SearchOverlay';
import Button from '../Button/Button';
import useShoppingCart from '@/components/Providers/ShoppingCartProviders';

const NAV_LINKS = [
  { id: '1', label: 'Avaleht', href: '/' },
  { id: '2', label: 'Tooted', href: '/products' },
  { id: '3', label: 'Võrdle', href: '/checkout' },
];

interface NavbarProps {
  className?: string;
}

const Navbar: React.FunctionComponent<NavbarProps> = (props) => {
  const [cartOpen, setCartOpen] = React.useState(false);
  const [searchOpen, setSearchOpen] = React.useState(false);

  React.useEffect(() => {
    const handleKeyDown = (e: KeyboardEvent) => {
      if (e.key === 'k' && e.ctrlKey) {
        e.preventDefault();
        setSearchOpen(true);
      }
      if (e.key === 'Escape' && searchOpen) {
        setSearchOpen(false);
      }
    };
    window.addEventListener('keydown', handleKeyDown);
    return () => window.removeEventListener('keydown', handleKeyDown);
  }, [searchOpen]);
  
  const { itemCount } = useShoppingCart();

  return (
    <React.Suspense>
      <Well gap="2xl" className={clsx('navigation', props.className)}>
        <BurgerMenu links={NAV_LINKS} />
        <nav className="navigation__links not-show-mobile">
          {NAV_LINKS.map((link) => (
            <Link key={link.id} href={link.href} className="navigation__link">
              {link.label}
            </Link>
          ))}
        </nav>
        <div className="navigation__actions">
          <SearchTrigger onClick={() => setSearchOpen(true)} />
          <Button
            onClick={() => setCartOpen(true)}
            className="navigation__cart-button"
            aria-label="Open shopping cart"
            theme="icon"
            notificationCount={itemCount}
            leftIcon={ShoppingCartIcon}
          />
        </div>
      </Well>
      <SearchOverlay isOpen={searchOpen} onClose={() => setSearchOpen(false)} />
      <ShoppingCart isOpen={cartOpen} onClose={() => setCartOpen(false)} />
    </React.Suspense>
  );
};

export default Navbar;
