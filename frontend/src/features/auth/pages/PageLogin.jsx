import styled from "styled-components";
import FormLogin from "../components/FormLogin";
import Icon from "@/common/components/Icon/Icon";

const Wrapper = styled.div`
  width: 100%;
  height: 20vw;
  display: flex;
  justify-content: center;
  align-items: center;
`;

const Panel = styled.section`
  display: flex;
  flex-flow: column nowrap;
  justify-content: center;
  align-items: left;
  margin: auto;
  padding: 5vw;
  width: 90%;
  height: 400px;
  border: 1px solid black;
`;

const TopLeft = styled.div`
  position: absolute;
  top: 0;
  left: 0;
`;

export default function PageLogin() {
  return (
    <>
      <title>Logga in</title>
      <Wrapper>
        <Icon src="" alt="LOGO" />
      </Wrapper>
      <Panel>
        <FormLogin />
      </Panel>
    </>
  );
}
