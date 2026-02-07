'use client';

import * as React from 'react';
import './styles.css';

interface SeparatorProps {
  text?: string;
}

const Separator: React.FunctionComponent<SeparatorProps> = (props) => {
  return (
    <React.Fragment>
      <div className="separator">
        <hr />
        {props.text && (
          <React.Fragment>
            <span className="separator-text">{props.text}</span>
            <hr />
          </React.Fragment>
        )}
      </div>
    </React.Fragment>
  );
};

export default Separator;
