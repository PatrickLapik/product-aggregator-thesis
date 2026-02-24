'use client';

import * as React from 'react';
import './styles.css';
import clsx from 'clsx';

export interface InputRef extends HTMLInputElement {
  clear: () => void;
}

const Input = React.forwardRef<
  InputRef,
  React.InputHTMLAttributes<HTMLInputElement>
>(({ className, ...props }, ref) => {
  const innerRef = React.useRef<HTMLInputElement>(null);

  React.useImperativeHandle(ref, () => {
    const inputElement = innerRef.current!;

    return Object.assign(inputElement, {
      clear: () => innerRef.current && (innerRef.current.value = ''),
    });
  });

  const handleKeyDown = (e: KeyboardEvent) => {
    if (e.key === 'Escape') {
      e.preventDefault();
      innerRef.current?.blur();
    }
  };

  React.useEffect(() => {
    window.addEventListener('keydown', handleKeyDown);

    return () => {
      window.removeEventListener('keydown', handleKeyDown);
    };
  });

  return (
    <input ref={innerRef} className={clsx('input', className)} {...props} />
  );
});

Input.displayName = 'Input';

export default Input;
