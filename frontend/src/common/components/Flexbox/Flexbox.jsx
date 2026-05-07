import styled from "styled-components";

const Flex = styled.div`
  display: flex;
  flex-wrap: nowrap;
  justify-content: ${(props) => props.$justify || "flex-start"};
  align-items: ${(props) => props.$align || "center"};

  width: 100%;

  ${(props) =>
    (props.$direction === "col" && `flex-direction: column;`) ||
    (props.$direction === "row" && `flex-direction: row;`)};

  ${(props) =>
    (props.$gap === "s" && `gap: var(--gap-s);`) ||
    (props.$gap === "m" && `gap: var(--gap-m);`) ||
    (props.$gap === "l" && `gap: var(--gap-l);`)};
`;

export default function Flexbox({ $align, $direction, $gap, $justify, children, ...props }) {
  return (
    <Flex $align={$align} $direction={$direction} $gap={$gap} $justify={$justify} {...props}>
      {children}
    </Flex>
  );
}
