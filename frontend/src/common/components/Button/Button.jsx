import styled from "styled-components";

const Btn = styled.button`
  border-radius: var(--border-radius-button);
  border: 2px solid var(--color-primary);
  background: ${(props) => (props.primary ? "var(--color-primary)" : "var(--color-white)")};
  color: ${(props) => (props.primary ? "var(--color-white)" : "var(--color-primary)")};
  cursor: pointer;
  padding: var(--box-spacing-xs) var(--box-spacing-m);

  &:not(:disabled):hover {
    {/* Styling when button is not disabled */}
    background: ${(props) => (props.primary ? "var(--color-white)" : "var(--color-accent)")};
    color: ${(props) => (props.primary ? "var(--color-accent)" : "var(--color-white)")};
  }

  &:disabled {
    {/* Styling when button is disabled */}
    cursor: default;
    opacity: 0.55;
  }
`;

export default function Button({ $filled, onClick, disabled, children }) {
  return (
    <Btn primary={$filled ? true : undefined} onClick={onClick} disabled={disabled}>
      {children}
    </Btn>
  );
}
