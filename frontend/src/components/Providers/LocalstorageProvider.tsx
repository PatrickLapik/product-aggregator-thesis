'use client';
import * as React from 'react';

export const LocalstorageProvider: React.FunctionComponent<React.PropsWithChildren> = (
  props
) => {
  return <React.Fragment>{props.children}</React.Fragment>;
};
