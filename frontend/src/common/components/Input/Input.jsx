import styled from "styled-components";

const InputWrapper = styled.div`
  display: flex;
  align-items: center;
  gap: 8px;
  background-color: var(--color-input-bg, #f5f0e8);
  border-radius: 10px;
  padding: 7px 16px;
  width: 65%;
  align-self: center;
  border: 1px solid var(--color-text-dark, #333);
`;

const StyledInput = styled.input`
  border: none;
  background: transparent;
  outline: none;
  flex: 1;
  font-size: 0.9rem;
  color: var(--color-text-dark, #333);
`;

const IconWrapper = styled.span`
  display: flex;
  align-items: center;
  color: var(--color-text-muted, #888);
`;

const Label = styled.label`
  font-size: 0.9rem;
  color: var(--color-text-light, #fff);
  align-self: center;
`;

const Section = styled.section`
  display: flex;
  flex-direction: column;
  gap: 6px;
  width: 100%;
`;

export default function InputField({ id, label, icon, ...props }) {
  return (
    <Section>
      {label && <Label htmlFor={id}>{label}</Label>}
      <InputWrapper>
        {icon && <IconWrapper>{icon}</IconWrapper>}
        <StyledInput id={id} {...props} />
      </InputWrapper>
    </Section>
  );
}