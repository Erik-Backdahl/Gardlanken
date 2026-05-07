import { createContext, useContext, useState, useRef, useEffect } from "react";
import { useNavigate } from "react-router-dom";
import styled from "styled-components";
import { Menu, X } from "lucide-react";
import Button from "../Button/Button";
import HeaderButton from "../Button/HeaderButton";

const NavContainer = styled.div`
  position: relative;
`;

const NavMenu = styled.nav`
  position: absolute;
  float: right;
  overflow-x: hidden;
  overflow-y: auto;
  background: var(--color-tertiary);
  border-radius: 0;
  width: 100vw;
  max-width: 100vw;
  max-height: calc(100vh - var(--header-height));

  ${(props) => (props.$open ? "visibility: visible;" : "visibility: collapse;")}
`;
const NavList = styled.ul`
  display: flex;
  flex-direction: column;
  justify-content: flex-end;
  align-items: center;
  list-style: none;
  width: 100%;

  &:not(:first-of-type) {
    background: #aa2222;
    border-top: 1px solid #000000;
  }
`;
const NavItem = styled.li`
  width: 100%;
`;

const NavBtn = styled.button`
  background: none;
  border: none;
  width: 100%;
  height: 100%;
  min-width: max-content;
  min-height: min-content;
  padding: var(--space-md);

  color: var(--space-text-alt);
  font-size: var(--font-size-m);

  &:hover {
    background-color: var(--color-hover-alt);
  }
`;

const NavContext = createContext({
  open: false,
  setOpen: () => {},
});

export default function NavigationMenu() {
  const [open, setOpen] = useState(false);
  const navMenuRef = useRef(null);

  useEffect(() => {
    // Closes navigation menu if clicked outside it
    function closeNavMenu(e) {
      if (!navMenuRef.current.contains(e.target)) {
        setOpen(false);
      }
    }
    // If dropdown is open, activates closeNavMenu.
    if (open) {
      window.addEventListener("click", closeNavMenu);
    }
    // Removes event listener
    return function removeListener() {
      window.removeEventListener("click", closeNavMenu);
    };
  }, [open]); // useEffect will only run when 'open' state changes.

  function toggleOpen() {
    setOpen(!open);
  }

  const navigate = useNavigate();

  return (
    <NavContext.Provider value={{ open, setOpen }}>
      <NavContainer>
        <HeaderButton onClick={toggleOpen}>
          {!open && <Menu />}
          {open && <X />}
          sss
        </HeaderButton>
        <NavMenu $open={open}>
          <NavList>
            <NavItem>
              <NavBtn onClick={() => navigate("/")}>Hem</NavBtn>
            </NavItem>
            <NavItem>
              <NavBtn onClick={() => navigate("/auth")}>Logga in</NavBtn>
            </NavItem>
          </NavList>
          <NavList>
            <NavItem>
              <NavBtn>Home</NavBtn>
            </NavItem>
          </NavList>
          <NavList>
            <NavItem>
              <NavBtn>ERT</NavBtn>
            </NavItem>
          </NavList>
          <Button onClick={toggleOpen}>Stäng</Button>
        </NavMenu>
      </NavContainer>
    </NavContext.Provider>
  );
}
