import { NavLink } from "react-router-dom";
import Button from "../Button/ButtonEmpty";
import styled from "styled-components";
import { House, Search, CircleUserRound, ShoppingBasket, Moon } from "lucide-react";
import { useTheme } from "@/styles/theme/ThemeContext";

const NavMenu = styled.nav``;
const NavList = styled.ul`
  display: flex;
  flex-direction: row;
  justify-content: flex-end;
  align-items: center;
  list-style: none;
  gap: 0px;
`;
const NavItem = styled.li``;

export default function Navigation({ onSearchClick }) {
  const { dark, setDark } = useTheme();

  return (
    <NavMenu>
      <NavList>
        <NavItem>
          <NavLink to="/">
            <Button>
              {" "}
              <House size={24} />{" "}
            </Button>
          </NavLink>
        </NavItem>

        <NavItem>
          <Button onClick={onSearchClick}>
            <Search size={24} />
          </Button>
        </NavItem>

        <NavItem>
          <NavLink to="auth/logga-in">
            <Button>
              {" "}
              <CircleUserRound size={24} />{" "}
            </Button>
          </NavLink>
        </NavItem>

        <NavItem>
          <NavLink to="/">
            <Button>
              {" "}
              <ShoppingBasket size={24} />
            </Button>
          </NavLink>
        </NavItem>
        <NavItem>
          <NavLink to="/">
            <Button onClick={() => setDark(!dark)}>
              <Moon size={24} />
            </Button>
          </NavLink>
        </NavItem>
      </NavList>
    </NavMenu>
  );
}
