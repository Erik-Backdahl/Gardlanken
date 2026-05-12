import styled from "styled-components";
import { useNavigate } from "react-router-dom";
import Button from "@/common/components/Button/Button";

const ButtonSet = styled.div`
  display: flex;
  flex-flow: column nowrap;
  align-items: stretch;
  gap: var(--gap-m);
`;

const Divider = styled.p`
  text-align: center;
  color: var(--color-text-alt);
  font-size: var(--font-size-m);
  margin: 0;
`;

const RegisterButton = styled(Button)`
  background: #f2c4a0;
  color: var(--color-secondary);
  box-shadow: none;
  &:not(:disabled):hover {
    background: #e8b088;
    color: var(--color-secondary);
  }
`;

const FieldGroup = styled.div`
  display: flex;
  flex-direction: column;
  gap: var(--gap-s);
`;

const Label = styled.label`
  color: var(--color-text-alt);
  font-size: var(--font-size-s);
`;

const InputRow = styled.div`
  display: flex;
  flex-direction: row;
  align-items: center;
  gap: var(--space-sm);
  background-color: #f5f0e8;
  border-radius: var(--border-radius-button);
  padding: var(--space-sm) var(--space-md);
`;

const StyledInput = styled.input`
  border: none;
  background: transparent;
  outline: none;
  flex: 1;
  font-size: var(--font-size-m);
  color: var(--color-text);
  font-family: var(--font-text);
`;

export default function ButtonSetAuth() {
  const navigate = useNavigate();
  return (
    <ButtonSet>

      <FieldGroup>
        <Label htmlFor="email">E-postadress</Label>
        <InputRow>
          <StyledInput id="email" type="email" />
        </InputRow>
      </FieldGroup>

      <FieldGroup>
        <Label htmlFor="password">Lösenord</Label>
        <InputRow>
          <StyledInput id="password" type="password" />
        </InputRow>
      </FieldGroup>

      <Button $variant="primary" $stretch onClick={() => navigate("/auth/logga-in")}>
        Logga in
      </Button>

      <Divider>Eller</Divider>

      <Button $variant="primary" $stretch onClick={() => navigate("/auth/redirect")}>
        Logga in med Google
      </Button>

      <RegisterButton $stretch onClick={() => navigate("/auth/registrera")}>
        Skapa konto
      </RegisterButton>

    </ButtonSet>
  );
}