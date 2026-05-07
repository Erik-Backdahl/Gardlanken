import styled from "styled-components";
import { NavLink } from "react-router-dom";

const Anchor = styled(NavLink)`
  margin: 0;
  padding: 0;
  box-sizing: border-box;
  height: var(--header-height);
  width: 56px;

  &:hover {
    background-color: var(--color-hover);
  }
`;

const Img = styled.img`
  margin: auto;
  width: 100%;
  height: 100%;
`;

export default function Logo() {
  return (
    <Anchor to={"/"} title="Hem" reloadDocument>
      <Img alt="Logotyp" src="src/assets/svg/vite.svg" />
    </Anchor>
  );
}
