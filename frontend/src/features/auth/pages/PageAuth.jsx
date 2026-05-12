import styled from "styled-components";
import ButtonSetAuth from "../layouts/ButtonSetAuth";
import Icon from "@/common/components/Icon/Icon";

const Background = styled.div`
  background-color: var(--color-secondary);
  min-height: 100vh;
  display: flex;
  flex-direction: column;
  align-items: center;
`;

const Hero = styled.div`
  width: 100%;
  padding: var(--space-xl) var(--space-md) var(--space-xl);
  display: flex;
  flex-direction: column;
  justify-content: center;
  align-items: center;
  gap: var(--gap-l);
`;

const Title = styled.h1`
  color: var(--color-text-alt);
  font-family: var(--font-title);
  font-size: 2rem;
  font-weight: var(--font-weight-bold);
`;

const Card = styled.section`
  background-color: var(--color-primary);
  border-radius: 90px 90px 0 0;
  width: 100%;
  flex: 1;
  display: flex;
  justify-content: center;
  padding: var(--space-xl) var(--space-lg);
`;

const PanelInner = styled.div`
  display: flex;
  flex-direction: column;
  align-items: stretch;
  width: 100%;
  max-width: 320px;
`;

export default function PageAuth() {
  return (
    <>
      <title>Logga in | Registrera</title>
      <Background>
        <Hero>
          <Title>Logga in</Title>
        </Hero>
        <Card>
          <PanelInner>
            <ButtonSetAuth />
          </PanelInner>
        </Card>
      </Background>
    </>
  );
}