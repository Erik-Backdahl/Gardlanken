import styled from "styled-components";
import { Outlet } from "react-router-dom";
import ButtonSetAuth from "../layouts/ButtonSetAuth";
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

export default function PageAuth() {
  return (
    <>
      <title>Logga in | Registrera</title>
      <div>
        <Wrapper>
          <Icon alt="LOGO" src="" />
        </Wrapper>
        <Panel>
          <ButtonSetAuth />
        </Panel>
      </div>
    </>
  );
}
