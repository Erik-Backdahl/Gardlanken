import styled from "styled-components";

// Might need to move this const to a dedicated file????
const breakpointDesktop = 601;

const Container = styled.div`
  background: var(--color-tertiary);
  color: var(--color-black);
  padding: var(--box-spacing-m) var(--box-spacing-l);
  display: flex;
  flex-direction: column;
  justify-content: start;


  ${props =>
    props.align === "center" && `align-items: center;` ||
    props.align === "right" && `align-items: right;` ||
    props.align === "left" && `align-items: left;`
  }

  @media screen and (min-width: ${breakpointDesktop}px) {
    ${props =>
      props.padding === "s" && `padding-inline: var(--box-spacing-s);` ||
      props.padding === "m" && `padding-inline: var(--box-spacing-m);` ||
      props.padding === "l" && `padding-inline: var(--box-spacing-l);` ||
      props.padding === "xl" && `padding-inline: var(--box-spacing-xl);` ||
      props.padding === "xxl" && `padding-inline: var(--box-spacing-xxl);`
    }
    }
  }
`;

export default Container;
