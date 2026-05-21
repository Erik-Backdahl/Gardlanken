import styled from "styled-components";
import { NavLink } from "react-router-dom";
import Button from "@/common/components/Button/Button";
import GoogleLogo from "../../../assets/svg/Google__G__logo.svg.png"; // adjust path as needed

const GoogleIcon = styled.img`
  width: 20px;
  height: 20px;
  background-color: white;
  border-radius: 50%;
`;

const ButtonSet = styled.div`
  display: flex;
  flex-flow: column nowrap;
  align-items: stretch;

  gap: 12px;
  width: 65%;
  margin-top: 16px;
`;

const Divider = styled.p`
  text-align: center;
  margin: 4px 0;

  color: var(--color-text-light, #eee);
`;
const StyledNavLink = styled(NavLink)`
   color: inherit;
  text-decoration: none;
`;
export default function ButtonSetAuth() {
  return (
    <ButtonSet>
      <Divider>Eller</Divider>
      <Button $variant="primary">
          <GoogleIcon src={GoogleLogo} alt="Google" />
        <StyledNavLink to="redirect">Logga in med Google</StyledNavLink>
      </Button>
      <Button>
        <StyledNavLink to="registrera">Skapa konto</StyledNavLink>
      </Button>
    </ButtonSet>
  );
}