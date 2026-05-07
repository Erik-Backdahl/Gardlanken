import styled from "styled-components";

const Btn = styled.button`
  display: flex;
  flex-flow: column nowrap;
  justify-content: flex-start;
  align-items: center;

  background: none;
  border: none;
  outline: none;

  padding-top: var(--space-sm);
  padding-inline: 4px;
  min-width: var(--header-height);
  height: var(--header-height);
  width: max-content;

  &:hover {
    background-color: var(--color-hover);
  }
`;

export default function HeaderButton({ children, ...props }) {
  return <Btn {...props}>{children}</Btn>;
}
