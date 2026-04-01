import { NavLink } from "react-router-dom";

export default function Navigation() {
  // const [isMenuOpen, setIsMenuOpen] = useState(false);

  return (
    <>
      <nav>
        <ul>
          <li>
            <NavLink to="/">Hem</NavLink>
          </li>
          <li>
            <NavLink exact to="login">Logga in</NavLink>
          </li>
          <li>
            <NavLink exact to="about-us">Om oss</NavLink>
          </li>
        </ul>
      </nav>
    </>
  );
}
