import type { Metadata } from 'next';
import './globals.css';
import LayoutMain from '@/components/ui/LayoutMain/LayoutMain';
import Navbar from '@/components/ui/Navbar/Navbar';
import * as React from 'react';
import Providers from './providers';
import Footer from '@/components/Footer/Footer';

export const metadata: Metadata = {
  title: 'Odavamalt',
  description:
    'Veebi rakendus, mis leiab odavaima poe, kust sinu ostukorv osta',
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html lang="en" suppressHydrationWarning>
      <body id="body">
        <Providers>
          <LayoutMain
            navBarSlot={
              <Navbar
                links={[
                  {
                    id: '1',
                    label: 'Avaleht',
                    href: '/',
                  },
                ]}
              />
            }
            footerSlot={<Footer />}
          >
            {children}
          </LayoutMain>
        </Providers>
      </body>
    </html>
  );
}
