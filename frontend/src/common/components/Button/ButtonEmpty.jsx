import styled from "styled-components";

const Button = styled.button`
  background: transparent;
  color: var(--color-white);
  cursor: pointer;
  outline: none;
  border: none;
  padding: var(--box-spacing-xs) var(--box-spacing-m);

  &:hover{
    background: rgba(0, 0, 0, 0.2);
    color: var(--color-white);
  }
`
export default Button;
