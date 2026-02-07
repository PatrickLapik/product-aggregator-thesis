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
    <html lang="en">
      <body id="body" className="light">
        <Providers>
          <div id="page">
            <nav>{props.navBarSlot}</nav>
            <main>{props.children}</main>
            <footer>{props.footerSlot}</footer>
          </div>
        </Providers>
      </body>
    </html>
  );
};

export default LayoutMain;
