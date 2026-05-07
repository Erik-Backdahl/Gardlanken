import styled from "styled-components";

const Wrap = styled.div`
  margin: 0;
  padding: 0 var(--layout-inline-padding);
  outline: none;
  width: 100%;
  background: ${(props) => props.$background || "transparent"};
`;

/**
 * Wrapper component that should wrapping Layout components only (for example: Header, Footer, etc).
 *
 * @param {*} $background Set this component's background color or image. If none is set, background is `transparent`.
 * @example <Wrapper $background={"var(--color-primary)"}></Wrapper>
 * @param {*} as Changes this component to a different HTML element (polymorphism). By default, {@linkcode Wrapper} is a div.
 * @example
 * // This example transforms the Wrapper into a section.
 * <Wrapper as={"section"}></Wrapper>
 * @param {*} className Set this component's HTML class.
 * @param {*} id Set this component's HTML id.
 * @param {*} children Child components between the {@linkcode Wrapper} tags.
 */
export default function LayoutWrapper({ $background, as, className, id, children }) {
  return (
    <Wrap $background={$background} as={as} className={className} id={id}>
      {children}
    </Wrap>
  );
}
