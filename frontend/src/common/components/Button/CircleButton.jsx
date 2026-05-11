import styled from "styled-components";

const Btn = styled.button`
  cursor: pointer;
  border: none;
  min-height: 24px;
  min-width: 24px;
  aspect-ratio: 1/1;

  display: flex;
  flex-flow: row nowrap;
  justify-content: center;
  align-items: center;

  padding: var(--space-sm);

  color: ${(props) =>
    (props.$variant === undefined && "var(--color-primary)") ||
    (props.$variant === "transparent" && "var(--color-text)") ||
    (props.$variant === "boring" && "var(--color-text)") ||
    (props.$variant === "primary" && "var(--color-white)")};

  background: ${(props) =>
    (props.$variant === undefined && "var(--color-white)") ||
    (props.$variant === "transparent" && "none") ||
    (props.$variant === "boring" && "#dddddd") ||
    (props.$variant === "primary" && "var(--color-primary)")};

  box-shadow: ${(props) =>
    (props.$variant === undefined && "inset 0 0 0 2px var(--color-primary)") ||
    (props.$variant === "transparent" && "none") ||
    (props.$variant === "boring" && "none") ||
    (props.$variant === "primary" && "none")};

  border-radius: 1000px;

& a {
  height: 100%;
  width: 100%;
}

&:disabled {
    {/* Button styling when disabled */}
    cursor: default;
    opacity: 0.55;
  }

  &:not(:disabled):hover {
    {/* Mouse hover styling when button is not disabled */}
    color: ${(props) =>
      (props.$variant === undefined && "var(--color-white)") ||
      (props.$variant === "transparent" && "var(--color-text); text-decoration: underline") ||
      (props.$variant === "boring" && "var(--color-text)") ||
      (props.$variant === "primary" && "var(--color-primary)")};

    background: ${(props) =>
      (props.$variant === undefined && "var(--color-primary)") ||
      (props.$variant === "transparent" && "var(--color-hover)") ||
      (props.$variant === "boring" && "var(--color-hover)") ||
      (props.$variant === "primary" && "var(--color-white)")};
  }

  &:not(:disabled):active {
    {/* Styling when button is clicked */}

    color: ${(props) =>
      (props.$variant === undefined && "var(--color-accent)") ||
      (props.$variant === "transparent" && "var(--color-text-alt); text-decoration: underline") ||
      (props.$variant === "boring" && "var(--color-text-alt)") ||
      (props.$variant === "primary" && "var(--color-accent)")};

    background: ${(props) =>
      (props.$variant === undefined && "var(--color-primary)") ||
      (props.$variant === "transparent" && "none") ||
      (props.$variant === "boring" && "var(--color-hover)") ||
      (props.$variant === "primary" && "var(--color-white)")};
  }
`;

export default function CircleButton({ $variant, children, ...props }) {
  return (
    <Btn $variant={$variant} {...props}>
      {children}
    </Btn>
  );
}
