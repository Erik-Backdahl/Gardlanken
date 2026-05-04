import Navigation from "@/common/components/Navigation/Navigation";
import NavigationMenu from "@/common/components/Navigation/NavigationMenu";
import Button from "@/common/components/Button/Button.jsx";
import Icon from "@/common/components/Icon/Icon.jsx";
import { X, Menu, Search } from "lucide-react";
import { useState } from "react";
import styled from "styled-components";
// import useWindowSize from "@/common/hooks/useWindowSize";
// import { breakpointWidth } from "@/common/types/breakpoints";

// Placehold path. Update when we get the actual logo.
import pathToLogo from "../../../assets/images/hero.png";

const SearchBar = styled.div`
  display: flex;
  align-items: center;
  background: white;
  padding: 4px 8px;
  border-radius: 6px;
`;

const HeaderBar = styled.header`
  height: 56px;
  background: var(--color-primary);
  display: flex;
  align-items: center;
  justify-content: space-between;
`;

const Left = styled.div`
  display: flex;
  align-items: center;
  gap: 16px;
`;

const Right = styled.div`
  display: flex;
  align-items: center;
  gap: 12px;
`;

export default function Header() {
  const [isShown, setIsShown] = useState(false);
  const toggleMobileMenu = () => {
    setIsShown(!isShown);
  };
  // const size = useWindowSize();
  const [showSearch, setShowSearch] = useState(false);

  return (
    <>
      <HeaderBar>
        <Left>
          <Icon src={pathToLogo} alt="Logo" />
        </Left>
        <Right>
          <Navigation onSearchClick={() => setShowSearch(!showSearch)} />{" "}
          <div>
            <Button onClick={toggleMobileMenu}>
              {isShown && <X size={24} />}
              {!isShown && <Menu size={24} />}
            </Button>
          </div>
        </Right>
      </HeaderBar>
      {showSearch && (
        <div style={{ padding: "12px 16px", background: "var(--color-secondary)" }}>
          <SearchBar>
            <Search size={18} />
            <input placeholder="Sök..." />
          </SearchBar>
        </div>
      )}
      {isShown && <NavigationMenu />}
    </>
  );
}
