'use client';

import * as React from 'react';
import { Select } from 'radix-ui';
import './styles.css';
import clsx from 'clsx';
import { ChevronDownIcon, ChevronUpIcon, CheckIcon } from 'lucide-react';

export interface SelectOption {
  label: string;
  value: number | string;
}

interface SelectDropdownProps {
  options: SelectOption[];
  placeholder?: string;
  value?: string | number;
  onValueChange?: (value: string) => void;
  name?: string;
  id?: string;
  disabled?: boolean;
  className?: string;
}

const SelectDropdown: React.FunctionComponent<SelectDropdownProps> = ({
  options,
  placeholder,
  value,
  onValueChange,
  name,
  disabled,
  className,
}) => {
  return (
    <Select.Root
      value={value != null ? String(value) : undefined}
      onValueChange={onValueChange}
      name={name}
      disabled={disabled}
    >
      <Select.Trigger className={clsx('select', className)}>
        <Select.Value placeholder={placeholder} />
        <Select.Icon className="select__icon">
          <ChevronDownIcon size={16} />
        </Select.Icon>
      </Select.Trigger>

      <Select.Portal>
        <Select.Content className="select__content" position="popper" sideOffset={4}>
          <Select.ScrollUpButton className="select__scroll-button">
            <ChevronUpIcon size={16} />
          </Select.ScrollUpButton>

          <Select.Viewport className="select__viewport">
            {options.map((option) => (
              <Select.Item
                key={option.value}
                value={String(option.value)}
                className="select__item"
              >
                <Select.ItemText>{option.label}</Select.ItemText>
                <Select.ItemIndicator className="select__item-indicator">
                  <CheckIcon size={14} />
                </Select.ItemIndicator>
              </Select.Item>
            ))}
          </Select.Viewport>

          <Select.ScrollDownButton className="select__scroll-button">
            <ChevronDownIcon size={16} />
          </Select.ScrollDownButton>
        </Select.Content>
      </Select.Portal>
    </Select.Root>
  );
};

export default SelectDropdown;
