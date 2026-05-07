import styled from "styled-components";
import { useState } from "react";
import { useNavigate } from "react-router";

import Navigation from "@/common/components/Navigation/Navigation";
import NavigationMenu from "@/common/components/Navigation/NavigationMenu";
import Button from "@/common/components/Button/HeaderButton";
import { X, Menu, Search } from "lucide-react";
// import useWindowSize from "@/common/hooks/useWindowSize";
// import { breakpointWidth } from "@/common/types/breakpoints";

import { LayoutWrapper } from "@/common/components/Wrapper";
import Flexbox from "@/common/components/Flexbox/Flexbox";
import Logo from "@/common/components/Logo/Logo";

const SearchBar = styled.div`
  display: flex;
  align-items: center;
  background: white;
  padding: 4px 8px;
  border-radius: 6px;
`;

const HeaderBar = styled.header`
  z-index: 100;
  position: fixed;
  top: 0;

  background: var(--color-primary);
  height: var(--header-height);
  width: 100%;
`;

const Left = styled.div`
  display: flex;
  align-items: center;
  gap: 16px;
  height: 100%;
`;

const Right = styled.div`
  display: flex;
  align-items: center;
  height: 100%;
`;

export default function Header() {
  const [isShown, setIsShown] = useState(false);
  const toggleMobileMenu = () => {
    setIsShown(!isShown);
  };
  // const size = useWindowSize();
  const [showSearch, setShowSearch] = useState(false);
  const navigate = useNavigate();

  return (
    <>
      <HeaderBar>
        <LayoutWrapper as={"nav"}>
          <Flexbox $justify="space-between" $align="center">
            <Left>
              <Logo />
            </Left>
            <Right>
              <Navigation onSearchClick={() => setShowSearch(!showSearch)} />
              <NavigationMenu />
            </Right>
          </Flexbox>
        </LayoutWrapper>
      </HeaderBar>
      {showSearch && (
        <div style={{ padding: "12px 16px", background: "var(--color-secondary)" }}>
          <SearchBar>
            <Search size={18} />
            <input placeholder="Sök..." />
          </SearchBar>
        </div>
      )}
    </>
  );
}
