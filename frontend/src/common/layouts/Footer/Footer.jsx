import Icon from "@/common/components/Icon/Icon";
import PathToLogo from "@/assets/images/hero.png";
import FormEmail from "@/common/components/Forms/FormEmail";
import FormInputEmail from "@/common/components/Forms/FormInputEmail";
import Container from "../Container/Container";
import ListEmpty from "@/common/components/List/ListEmpty";
import { useLocation } from "react-router-dom";

export default function Footer() {
  const { pathname } = useLocation();

  const hiddenOnPaths = ["/auth", "/auth/logga-in", "/auth/registrera"]; // add any paths here
  const isShown = !hiddenOnPaths.includes(pathname);
  
  return (  
    <>
      {isShown && (
      <footer>
        <Container align="center">
          <Icon src={PathToLogo} alt="Logo" />
        </Container>
        <Container align="center">
          <h2>Prenumerera på vårt nyhetsbrev!</h2>
          <p>
            Registrera dig för vårt nyhetsbrev för att hålla dig uppdaterad om det senaste gällande
            REKO-ringar.
          </p>
          <br />
          <FormEmail>
            <FormInputEmail placeholder={"Skriv ditt e-postadress här."} />
          </FormEmail>
          <br/><p>
            När du registrerar dig för detta nyhetsbrev godkänner du våra <u>köpvillkor</u> och <u>integritetspolicy</u>.
          </p>
        </Container>
        <Container align="center">
          <h2>Handla lokalt</h2>
          <ListEmpty>
            <li>Om oss</li>
            <li>Nyheter</li>
            <li>Kontakt</li>
            <li>FAQ</li>
          </ListEmpty>
          <br />
          <ListEmpty>
            <li>Hur det fungerar</li>
            <li>Produkter</li>
            <li>REKO-ringar</li>
            <li>Producenter</li>
          </ListEmpty>
          <br />
          <h2>För producenter</h2>
          <ListEmpty>
            <li>Bli producent</li>
            <li>Villkor</li>
          </ListEmpty>
        </Container>
        <Container align="center">
          <p>
            &copy; 2026 Maaker. Alla rättigheter förbehållna. | <u>Integritetspolicy</u> |{" "}
            <u>Villkor</u>
          </p>
        </Container>
      </footer>
      )}
    </>
  );
}
