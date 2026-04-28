import styled from "styled-components";

const Div = styled.div`
  padding: var(--space-10);
`;

export default function ButtonSet({ buttons }) {
  return (
    <>
      <Div>{buttons}</Div>
    </>
  );
}
