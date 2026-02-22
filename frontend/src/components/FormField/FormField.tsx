'use client';

import * as React from 'react';
import './styles.css';
import clsx from 'clsx';

const FormField: React.FunctionComponent<
  React.HTMLAttributes<HTMLDivElement>
> = (props) => {
  return (
    <div className={clsx('form-field__component', props.className)} {...props}>
      {props.children}
    </div>
  );
};

export default FormField;
