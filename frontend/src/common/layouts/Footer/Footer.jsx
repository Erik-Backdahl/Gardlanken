import PathToLogo from "@/assets/images/bil.png";

import {
  FooterContainer,
  LogoWrapper,
  Logo,
  Section,
  Title,
  FooterText,
  Copyright,
} from "./Footer.styles";

export default function Footer() {
  return (
    <FooterContainer>
      {/* LOGGA */}
      <LogoWrapper>
        <Logo src={PathToLogo} alt="Logo" />
      </LogoWrapper>

      {/* HANDLA LOKALT */}
      <Section>
        <Title>Handla lokalt</Title>

        <FooterText>Om oss</FooterText>
        <FooterText>Nyheter</FooterText>
        <FooterText>Kontakt</FooterText>
        <FooterText>FAQ</FooterText>
      </Section>

      {/* HUR DET FUNGERAR */}
      <Section>
        <Title>Hur det fungerar</Title>

        <FooterText>Produkter</FooterText>
        <FooterText>REKO-ringar</FooterText>
        <FooterText>Producenter</FooterText>
      </Section>

      <Copyright>
        © 2026 Maaker. Alla rättigheter förbehållna.
      </Copyright>
    </FooterContainer>
  );
}

