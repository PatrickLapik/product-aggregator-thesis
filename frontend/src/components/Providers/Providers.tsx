'use client';

import * as React from 'react';
import { ThemeProvider } from '../contexts/ThemeContext';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';

const Providers: React.FunctionComponent<React.PropsWithChildren> = (props) => {
  const [queryClient] = React.useState(() => new QueryClient());
  return (
    <QueryClientProvider client={queryClient}>
      <ThemeProvider>{props.children}</ThemeProvider>
    </QueryClientProvider>
  );
};

export default Providers;
