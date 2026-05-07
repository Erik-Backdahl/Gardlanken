import { useNavigate } from "react-router-dom";
import Button from "../Button/HeaderButton";
import styled from "styled-components";
import { CircleUserRound, ShoppingBasket, Search, LogOut, Bell, Toolbox } from "lucide-react";
import Dropdown from "../Dropdown/Dropdown";
import { checkLoginToken } from "@/common/services/localStorage";

const NavList = styled.ul`
  display: flex;
  flex-direction: row;
  justify-content: flex-end;
  align-items: center;
  list-style: none;
  height: 100%;
`;
const NavItem = styled.li`
  color: var(--color-text);
`;

export default function Navigation() {
  const navigate = useNavigate();

  return (
    <>
      <NavList>
            <NavItem>
              <Button>
                <Search size={24} /> Sök
              </Button>
            </NavItem>
            <NavItem>
              {checkLoginToken() && (
                <Button>
                  Logga in
                </Button>
              )}
              {!checkLoginToken() && (
                <Dropdown>
                  <Dropdown.Toggle $inHeader>
                    <CircleUserRound size={24} /> Profil
                  </Dropdown.Toggle>
                  <Dropdown.Content $center>
                    <Dropdown.List>
                      <Dropdown.Item $isButton>
                        <Bell size={20} />
                        Notiser
                      </Dropdown.Item>
                      <Dropdown.Item $isButton>
                        <Toolbox size={20} />
                        Inställningar
                      </Dropdown.Item>
                      <Dropdown.Item $isButton>
                        <LogOut size={20} />
                        Logga ut
                      </Dropdown.Item>
                    </Dropdown.List>
                  </Dropdown.Content>
                </Dropdown>
              )}
            </NavItem>

            <NavItem>
              <Button onClick={() => navigate("/")}>
                <ShoppingBasket size={24} /> Checkout
              </Button>
            </NavItem>
      </NavList>
    </>
  );
}
