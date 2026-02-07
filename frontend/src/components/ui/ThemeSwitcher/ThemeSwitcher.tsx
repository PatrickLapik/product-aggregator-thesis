'use client';

import useTheme from '@/components/hooks/useTheme';
import * as React from 'react';
import { Moon, Sun } from 'lucide-react';
import './styles.css';

const ThemeSwitcher: React.FunctionComponent = () => {
  const { theme, toggleTheme } = useTheme();

  const themeClassName = `theme-switcher ${theme}`;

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
