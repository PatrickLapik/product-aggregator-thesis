'use client';

import * as React from 'react';
import './styles.css';
import clsx from 'clsx';

import * as NextImage from 'next/image';
import { ImageOffIcon } from 'lucide-react';

const Image: React.FunctionComponent<NextImage.ImageProps> = (props) => {
  const { className, style, onLoad, onError, ...rest } = props;
  const [loaded, setLoaded] = React.useState(false);
  const [error, setError] = React.useState(false);

  return (
    <div className="image-wrapper">
      {!loaded && !error && (
        <div className="image-skeleton skeleton" />
      )}
      {error && (
        <div className="image-error">
          <ImageOffIcon className='image-notfound-icon' size={48} />
        </div>
      )}
      <NextImage.default
        {...rest}
        className={clsx(
          'image-content',
          loaded && !error && 'image-content--loaded',
          className
        )}
        style={style}
        onLoad={(e) => {
          setLoaded(true);
          onLoad?.(e);
        }}
        onError={(e) => {
          setLoaded(true);
          setError(true);
          onError?.(e);
        }}
      />
    </div>
  );
};

export default Image;
