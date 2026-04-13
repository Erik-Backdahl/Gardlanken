import styled from "styled-components";

const Button = styled.button`
  border-radius: var(--border-radius-button);
  border: 2px solid var(--color-primary);
  background: ${props => props.primary ? "var(--color-primary)" : "var(--color-white)"};
  color: ${props => props.primary ? "var(--color-white)" : "var(--color-primary)" };
  cursor: pointer;
  padding: var(--box-spacing-xs) var(--box-spacing-m);

  &:hover{
    background: ${props => props.primary ? "var(--color-white)": "var(--color-accent)" };
    color: ${props => props.primary ? "var(--color-accent)" : "var(--color-white)" };
  }
`
export default Button;

