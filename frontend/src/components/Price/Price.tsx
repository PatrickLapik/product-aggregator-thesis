import * as React from 'react';
import clsx from 'clsx';
import './styles.css';

interface PriceProps extends React.HTMLAttributes<HTMLDivElement> {
  baseAmount: number;
  finalAmount: number;
  direction?: 'row' | 'column';
  className?: string;
}

const formatTotalCost = (amount: number) => {
  return new Intl.NumberFormat('et-EE', {
    style: 'currency',
    currency: 'EUR',
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
  }).format(amount);
};

const Price: React.FunctionComponent<PriceProps> & {
  Unit: React.FunctionComponent<UnitPriceProps>;
} = ({ baseAmount, finalAmount, direction = 'row', className, ...rest }) => {
  const hasDiscount = baseAmount > finalAmount;
  return (
    <div className={clsx('price', `price__${direction}`, className)} {...rest}>
      <span className="price__final">{formatTotalCost(finalAmount)}</span>
      {hasDiscount && (
        <span className="price__base">{formatTotalCost(baseAmount)}</span>
      )}
    </div>
  );
};

interface UnitPriceProps {
  amount: number;
  unit: string;
  className?: string;
}

const Unit: React.FunctionComponent<UnitPriceProps> = ({
  amount,
  unit,
  className,
}) => (
  <span className={clsx('price__unit', className)}>
    {formatTotalCost(amount)}/{unit}
  </span>
);

Price.Unit = Unit;

export default Price;
