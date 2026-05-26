import styled from "styled-components";

const Btn = styled.button`
  display: flex;
  flex-flow: column nowrap;
  justify-content: flex-start;
  align-items: center;

  background: none;
  border: none;

  padding-top: var(--space-sm);
  padding-inline: var(--space-xs);
  min-width: var(--header-height);
  height: var(--header-height);
  width: 100%;
  color: var(--color-text-alt);

  &:hover {
    background-color: var(--color-hover);
  }
`;

export default function HeaderButton({ children, ...props }) {
  return <Btn {...props}>{children}</Btn>;
}
