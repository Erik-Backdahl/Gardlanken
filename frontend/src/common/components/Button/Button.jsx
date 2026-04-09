import styled from "styled-components";

const Button = styled.button`
  border-radius: var(--border-radius-button);
  border: 2px solid #bf4f74;
  background: ${props => props.primary ? "var(--color-primary)" : "white" };
  color: ${props => props.primary ? "white" : "var(--color-primary)" };
  margin: 0 1em;
  padding: 0.25em 1em;

  &:hover{
    cursor: pointer;
    background: ${props => props.primary ? "white" : "var(--color-primary)" };
    color: ${props => props.primary ? "var(--color-primary)" : "white" };
  }
`
export default Button;

