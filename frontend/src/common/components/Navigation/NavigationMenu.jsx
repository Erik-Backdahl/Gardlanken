import { useState, useRef, useEffect } from "react";
import { useNavigate } from "react-router-dom";
import { useTheme } from "@/styles/theme/ThemeContext";

import styled from "styled-components";
import { Menu, X, Moon } from "lucide-react";
import Button from "../Button/Button";
import HeaderButton from "../Button/HeaderButton";
import { checkLoginToken } from "@/common/services/localStorage";

const NavContainer = styled.div`
  position: relative;
  width: var(--header-height);
  height: var(--header-height);
`;
const NavMenu = styled.nav`
  position: fixed;
  left: 0;
  overflow-x: hidden;
  overflow-y: auto;

  display: flex;
  flex-flow: column nowrap;
  gap: var(--gap-m);

  background: var(--color-tertiary);
  border-radius: 0;
  width: 100vw;
  max-width: 100vw;
  max-height: calc(100vh - var(--header-height));
  padding: var(--space-xs);

  ${(props) => (props.$open ? "visibility: visible;" : "visibility: collapse;")}
`;
const NavList = styled.ul`
  display: flex;
  flex-direction: column;
  justify-content: flex-end;
  align-items: center;
  list-style: none;
  width: 100%;

`;
const NavItem = styled.li`
  width: 100%;

  &:not(:first-of-type) {
    border-top: 1px solid rgba(0, 0, 0, 0.25);
  }
`;
const NavBtn = styled.button`
  background: none;
  border: none;
  width: 100%;
  height: 100%;
  padding: var(--space-md);

  color: var(--space-text-alt);
  font-size: var(--font-size-s);

  &:hover {
    background-color: var(--color-hover-alt);
  }
`;
const NavButtonGroup = styled.div`
  display: flex;
  flex-flow: ${(props) => (props.$col ? "column" : "row")} nowrap;
  gap: var(--gap-s);
  padding: var(--space-sm);
`;

export default function NavigationMenu() {
  const navigate = useNavigate();
  const { dark, setDark } = useTheme();
  const [open, setOpen] = useState(false);

  function toggleOpen() {
    setOpen(!open);
  }

  return (
    <NavContainer>
      <HeaderButton onClick={toggleOpen}>
        {!open && <Menu size={36} />}
        {open && <X size={36} />}
      </HeaderButton>
      <NavMenu $open={open}>
        <NavList>
          <NavItem>
            <NavBtn onClick={() => navigate("/reko/:rekoId")}>Hitta REKO-ringar</NavBtn>
          </NavItem>
          <NavItem>
            <NavBtn onClick={() => navigate("/producent/:producerId")}>Hitta producenter</NavBtn>
          </NavItem>
        </NavList>
        <NavList>
          <NavItem>
            <NavBtn onClick={() => navigate("/om-oss")}>Om oss</NavBtn>
          </NavItem>
          <NavItem>
            <NavBtn onClick={() => navigate("/om-oss")}>Vår vision</NavBtn>
          </NavItem>
          <NavItem>
            <NavBtn onClick={() => navigate("/om-oss")}>FAQ</NavBtn>
          </NavItem>
        </NavList>
        <NavButtonGroup $col>
          <Button $stretch onClick={() => setDark(!dark)}>
            <Moon />
            Dark mode
          </Button>
          <Button $stretch $variant={"primary"} onClick={toggleOpen}>
            Stäng
          </Button>
        </NavButtonGroup>
      </NavMenu>
    </NavContainer>
  );
}
