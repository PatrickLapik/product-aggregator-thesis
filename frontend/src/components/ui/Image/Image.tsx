'use client';

import * as React from 'react';

import * as NextImage from 'next/image';

const Image: React.FunctionComponent<NextImage.ImageProps> = (props) => {
  const [loaded, setLoaded] = React.useState(false);

  return (
    <div style={{ position: 'relative', width: '100%', height: '100%' }}>
      {!loaded && (
        <div
          className="skeleton"
          style={{
            position: 'absolute',
            inset: 0,
            width: '100%',
            height: '100%',
            zIndex: 1,
          }}
        />
      )}
      <NextImage.default
        {...props}
        onLoadingComplete={() => setLoaded(true)}
        onError={() => setLoaded(true)}
        style={{
          ...props.style,
          opacity: loaded ? 1 : 0,
          transition: 'opacity 0.2s',
        }}
      />
    </div>
  );
};

export default Image;
