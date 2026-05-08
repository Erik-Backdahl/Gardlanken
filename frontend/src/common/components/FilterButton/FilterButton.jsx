import styled from "styled-components";

export default function FilterButton({
  text,
  active,
  ...props
}) {
  return (
    <ButtonContainer active={active} {...props}>
      {text}
    </ButtonContainer>
  );
}

const ButtonContainer = styled.button`
  border: 1px solid #ddd;
  border-radius: 999px;
  padding: 10px 16px;

  background: ${({ active }) =>
    active ? "green" : "#FFF"};

  color: ${({ active }) =>
    active ? "white" : "black"};

  font-size: 12px;
  font-weight: 600;
  cursor: pointer;
  transition: 0.2s ease;
  &:hover {
    transform: translateY(-2px);

    box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
  }
`;
