'use client';

import * as React from 'react';
import './styles.css';
import clsx from 'clsx';

export interface SelectOption {
  label: string;
  value: number | string;
}

interface SelectDropdownProps
  extends Omit<React.SelectHTMLAttributes<HTMLSelectElement>, 'children'> {
  options: SelectOption[];
  placeholder?: string;
}

const SelectDropdown: React.FunctionComponent<SelectDropdownProps> = ({
  options,
  placeholder,
  className,
  ...props
}) => {
  return (
    <select className={clsx('select', className)} {...props}>
      {placeholder && (
        <option value="" disabled>
          {placeholder}
        </option>
      )}
      {options.map((option) => (
        <option key={option.value} value={option.value}>
          {option.label}
        </option>
      ))}
    </select>
  );
};

export default SelectDropdown;
