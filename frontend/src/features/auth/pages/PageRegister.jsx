import styled from "styled-components";
import FormRegister from "../components/FormRegister";
import { useNavigate } from "react-router-dom";

const Page = styled.div`
  min-height: 100vh;
  background-color: #3b5240;
  display: flex;
  flex-direction: column;
  padding: 1rem;
`;

const BackButton = styled.button`
  background: none;
  border: none;
  color: #f5ede0;
  font-size: 1rem;
  cursor: pointer;
  display: flex;
  align-items: center;
  gap: 0.3rem;
  margin-bottom: 1.5rem;
  padding: 0.5rem 0.8rem;
  border-radius: 20px;
  background-color: #f5ede0;
  color: #3b5240;
  width: fit-content;
`;

export default function PageRegister() {
  const navigate = useNavigate();

  return (
    <Page>
      <BackButton onClick={() => navigate(-1)}>← Tillbaka</BackButton>
      <FormRegister />
    </Page>
  );
}