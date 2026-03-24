'use client';

import * as React from 'react';
import clsx from 'clsx';
import './styles.css';

type TableProps = React.TableHTMLAttributes<HTMLTableElement>;

type TableAlign = 'left' | 'center' | 'right';

type TableContentAlign = 'start' | 'center' | 'end';

const toContentAlign = (align: TableAlign): TableContentAlign => {
  if (align === 'right') return 'end';
  if (align === 'center') return 'center';

  return 'start';
};

type TableHeaderProps = Omit<
  React.ThHTMLAttributes<HTMLTableCellElement>,
  'align'
> & {
  align?: TableAlign;
  contentAlign?: TableContentAlign;
};

type TableRowProps = React.HTMLAttributes<HTMLTableRowElement>;

type TableCellProps = Omit<
  React.TdHTMLAttributes<HTMLTableCellElement>,
  'align'
> & {
  align?: TableAlign;
  contentAlign?: TableContentAlign;
};

type TableComponent = React.FunctionComponent<TableProps> & {
  Header: React.FunctionComponent<TableHeaderProps>;
  Row: React.FunctionComponent<TableRowProps>;
  Cell: React.FunctionComponent<TableCellProps>;
};

const Table: TableComponent = ({ className, children, ...props }) => {
  return (
    <div className="table__wrapper">
      <table className={clsx('table__component', className)} {...props}>
        {children}
      </table>
    </div>
  );
};

const Header: React.FunctionComponent<TableHeaderProps> = ({
  align = 'left',
  contentAlign = toContentAlign(align),
  className,
  children,
  ...props
}) => {
  return (
    <th
      className={clsx('table__header', `table__align-${align}`, className)}
      scope="col"
      {...props}
    >
      <div className={clsx('table__content', `table__content-align-${contentAlign}`)}>
        {children}
      </div>
    </th>
  );
};

const Row: React.FunctionComponent<TableRowProps> = ({
  className,
  children,
  ...props
}) => {
  return (
    <tr className={clsx('table__row', className)} {...props}>
      {children}
    </tr>
  );
};

const Cell: React.FunctionComponent<TableCellProps> = ({
  align = 'left',
  contentAlign = toContentAlign(align),
  className,
  children,
  ...props
}) => {
  return (
    <td className={clsx('table__cell', `table__align-${align}`, className)} {...props}>
      <div className={clsx('table__content', `table__content-align-${contentAlign}`)}>
        {children}
      </div>
    </td>
  );
};

Table.Header = Header;
Table.Row = Row;
Table.Cell = Cell;

export default Table;
