'use client';

import * as React from 'react';
import './styles.css';
import clsx from 'clsx';

type ThemeType = 'primary' | 'secondary' | 'ghost' | 'icon';
type SizeType = 'sm' | 'md' | 'lg';

interface ButtonProps extends React.ButtonHTMLAttributes<HTMLButtonElement> {
  theme?: ThemeType;
  size?: SizeType;
  fullWidth?: boolean;
  fullHeight?: boolean;
  leftIcon?: React.ElementType;
}

const Button: React.FunctionComponent<ButtonProps> = ({
  children,
  className,
  theme: theme = 'primary',
  size = 'md',
  fullWidth = false,
  fullHeight = false,
  leftIcon: Icon,
  ...props
}) => {
  const buttonClass = clsx(
    'button',
    theme,
    size,
    { 'full-width': fullWidth },
    { 'full-height': fullHeight },
    className,
  );

  return (
    <button className={buttonClass} {...props}>
      {Icon && <Icon className="button-icon" />}
      {children}
    </button>
  );
};

export default Button;
