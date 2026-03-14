'use client';

import * as React from 'react';
import { TriangleAlert } from 'lucide-react';
import Link from 'next/link';
import Button from '../ui/Button/Button';
import './styles.css';

const NotFound: React.FunctionComponent = () => {
  return (
    <div className="not-found-container">
      <TriangleAlert size={64} className="not-found-icon" />
      <h1 className="not-found-title">Lehekülge ei leitud</h1>
      <p className="not-found-description">
        Otsitud lehte ei eksisteeri.
      </p>
      <Link href="/" className="not-found-link">
        <Button>Tagasi avalehele</Button>
      </Link>
    </div>
  );
};

export default NotFound;