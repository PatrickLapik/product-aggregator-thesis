import * as React from 'react';
import './styles.css';
import clsx from 'clsx';

const Input: React.FunctionComponent<React.InputHTMLAttributes<HTMLInputElement>> = ({ className, ...props }) => {
   return (
    <input className={clsx('input', className)} {...props} />
   ); 
}

export default Input;