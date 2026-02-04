import * as React from "react";
import "./styles.css";

interface LayoutMainProps extends React.PropsWithChildren {
  footerSlot: React.ReactNode;
  navBarSlot: React.ReactNode;
}

const LayoutMain: React.FunctionComponent<LayoutMainProps> = (props) => {
  return (
    <html lang="en">
      <body className="light">
        <div id="page">
          <nav>{props.navBarSlot}</nav>
          <main>{props.children}</main>
          <footer>{props.footerSlot}</footer>
        </div>
      </body>
    </html>
  );
};

export default LayoutMain;
