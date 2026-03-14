'use client';

import * as React from 'react';
import './styles.css';
import clsx from 'clsx';
import { Loader2Icon } from 'lucide-react';

type ThemeType = 'primary' | 'secondary' | 'ghost' | 'icon';
type SizeType = 'sm' | 'md' | 'lg';

interface ButtonProps extends React.ButtonHTMLAttributes<HTMLButtonElement> {
  theme?: ThemeType;
  size?: SizeType;
  fullWidth?: boolean;
  fullHeight?: boolean;
  leftIcon?: React.ElementType;
  notificationCount?: number;
  isLoading?: boolean;
}

const Button: React.FunctionComponent<ButtonProps> = ({
  children,
  className,
  theme: theme = 'primary',
  size = 'md',
  fullWidth = false,
  fullHeight = false,
  leftIcon: Icon,
  notificationCount = 0,
  isLoading = false,
  disabled,
  ...props
}) => {
  const buttonClass = clsx(
    'button',
    theme,
    size,
    fullWidth && 'full-width',
    fullHeight && 'full-height',
    className,
  );

  return (
    <button className={buttonClass} disabled={isLoading || disabled} {...props}>
      {isLoading ? (
        <Loader2Icon className="button-icon animate-spin" />
      ) : (
        Icon && <Icon className="button-icon" />
      )}
      {children}
      {notificationCount > 0 && (
        <span className="button-notification">
          {notificationCount > 99 ? '99+' : notificationCount}
        </span>
      )}
    </button>
  );
};

export default Button;
