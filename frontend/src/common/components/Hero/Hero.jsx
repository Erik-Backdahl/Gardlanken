import styled from "styled-components";
import HeroImage1 from "@/assets/images/hero1.jpg";

const Div = styled.div`
  height: 100vh;
  width: 100%;
  padding-top: var(--header-height);

  background: center / cover no-repeat url(${HeroImage1});

  display: flex;
  justify-content: center;
  align-items: center;
`;

export default function Hero({ $slideshow, children }) {
  return <Div $slideshow={$slideshow}>{children}</Div>;
}
