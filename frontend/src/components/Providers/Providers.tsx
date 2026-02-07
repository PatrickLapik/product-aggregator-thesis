'use client';

import * as React from 'react';
import { ThemeProvider } from '../contexts/ThemeContext';

const Providers: React.FunctionComponent<React.PropsWithChildren> = (props) => {
  return <ThemeProvider>{props.children}</ThemeProvider>;
};

export default Providers;
