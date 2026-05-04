import styled from "styled-components";

const Title = styled.h1`
  width: 100%;
  padding-block: 8px 16px;
  text-align: left;
  ${(props) =>
    (props.$align === "center" && `text-align: center;`) ||
    (props.$align === "right" && `text-align: right;`)}
`;
export default Title;
