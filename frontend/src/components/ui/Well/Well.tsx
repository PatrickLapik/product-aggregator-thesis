'use client';

import * as React from 'react';
import './styles.css';

const Well: React.FunctionComponent<React.PropsWithChildren> = (props) => {
   return (
    <div className="well" {...props}>
        {props.children}
    </div>
   ); 
} 

export default Well;