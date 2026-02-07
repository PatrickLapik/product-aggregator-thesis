'use client';

import * as React from 'react';
import './styles.css';
import clsx from 'clsx';

const Block: React.FunctionComponent<React.HTMLAttributes<HTMLDivElement>> = ({ className, children, ...props }) => {
   return (
    <div className={clsx('block', className)} {...props}>
        {children}
    </div>
   ); 
}

export default Block;