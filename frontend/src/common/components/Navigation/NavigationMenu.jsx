import { NavLink } from "react-router-dom";
import Button from "../Button/ButtonEmpty";
import styled from "styled-components";

const NavMenu = styled.nav`
  background: var(--color-secondary);
  width: 100%;
`;
const NavList = styled.ul`
  display: flex;
  flex-direction: column;
  justify-content: flex-end;
  align-items: center;
  list-style: none;
  width: 100%;
`;

export default function NavigationMenu() {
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
          <NavLink to="/">
            <Button>Handla</Button>
          </NavLink>
        </li>
        <li>
          <NavLink to="/">
            <Button>Produkter</Button>
          </NavLink>
        </li>
        <li>
          <NavLink to="/">
            <Button>Producenter</Button>
          </NavLink>
        </li>
        <li>
          <NavLink to="/">
            <Button>REKO-ringar</Button>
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
