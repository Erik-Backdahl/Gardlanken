import { NavLink } from "react-router-dom";
import Button from "../Button/Button";

export default function Navigation() {
  // const [isMenuOpen, setIsMenuOpen] = useState(false);

  return (
    <>
      <nav>
        <ul>
          <li>
            <NavLink to="/">
              <Button>Hem</Button>
            </NavLink>
          </li>
          <li>
            <NavLink to="login">
              <Button>Logga in</Button>
            </NavLink>
          </li>
          <li>
            <NavLink to="om-oss">
              <Button>Om oss</Button>
            </NavLink>
          </li>
        </ul>
      </nav>
    </>
  );
}
