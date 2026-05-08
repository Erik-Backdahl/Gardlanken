import styled from "styled-components";

const Flexbox = styled.div`
  display: flex;
  ${(props) =>
    props.$direction === "row" ||
    (props.$direction === undefined && "flex-flow: row nowrap") ||
    (props.$direction === "col" && "flex-flow: column nowrap") ||
    (props.$direction === "row wrap" && "flex-flow: row wrap") ||
    (props.$direction === "col wrap" && "flex-flow: column wrap")};

  justify-content: ${(props) => props.$justify || "center"};
  align-items: ${(props) => props.$align || "center"};

  ${(props) =>
    (props.$gap === "s" && `gap: var(--gap-s);`) ||
    (props.$gap === "m" && `gap: var(--gap-m);`) ||
    (props.$gap === "l" && `gap: var(--gap-l);`)};
    
`;

const Item = styled.div`
  ${(props) =>
    (props.$stretch === "width" && "width: 100%;") ||
    (props.$stretch === "height" && "height: 100%;") ||
    (props.$stretch === "both" && "height: 100%;width: 100%;")}

`;

/**
 * The start component of the flexbox. Every {@linkcode Flex.Item} should be a child component to this {@linkcode Flex}.
 *
 * @example
 * <Flex>
 *   <Flex.Item>
 *     <h1>Some Title</h1>
 *   </Flex.Item>
 *   <Flex.Item>
 *     <button>Button1</button>
 *   </Flex.Item>
 *   <Flex.Item>
 *     <div>
 *       <ul></ul>
 *     </div>
 *   </Flex.Item>
 * </Flex>
 */
function Flex({ children, ...props }) {
  return (
    <Flexbox
      $direction={props.$direction}
      $justify={props.$justify}
      $align={props.$align}
      {...props}
    >
      {children}
    </Flexbox>
  );
}

function FlexItem({ children, ...props }) {
  return (
    <Item $flex={props.$flex} $stretch={props.$stretch} {...props}>
      {children}
    </Item>
  );
}

/**
 * @summary {@linkcode Flex.Item} should wrap around each item you want to be displayed in this flexbox.
 * @parent {@linkcode Flex}
 */
Flex.Item = FlexItem;

export default Flex;
