import { NavLink } from "react-router-dom";
import Button from "../Button/ButtonEmpty";
import styled from "styled-components";

const NavMenu = styled.nav``;
const NavList = styled.ul`
  display: flex;
  flex-direction: row;
  justify-content: flex-end;
  align-items: center;
  list-style: none;
`;

export default function Navigation() {
  return (
    <NavMenu>
      <NavList>
        <li>
          <NavLink to="/">
            <Button>Hem</Button>
          </NavLink>
        </li>
        <li>
          <NavLink to="auth/logga-in">
            <Button>Logga in</Button>
          </NavLink>
        </li>
        <li>
          <NavLink to="om-oss">
            <Button>Om oss</Button>
          </NavLink>
        </li>
      </NavList>
    </NavMenu>
  );
}
