'use client';

import * as React from 'react';
import { Moon, Sun } from 'lucide-react';
import './styles.css';
import { useTheme } from 'next-themes';

const ThemeSwitcher: React.FunctionComponent = () => {
  const { resolvedTheme, setTheme } = useTheme();
  const [mounted, setMounted] = React.useState(false);

  React.useEffect(() => setMounted(true), []);
  
  if (!mounted) return null;

  const toggleTheme = () => {
    setTheme(resolvedTheme === 'light' ? 'dark' : 'light');
  };

  const themeClassName = `theme-switcher ${mounted ? resolvedTheme : ''}`;

  return (
    <button
      onClick={toggleTheme}
      aria-label="Vaheta teema"
      className={themeClassName}
    >
      <div className="circle">
        <Sun className="icon sun" />
        <Moon className="icon moon" />
      </div>
      <div className="pill"></div>
    </button>
  );
};

export default ThemeSwitcher;
