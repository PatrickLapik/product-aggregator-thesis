'use client';

import * as React from 'react';
import { Moon, Sun } from 'lucide-react';
import './styles.css';
import { useTheme } from 'next-themes';

interface ThemeSwitcherProps {className?: string;}

type ThemeSwitcherComponent = React.FunctionComponent<ThemeSwitcherProps> & {
  Skeleton: React.FunctionComponent;
};

const ThemeSwitcher: ThemeSwitcherComponent = ({ className }) => {
  const { resolvedTheme, setTheme } = useTheme();
  const [mounted, setMounted] = React.useState(false);

  React.useEffect(() => setMounted(true), []);

  if (!mounted) return <ThemeSwitcher.Skeleton />;

  const toggleTheme = () => {
    setTheme(resolvedTheme === 'light' ? 'dark' : 'light');
  };

  const themeClassName = `theme-switcher ${mounted ? resolvedTheme : ''} ${className || ''}`;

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

const Skeleton: React.FunctionComponent = () => {
  return (
    <div className="theme-switcher">
      <div className="pill skeleton" />
    </div>
  );
};

Skeleton.displayName = 'ThemeSwitcher.Skeleton';
ThemeSwitcher.Skeleton = Skeleton;

export default ThemeSwitcher;
