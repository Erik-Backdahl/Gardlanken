import styled from "styled-components";

export const FooterContainer = styled.footer`
  background: linear-gradient(to bottom, #16352b, #2f6b53);
  color: white;
  min-height: 100vh;
  padding: 4rem 2rem;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  text-align: center;
`;

export const LogoWrapper = styled.div`
  margin-bottom: 3rem;
`;

export const Logo = styled.img`
  width: 70px;
  height: 70px;
  object-fit: contain;
`;

export const Section = styled.div`
  margin-bottom: 3rem;
`;

export const Title = styled.h2`
  color: white;
  font-size: 2rem;
  margin-bottom: 1rem;
`;

export const FooterText = styled.p`
  margin: 0.5rem 0;
  color: white;
`;

export const Copyright = styled.p`
  margin-top: 4rem;
  font-size: 0.9rem;
  opacity: 0.8;
`;