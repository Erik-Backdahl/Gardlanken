import styled from "styled-components";
import { NavLink } from "react-router-dom";
import Button from "@/common/components/Button/Button";

const ButtonSet = styled.div`
  display: flex;
  flex-flow: column nowrap;
  justify-content: space-between;
  align-items: center;
  gap: 8px;
`;

export default function ButtonSetAuth() {
  return (
    <ButtonSet>
      <Button>
        <NavLink to={"logga-in"}>Logga in</NavLink>
      </Button>
      <Button>
        <NavLink to={"redirect"}>Logga in med Google</NavLink>
      </Button>
      <Button>
        <NavLink to={"registrera"}>Registrera användare</NavLink>
      </Button>
    </ButtonSet>
  );
}
