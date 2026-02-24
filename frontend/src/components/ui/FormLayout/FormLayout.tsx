'use client';

import * as React from 'react';
import './styles.css';

interface FormLayoutProps {
  children: React.ReactNode;
}

const FormLayout: React.FunctionComponent<FormLayoutProps> = ({ children }) => {
  return <div className="form-layout">{children}</div>;
};

export default FormLayout;
