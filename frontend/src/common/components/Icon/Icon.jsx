import styled from "styled-components";

const Frame = styled.div`
  border: 1px solid var(--color-black);
  color: var(--color-white);
  width: 48px;
  height: 48px;
`;

export default function Icon({scr, alt}) {
  return(
    <>
      <Frame>
        <img
          scr={scr}
          alt={alt}
        />
      </Frame>
    </>
  )
};
