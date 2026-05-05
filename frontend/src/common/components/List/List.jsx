import { Children } from "react";
import styled from "styled-components";

const Ulist = styled.ul`
  margin: 0;
  padding: 0;

  display: flex;
  justify-content: flex-start;
  align-items: baseline;
  flex-direction: ${(props) => (props.$horizontal ? `row` : `column`)};
  ${(props) =>
    (props.$horizontal && props.$gap === "s" && "gap: var(--space-md);") ||
    (props.$horizontal && props.$gap === "m" && "gap: var(--space-lg);") ||
    (props.$horizontal && props.$gap === "l" && "gap: var(--space-xl);") ||
    (props.$gap === "s" && "gap: var(--space-xs);") ||
    (props.$gap === "m" && "gap: var(--space-sm);") ||
    (props.$gap === "l" && "gap: var(--space-md);")}

  list-style: ${(props) => props.$bullet || "none"};

  & ol,
  ul {
    padding-left: 1ch;
  }
`;

const ListItem = styled.li`
  height: 100%;
  margin-left: ${(props) => (props.$bullet === true ? "20px" : "0px;")};
`;

/**
 * Creates a dynamically sized unordered list (`<ul/>`). Use this for simple and non-complicated lists.
 *
 * @param {*} $bullet Sets the list's bullet design. Example: `$bullet={"disc"}`.
 *
 * Common designs are: `"disc"`, `"circle"`, `"square"`, `"'\\25B8'"`, `"'– '"`.
 * @param {*} $gap Sets the space between each list items. Values are:
 * - `$gap={"s"}`
 * - `$gap={"m"}`
 * - `$gap={"l"}`
 * @param {*} $horizontal Sets a horizontal list. Example: `<List $horizontal >`
 * @param {*} className Set this component's HTML class.
 * @param {*} id Set this component's HTML id.
 * @param {*} children A nestled array of `number`, `string`, or other React components.
 * @example
 * // An array can be directly declared inside as a child element.
 * <List>
 *   {[
 *     <button>This is a button</button>,
 *     <button>This is a button</button>,
 *     <button>This is a button</button>,
 *   ]}
 * </List>
 */
export default function List({ $bullet, $gap, $horizontal, className, id, children }) {
  let listItems = Children.map(children, (child) => {
    return <ListItem $bullet={$bullet ? true : false}>{child}</ListItem>;
  });

  return (
    <Ulist $bullet={$bullet} $gap={$gap} $horizontal={$horizontal} className={className} id={id}>
      {listItems}
    </Ulist>
  );
}
