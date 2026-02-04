import * as React from "react";
import Block from "../ui/Block/Block";
import Input from "../ui/Input/Input";
import Well from "../ui/Well/Well";

const Landing: React.FunctionComponent = () => {
  return (
    <Block style={{ textAlign: "center" }}>
      <Well>
        <h1>Odavamalt</h1>
        <h3>Leia parim hind toidukaupadele</h3>
        <Input placeholder="Otsi mingit ägedat toodet" />
      </Well>
    </Block>
  );
};

export default Landing;
