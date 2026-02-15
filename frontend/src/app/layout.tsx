import type { Metadata } from 'next';
import './globals.css';
import LayoutMain from '@/components/ui/LayoutMain/LayoutMain';
import Navbar from '@/components/ui/Navbar/Navbar';

export const metadata: Metadata = {
  title: 'Odavamalt',
  description: 'Mugav hinnavõrdlus erinevate e-poodide toodete vahel',
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html lang="en" suppressHydrationWarning>
      <LayoutMain
        navBarSlot={
          <Navbar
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
              {
                id: '3',
                label: 'Kategooriad',
                href: '/categories',
              }
            ]}
          />
        }
        footerSlot={'lmao'}
      >
        {children}
      </LayoutMain>
    </html>
  );
}
