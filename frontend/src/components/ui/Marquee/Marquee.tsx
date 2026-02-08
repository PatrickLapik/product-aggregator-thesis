'use client';

import * as React from 'react';
import './styles.css';
import clsx from 'clsx';

interface MarqueeProps extends React.PropsWithChildren {
  className?: string;
}

const Marquee: React.FunctionComponent<MarqueeProps> = ({
  className,
  children,
}) => {
  const items = React.Children.toArray(children);
  const repeatCount = Math.max(2, items.length + 1);

  return (
    <div
      className={clsx('marquee', 'scrolling', className)}
    >
      <div
        className="marquee-track"
        style={{ '--item-count': items.length * repeatCount } as React.CSSProperties}
      >
        {Array.from({ length: repeatCount }, (_, setIndex) =>
          items.map((item, i) => (
            <div
              className="marquee-item"
              key={`${setIndex}-${i}`}
              aria-hidden={setIndex > 0}
            >
              {item}
            </div>
          ))
        )}
      </div>
    </div>
  );
};

export default Marquee;
