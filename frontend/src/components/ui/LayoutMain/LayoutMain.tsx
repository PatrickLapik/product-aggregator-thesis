'use client';

import * as React from 'react';
import './styles.css';
import Providers from '@/components/Providers/Providers';

interface LayoutMainProps extends React.PropsWithChildren {
  footerSlot: React.ReactNode;
  navBarSlot: React.ReactNode;
}

const LayoutMain: React.FunctionComponent<LayoutMainProps> = (props) => {
  return (
      <body id="body">
        <Providers>
          <div id="page">
            <nav className='navbar'>{props.navBarSlot}</nav>
            <main className='main-content'>{props.children}</main>
            <footer className='footer'>{props.footerSlot}</footer>
          </div>
        </Providers>
      </body>
  );
};

export default LayoutMain;
