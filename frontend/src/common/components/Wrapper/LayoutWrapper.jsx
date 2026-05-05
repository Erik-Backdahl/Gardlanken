import styled from "styled-components";

const Wrap = styled.div`
  margin: 0;
  padding: 0 var(--global-inline-spacing);
  outline: none;
  width: 100%;
  overflow: hidden;
  background: ${(props) => props.$background || "var(--color-white)"};
`;

/**
 * Wrapper component that should wrapping Layout components only (for example: Header, Footer, etc).
 *
 * @param {*} $background Set this component's background color or image. If none is set, background is `transparent`.
 * @example <Wrapper $background={"var(--color-primary)"}></Wrapper>
 * @param {*} $padding Sets padding size. The values are:
 * @example
 * <Wrapper $padding={"xs"}></Wrapper>
 * <Wrapper $padding={"s"}></Wrapper>
 * <Wrapper $padding={"m"}></Wrapper> // Default
 * <Wrapper $padding={"l"}></Wrapper>
 * <Wrapper $padding={"xl"}></Wrapper>
 * <Wrapper $padding={"2xl"}></Wrapper>
 * @param {*} as Changes this component to a different HTML element (polymorphism). By default, {@linkcode Wrapper} is a div.
 * @example
 * // This example transforms the Wrapper into a section.
 * <Wrapper as={"section"}></Wrapper>
 * @param {*} className Set this component's HTML class.
 * @param {*} id Set this component's HTML id.
 * @param {*} children Child components between the {@linkcode Wrapper} tags.
 */
export default function LayoutWrapper({ $background, $padding, as, className, id, children }) {
  return (
    <Wrap $background={$background} $padding={$padding} as={as} className={className} id={id}>
      {children}
    </Wrap>
  );
}
