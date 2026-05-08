import { createGlobalStyle } from "styled-components";
import "./variables.css";

// Normally, we use the 'styled-components' package to style React components
// (See here for examples: https://styled-components.com/docs/basics#getting-started)
//
// There can be cases where this is impractical, then you can use
// GlobalStyle CSS classes instead.
//
// Here's an example on how you can add classNames to a component:
//
//   export default function MyComponent({ $className }) {
//     return(
//       <div className={$className}></div>
//     )
//   }
const GlobalStyle = createGlobalStyle`
  * {
    padding: 0;
    margin: 0;
    box-sizing: border-box;
    color: var(--color-text);
  }
  body {
    padding-top: var(--header-height);
  }

  /* The following CSS selectors affects <NavLink/> components */
  a.active {
    color: var(--color-black);
    text-decoration: none;
    &:hover{
      text-decoration: underline;
    }
    button & {
      color: #000000;
    }
  }
  a.pending {
    color: var(--color-grey);
    text-decoration: none;
  }

  button {
    cursor: pointer;
  }

  .flex {
    display: flex;
  }
  .flex.row {
    flex-flow: row nowrap;
    align-items: center;
  }
  .flex.col {
    flex-flow: column nowrap;
    align-items: center;
  }
  .flex.start {
    justify-content: flex-start;
  }
  .flex.end {
    justify-content: flex-end;
  }
  .flex.center {
    justify-content: center;
  }
  .flex.space-between {
    justify-content: space-between;
  }
  .flex.space-around {
    justify-content: space-around;
  }


  /* The following three classNames affects if an element is visible or not */
  .visible {
    /* Is visible and takes up space */
    visibility: visible;
  }
  .hidden {
    /* Is invisible, but the element will still take up space */
    visibility: hidden;
  }
  .collapse {
    /* Is invisible, and the element will no longer take up space */
    visibility: collapse;
  }

  .width-max {
    width: 100%;
  }
`;
export default GlobalStyle;
