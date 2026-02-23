'use client';

import * as React from 'react';
import './styles.css';
import clsx from 'clsx';

interface CollapsibleProps extends React.DetailsHTMLAttributes<HTMLDetailsElement> {
  title: string;
  icon?: React.ElementType;
  children: React.ReactNode;
}

const Collapsible: React.FunctionComponent<CollapsibleProps> = ({
  icon: Icon,
  title,
  children,
  ...rest
}) => {
  return (
    <details
      className={clsx('collapsible__component', rest.className)}
      {...rest}
    >
      <summary className="collapsible__summary">
        {Icon && <Icon className="collapsible__icon" />}
        {title}
      </summary>
      <div className="collapsible__content">{children}</div>
    </details>
  );
};

export default Collapsible;
