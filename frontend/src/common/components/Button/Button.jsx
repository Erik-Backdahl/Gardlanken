import styled from "styled-components";

const Btn = styled.button`
  cursor: pointer;
  border: none;
  min-height: 24px;
  min-width: 24px;

  display: flex;
  flex-flow: row nowrap;
  justify-content: center;
  align-items: center;

  height: ${(props) => (props.$stretch ? "100%" : "initial")};
  width: ${(props) => (props.$stretch ? "100%" : "initial")};

  padding: var(--space-sm) var(--space-md);
  color: ${(props) =>
    (props.$variant === undefined && "var(--color-primary)") ||
    (props.$variant === "transparent" && "var(--color-text)") ||
    (props.$variant === "primary" && "var(--color-white)")};

  background: ${(props) =>
    (props.$variant === undefined && "var(--color-white)") ||
    (props.$variant === "transparent" && "none") ||
    (props.$variant === "primary" && "var(--color-primary)")};

  outline: ${(props) =>
    (props.$variant === undefined && "2px solid var(--color-primary)") ||
    (props.$variant === "transparent" && "none") ||
    (props.$variant === "primary" && "2px solid var(--color-primary)")};

  border-radius: ${(props) => (props.$corner ? "0" : "var(--border-radius-button)")};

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
      (props.$variant === "primary" && "var(--color-primary)")};

    background: ${(props) =>
      (props.$variant === undefined && "var(--color-primary)") ||
      (props.$variant === "transparent" && "var(--color-hover)") ||
      (props.$variant === "primary" && "var(--color-white)")};

    ${(props) => props.$variant === "primary" && "outline: 2px solid var(--color-primary);"}
  }

  &:not(:disabled):active {
    {/* Styling when button is clicked */}

    color: ${(props) =>
      (props.$variant === undefined && "var(--color-accent)") ||
      (props.$variant === "transparent" && "var(--color-text-alt); text-decoration: underline") ||
      (props.$variant === "primary" && "var(--color-accent)")};

    background: ${(props) =>
      (props.$variant === undefined && "var(--color-primary)") ||
      (props.$variant === "transparent" && "none") ||
      (props.$variant === "primary" && "var(--color-white)")};

    ${(props) => props.$variant === "primary" && "outline: 2px solid var(--color-primary);"}
  }
`;

/**
 * Standard button component.
 * @param {*} $variant Applies alternate stylings to the {@linkcode Button}.
 * - Default — Simple background with coloured border.
 * - `$variant="transparent"` — No border or background colour.
 * - `$variant="primary"` — Single saturated colour, no border.
 * @param {*} $corner If set, disables rounded corners.
 * @param {*} $stretch If set, {@linkcode Button} will fill up available space inside the parent element.
 * @param {*} disabled if set, prevents user from tabbing or clicking the {@linkcode Button}.
 * @example
 * // This example shows a button that is disabled as long as `valid` returns false.
 * let valid = false;
 * <Button disabled={!valid ? true : false}></Button>
 * @param {*} className Set this components HTML class.
 * @param {*} id Set this component's HTML id.
 * @param {*} onClick Defines a hook or function to be called when {@linkcode Button} is clicked.
 * @example
 * // Creating a toggle light/dark mode button.
 * <Button onClick={() => setDarkMode(!dark)} >
 * @param {*} ref Set this components ref.
 * @param {*} children An array that is nestled between {@linkcode Button} tags.
 * @example
 * <Button>I am a child element</Button>
 */
export default function Button({
  $corner,
  $stretch,
  $variant,
  className,
  disabled,
  id,
  onClick,
  ref,
  children,
}) {
  return (
    <Btn
      $corner={$corner}
      $stretch={$stretch}
      $variant={$variant}
      className={className}
      disabled={disabled}
      id={id}
      onClick={onClick}
      ref={ref}
    >
      {children}
    </Btn>
  );
}
