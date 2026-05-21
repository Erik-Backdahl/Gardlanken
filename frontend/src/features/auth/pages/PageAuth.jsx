import styled from "styled-components";
import ButtonSetAuth from "../layouts/ButtonSetAuth";
import FormLogin from "../components/FormLogin";

const BackGround = styled.div`
  background-color: var(--color-primary);
  min-height: 100vh;
  padding-top: var(--header-height);
  display: flex;
  flex-direction: column;
  align-items: center;
`;

const TitleWrapper = styled.div`
  width: 100%;
  display: flex;
  justify-content: center;
  align-items: center;
  padding: 2.5rem 0 3rem;
`;

const Title = styled.h1`
  color: var(--color-text-light, #fff);
  font-size: 2.5rem;
  font-weight: 700;
`;

const Blob = styled.div`
  background-color: var(--color-primary-muted);
  border-radius: 50% 50% 0 0 / 12% 12% 0 0;
  width: 100%;
  flex: 1;
  display: flex;
  justify-content: center;
  padding: 3rem 5vw 4rem;
`;

const Panel = styled.section`
  display: flex;
  flex-flow: column nowrap;
  align-items: center;
  width: 100%;
  max-width: 360px;
`;

export default function PageAuth() {
  return (
    <>
      <title>Logga in | Registrera</title>
      <BackGround>
        <TitleWrapper>
          <Title>Logga in</Title>
        </TitleWrapper>
        <Blob>
          <Panel>
          <FormLogin/>
            <ButtonSetAuth />
          </Panel>
        </Blob>
      </BackGround>
    </>
  );
}