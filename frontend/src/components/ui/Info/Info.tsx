'use client';

import * as React from 'react';
import './styles.css';
import clsx from 'clsx';
import { InfoIcon } from 'lucide-react';

interface InfoProps {
  message: string;
  intent?: 'info' | 'warning' | 'error';
  className?: string;
}

const Info: React.FunctionComponent<InfoProps> = ({
  message,
  intent = 'info',
  className,
}) => {
  return (
    <section className={clsx('info__component', `info__intent__${intent}`, className)}>
      <InfoIcon className="info__icon" />
      {message}
    </section>
  );
};

export default Info;
