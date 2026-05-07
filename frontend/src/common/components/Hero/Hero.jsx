import { Children } from "react";
import styled from "styled-components";

const Div = styled.div`
  height: 100vh;
  width: 100%;
  padding-top: var(--header-height);

  background: ${(props) => props.$background || "transparent"};

  display: flex;
  justify-content: center;
  align-items: center;
`;

export default function Hero({ $background, $slideshow, children }) {
  let slideCard = Children.map($slideshow, ($slide) => {
    return <div style={{ background: `center / cover no-repeat url(${$slide})` }} />;
  });

  return <Div $background={$background} $slideshow={$slideshow}>{children}</Div>;
}
