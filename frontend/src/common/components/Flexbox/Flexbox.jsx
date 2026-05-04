import styled from "styled-components";

const Flexbox = styled.div`
  display: flex;
  flex-wrap: nowrap;
  justify-content: flex-start;
  align-items: center;
  ${(props) =>
    (props.$direction === "col" && `flex-direction: column;`) ||
    (props.$direction === "row" && `flex-direction: row;`)};

  ${(props) =>
    (props.$gap === "s" && `gap: 8px;`) ||
    (props.$gap === "m" && `gap: 16px;`) ||
    (props.$gap === "l" && `gap: 24px;`)};

  ${(props) =>
    (props.$padding === "s" && `padding: 8px;`) ||
    (props.$padding === "m" && `padding: 16px;`) ||
    (props.$padding === "l" && `padding: 24px;`)}
`;

export default Flexbox;
