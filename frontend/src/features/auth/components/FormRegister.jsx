import { useEffect, useState} from "react";
import { useNavigate } from "react-router-dom";
import { User, CreditCard, Mail, Lock } from "lucide-react";
import styled from "styled-components";
import { registerNewUser } from "../services/authService";
import { useAuth } from "../hooks/useAuth";
import { EMAIL_REGEX, PWD_REGEX } from "@/common/types/regex";
import InputField from "@/common/components/Input/Input";

const BottomSection = styled.section`
  width: 80%;
  margin: 0 auto;
`;
const Form = styled.form`
  width: 100%;
  max-width: 480px;
  margin: 0 auto;
`;
const Title = styled.h1`
  color: #f5ede0;
  font-size: 2rem;
  font-weight: 800;
  text-align: center;
  margin-bottom: 1.5rem;
  margin-top: 3rem;
`;

const TermsRow = styled.label`
  display: flex;
  align-items: center;
  gap: 0.5rem;
  color: #f5ede0;
  font-size: 0.9rem;
  margin: 0.75rem 0 1.25rem;
  cursor: pointer;

  a {
    color: #f5ede0;
    text-decoration: underline;
  }
  input[type="checkbox"] {
    width: 1.1rem;
    height: 1.1rem;
    accent-color: #f5ede0;
  }
`;

const SubmitButton = styled.button`
  width: 100%;
  padding: 0.85rem;
  border-radius: 999px;
  border: none;
  background-color: #e8b89a;
  color: #3b5240;
  font-size: 1rem;
  font-weight: 700;
  cursor: pointer;
  transition: opacity 0.2s;

  &:disabled {
    opacity: 0.5;
    cursor: not-allowed;
  }
`;

const LoginRow = styled.p`
  text-align: center;
  color: #f5ede0;
  margin-top: 1.25rem;
  font-weight: 600;

  a {
    color: #f5ede0;
    text-decoration: underline;
    cursor: pointer;
  }
`;

const ErrorMsg = styled.p`
  color: #ffaaaa;
  text-align: center;
  margin-bottom: 0.5rem;
  min-height: 1.2em;
`;

export default function FormRegister() {
  const { login } = useAuth();
  const navigate = useNavigate();

  const [email, setEmail] = useState("");
  const [pwd, setPwd] = useState("");
  const [errMsg, setErrMsg] = useState("");
  
  const [validEmail, setValidEmail] = useState(false);
  const [validPwd, setValidPwd] = useState(false);
  useEffect(() => {
    setValidEmail(EMAIL_REGEX.test(email));
  }, [email]);
  
  useEffect(() => {
    setValidPwd(PWD_REGEX.test(pwd));
    setErrMsg("");
  }, [pwd]);
  
  async function handleSubmit(e) {
    e.preventDefault();
    await registerNewUser(email, pwd).then((token) => {
      if (!token) return;
      login(token);
      navigate("/user/dashboard");
    });
  }
  
  const [termsAccepted, setTermsAccepted] = useState(false);

  const canSubmit = validEmail && validPwd && termsAccepted;

  return (
    <Form onSubmit={handleSubmit}>
      <Title>Skapa konto</Title>
      <ErrorMsg>{errMsg}</ErrorMsg>
      <InputField
        id="email"
        label="E-postadress"
        type="email"
        icon={<Mail size={20} />}
        placeholder="E-postadress"
        value={email}
        onChange={(e) => setEmail(e.target.value)}
        autoComplete="off"
        required
      />

      <InputField
        id="pwd"
        label="Lösenord"
        type="password"
        icon={<Lock size={20} />}
        placeholder="Lösenord"
        value={pwd}
        onChange={(e) => setPwd(e.target.value)}
        required
      />
      <BottomSection>

        <TermsRow>
          <input
            type="checkbox"
            checked={termsAccepted}
            onChange={(e) => setTermsAccepted(e.target.checked)}
          />
          Jag godkänner <a href="/terms">villkoren</a> för medlemskap
        </TermsRow>

        <SubmitButton type="submit" disabled={!canSubmit}>
          Skapa konto
        </SubmitButton>

        <LoginRow>
          Har du redan ett konto?{" "}
          <a onClick={() => navigate("/auth/login")}>Logga in</a>
        </LoginRow>
      </BottomSection>
    </Form>
  );
}