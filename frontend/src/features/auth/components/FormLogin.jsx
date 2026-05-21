  import styled from "styled-components";
  import { useEffect, useState } from "react";
  import { useNavigate } from "react-router-dom";
  import { loginUser } from "../services/authService";
  import { useAuth } from "../hooks/useAuth";
  import { Mail, KeyRound } from "lucide-react";
  import Button from "@/common/components/Button/Button";
import InputField from "@/common/components/Input/Input";

  const Section = styled.section`
    display: flex;
    flex-direction: column;
    gap: 6px;
    width: 100%;
  `;
  const LoginWrapper = styled.div`
    margin-top: 10px;
    width: 80%;
    align-self: center;
  `;

  const Label = styled.label`
    font-size: 0.9rem;
    color: var(--color-text-light, #fff);
    align-self: center;
  `;

  const InputWrapper = styled.div`
    display: flex;
    align-items: center;
    gap: 8px;
    background-color: var(--color-input-bg, #f5f0e8);
    border-radius: 10px;
    padding: 7px 16px;
    width: 65%;
    align-self: center;
    border: 1px solid var(--color-text-dark, #333);
    text-overflow: ellipsis;
  `;

  const StyledInput = styled.input`
    border: none;
    background: transparent;
    outline: none;
    flex: 1;
    font-size: 1rem;
    color: var(--color-text-dark, #333);
    font-size: 0.9rem;
  `;

  const IconWrapper = styled.span`
    display: flex;
    align-items: center;
    color: var(--color-text-muted, #888);
  `;

  const Form = styled.form`
    display: flex;
    flex-direction: column;
    gap: 16px;
    width: 100%;
  `;

  export default function FormLogin() {
    const { login } = useAuth();
    const navigate = useNavigate();
    const [email, setEmail] = useState("");
    const [pwd, setPwd] = useState("");

    useEffect(() => {}, []);

    async function handleSubmit(event) {
      event.preventDefault();
      await loginUser(email, pwd).then((token) => {
        if (!token) return;
        login(token);
      }).then(() => {
        navigate("/user/dashboard");
      });
    }

    return (
      <Form onSubmit={handleSubmit}>
        

        <InputField
          id="email"
          label="E-postadress"
          type="email"
          icon={<Mail size={18} />}
          autoComplete="off"
          onChange={(e) => setEmail(e.target.value)}
          autoFocus
          required
        />

        <InputField
          id="pwd"
          label="Lösenord"
          type="password"
          icon={<KeyRound size={18} />}
          onChange={(e) => setPwd(e.target.value)}
          required
        />

        <LoginWrapper>
          <Button type="submit" $variant="primary" $stretch>
            Logga in
          </Button>
        </LoginWrapper>

      </Form>
    );
  }