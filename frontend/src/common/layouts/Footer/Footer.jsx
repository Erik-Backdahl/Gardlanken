import Icon from "@/common/components/Icon/Icon";
import PathToLogo from "@/assets/images/hero.png";
import FormEmail from "@/common/components/Forms/FormEmail";
import FormInputEmail from "@/common/components/Forms/FormInputEmail";
import Container from "../Container/Container";

export default function Footer() {
  return (
    <>
      <footer>
        <Icon size={100} src={PathToLogo} alt="Logo" />
        <Container>
          <h2>Prenumerera på vårt nyhetsbrev!</h2>
          <p>
            Registrera dig för vårt nyhetsbrev för att hålla dig uppdaterad om det senaste gällande REKO-ringar.
          </p>
          <FormEmail>
            <FormInputEmail placeholder={"Skriv ditt e-postadress här."}/>
          </FormEmail>
          <p>
            När du registrerar dig för detta byhetsbrev godkänner du våra <u>köpvillkor</u> och <u>integritetspolicy</u>.
          </p>
        </Container>
        <Container>
          <h2>Handla lokalt</h2>
          <ul>
            <li>Om oss</li>
            <li>Nyheter</li>
            <li>Kontakt</li>
            <li>FAQ</li>
          </ul>
          <ul>
            <li>Hur det fungerar</li>
            <li>Produkter</li>
            <li>REKO-ringar</li>
            <li>Producenter</li>
          </ul>
          <h2>För producenter</h2>
          <ul>
            <li>Bli producent</li>
            <li>Villkor</li>
          </ul>
        </Container>
        <Container>
          <p>
            &copy; 2026 Maaker. Alla rättigheter förbehållna. | <u>Integritetspolicy</u> | <u>Villkor</u>
          </p>
        </Container>
      </footer>
    </>
  );
}
