'use client';

import * as React from 'react';
import './styles.css';
import clsx from 'clsx';

const Block: React.FunctionComponent<React.HTMLAttributes<HTMLElement>> = ({ className, children, ...props }) => {
   return (
    <section className={clsx('block', className)} {...props}>
        {children}
    </section>
   ); 
}

export default Block;