import styled from "styled-components";

const Wrap = styled.div`
  min-height: ${(props) => (props.$stretch ? "100%" : "initial")};
  min-width: ${(props) => (props.$stretch ? "100%" : "initial")};

  background: ${(props) => props.$background || "transparent"};

  margin: ${(props) =>
    (props.$margin === undefined && "0") ||
    (props.$margin === "xs" && "var(--space-xs)") ||
    (props.$margin === "s" && "var(--space-sm)") ||
    (props.$margin === "m" && "var(--space-md)") ||
    (props.$margin === "l" && "var(--space-lg)") ||
    (props.$margin === "xl" && "var(--space-xl)")};

  padding: ${(props) =>
    (props.$padding === "xs" && "4px") ||
    (props.$padding === "s" && "8px") ||
    ((props.$padding === "m" || props.$padding === undefined) && "16px") ||
    (props.$padding === "l" && "24px") ||
    (props.$padding === "xl" && "32px") ||
    (props.$padding === "2xl" && "64px")};

  border-radius: ${(props) => (props.$corner ? "var(--border-radius-menu)" : "0")};
`;

/**
 * Basic parent component that provides margin, padding and background for its {@linkcode children} components.
 *
 * @param {*} $background Set this component's background color or image. If none is set, background is `transparent`.
 * @example <Wrapper $background={"transparent"}></Wrapper>
 * @param {*} $margin Sets margin size.
 * @param {*} $padding Sets padding size. The values are:
 * @example
 * <Wrapper $padding={"xs"}></Wrapper>
 * <Wrapper $padding={"s"}></Wrapper>
 * <Wrapper $padding={"m"}></Wrapper>
 * <Wrapper $padding={"l"}></Wrapper>
 * <Wrapper $padding={"xl"}></Wrapper>
 * <Wrapper $padding={"2xl"}></Wrapper>
 * @param {*} $stretch If set, this component will fill up available space in parent component.
 * @param {*} as Changes this component to a different HTML element (polymorphism). By default, {@linkcode Wrapper} is a div.
 * @example
 * // This example transforms the Wrapper into a section.
 * <Wrapper as={"section"}></Wrapper>
 * @param {*} className Set this component's HTML class.
 * @param {*} id Set this component's HTML id.
 * @param {*} children Child components between the {@linkcode Wrapper} tags.
 */
export default function Wrapper({ children, ...props }) {
  return (
    <Wrap
      $background={props.$background}
      $margin={props.$margin}
      $padding={props.$padding}
      $stretch={props.$stretch}
      $corner={props.$corner}
      {...props}
    >
      {children}
    </Wrap>
  );
}
