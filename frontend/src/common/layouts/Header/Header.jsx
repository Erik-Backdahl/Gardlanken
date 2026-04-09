import Navigation from "@/common/components/Navigation/Navigation";
import Button from "@/common/components/Button/Button.jsx";
import Icon from "@/common/components/Icon/Icon.jsx";

// Placehold path. Update when we get the actual logo.
import pathToLogo from "@/assets/images/hero.png";


export default function Header() {
  return (
    <>
      <header>
        <Icon size={100} scr={pathToLogo} alt="Logo" />
        <Navigation />
      </header>
    </>
  );
}
