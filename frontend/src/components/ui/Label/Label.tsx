'use client';

import * as React from 'react';
import './styles.css';
import clsx from 'clsx';

interface LabelProps extends React.LabelHTMLAttributes<HTMLLabelElement> {
  text: string;
}

const Label: React.FunctionComponent<LabelProps> = ({ text, className, ...props }) => {
  return <label className={clsx(className, 'label__component')} {...props}>{text}</label>;
};

export default Label;
