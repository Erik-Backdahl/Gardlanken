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
  }
  body {
    padding-top: var(--header-height);
    font-family: var(--font-text);
    color: var(--color-text);
  }

  /* The following CSS selectors affects <NavLink/> components */
  a.active {
    text-decoration: none;
  }
  a.pending {
    text-decoration: none;
  }

  button {
    cursor: pointer;
  }

  h1,h2,h3,h4,h5,h6 {
    font-family: var(--font-title);
  }
  h1 {
    font-size: var(--font-size-3xl);
  }
  h2 {
    font-size: var(--font-size-2xl);
  }
  h3 {
    font-size: var(--font-size-xl);
  }
  h4 {
    font-size: var(--font-size-l);
  }
  p {
    font-size: var(--font-size-m);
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
