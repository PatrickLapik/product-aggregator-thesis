'use client';

import * as React from 'react';
import clsx from 'clsx';
import './styles.css';
import Well from '../Well/Well';
import SearchBar from '@/components/SearchBar/SearchBar';
import BurgerMenu from '@/components/BurgerMenu/BurgerMenu';
import { useAnchoredPanel } from '@/components/hooks/useAnchoredPanel';
import { SearchIcon } from 'lucide-react';
import AnchoredPanel from '../AnchoredPanel/AnchoredPanel';

interface NavbarProps {
  className?: string;
}

const Navbar: React.FunctionComponent<NavbarProps> = (props) => {
  const { triggerRef, panelRef, ...rest } = useAnchoredPanel<HTMLButtonElement>(
    {
      offset: 12,
      closeOnOutsideClick: false,
    },
  );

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
        <button
          ref={triggerRef}
          onClick={rest.toggle}
          className="navigation__search-button not-show-desktop"
        >
          <SearchIcon />
        </button>
        <AnchoredPanel
          panelRef={panelRef}
          position={rest.position}
          isOpen={rest.isOpen}
          className="navigation__search-panel not-show-desktop"
        >
          <Well>
            <SearchBar />
          </Well>
        </AnchoredPanel>
      </Well>
    </React.Suspense>
  );
};

export default Navbar;
