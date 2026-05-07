import { useNavigate } from "react-router-dom";
import Button from "../Button/HeaderButton";
import styled from "styled-components";
import { CircleUserRound, ShoppingBasket, Moon, Menu } from "lucide-react";
import { useTheme } from "@/styles/theme/ThemeContext";
import Dropdown from "../Dropdown/Dropdown";
import { checkLoginToken } from "@/common/services/localStorage";

const NavList = styled.ul`
  display: flex;
  flex-direction: row;
  justify-content: flex-end;
  align-items: center;
  gap: 0px;
  list-style: none;
  height: 100%;
`;
const NavItem = styled.li`
  color: var(--color-text);
`;

export default function Navigation() {
  const { dark, setDark } = useTheme();
  const navigate = useNavigate();

  return (
    <>
      <NavList>
        {!checkLoginToken() && (
          <>
            <NavItem>
              <Dropdown>
                <Dropdown.Toggle $inHeader>
                  <CircleUserRound size={24} /> Logga in
                </Dropdown.Toggle>
                <Dropdown.Content>
                  <Dropdown.List>
                    <Dropdown.Item $isButton onClick={() => navigate("/reko")}>
                      REKO-ringar
                    </Dropdown.Item>
                    <Dropdown.Item $isButton onClick={() => navigate("/produkt")}>
                      Produkter
                    </Dropdown.Item>
                    <Dropdown.Item $isButton onClick={() => navigate("/producent")}>
                      Producenter
                    </Dropdown.Item>
                    <Dropdown.Item $isButton onClick={() => navigate("/om-oss")}>
                      Om oss
                    </Dropdown.Item>
                  </Dropdown.List>
                </Dropdown.Content>
              </Dropdown>
            </NavItem>

            <NavItem>
              <Button onClick={() => navigate()}>
                <ShoppingBasket size={24} /> Checkout
              </Button>
            </NavItem>
          </>
        )}
        <NavItem>
          <Button onClick={() => setDark(!dark)}>
            <Moon size={24} />
          </Button>
        </NavItem>
      </NavList>
    </>
  );
}
