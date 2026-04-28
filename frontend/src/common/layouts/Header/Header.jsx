import Navigation from "@/common/components/Navigation/Navigation";
import NavigationMenu from "@/common/components/Navigation/NavigationMenu";
import Button from "@/common/components/Button/Button.jsx";
import Icon from "@/common/components/Icon/Icon.jsx";
import {X,Menu, Search} from "lucide-react";
import { useState } from "react";
import styled from "styled-components";
import useWindowSize from "@/common/hooks/useWindowSize";
import { breakpointWidth } from "@/common/types/breakpoints";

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

export default function Header() {
  const [isShown, setIsShown] = useState(false);
  const toggleMobileMenu = () => { setIsShown(!isShown);
  };
  const size = useWindowSize();

  return (
    <>
      <HeaderBar>
        <Icon scr={pathToLogo} alt="Logo" />
        {size.width > breakpointWidth.tablet &&
          <SearchBar>
            <Search size={18} />
            <input placeholder="Sök..." />
          </SearchBar>
        }
        {size.width > breakpointWidth.tablet && <Navigation /> }
        <div>
          {size.width <= breakpointWidth.tablet && (
            <Button>
              <Search size={24} />
            </Button>
          )}
          {size.width <= breakpointWidth.tablet && (
          <Button onClick={toggleMobileMenu}>
            {isShown && (
              <X size= {24} />
            )}
            {!isShown && (
              <Menu size= {24} />
            )}
          </Button>
          )}
        </div>
      </HeaderBar>
      {isShown && <NavigationMenu />}
    </>
  )
}
