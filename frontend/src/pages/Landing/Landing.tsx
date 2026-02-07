import * as React from "react";
import Block from "../../components/ui/Block/Block";
import Input from "../../components/ui/Input/Input";
import Well from "../../components/ui/Well/Well";
import Button from "@/components/ui/Button/Button";
import { Search } from "lucide-react";
import Row from "@/components/ui/Row/Row";

const Landing: React.FunctionComponent = () => {
  return (
    <Block style={{ textAlign: "center" }}>
      <Well>
        <h1>Odavamalt</h1>
        <p>Leia parim hind toidukaupadele</p>
        <Row>
          <Input className="expand" placeholder="Otsi mingit ägedat toodet" />
          <Button icon={Search} size="md" className="expand-mobile">
            Otsi
          </Button>
        </Row>
      </Well>
    </Block>
  );
};

export default Landing;
