import styled from "styled-components";
import { NavLink } from "react-router-dom";
import { Tractor } from "lucide-react";

const Anchor = styled(NavLink)`
  margin: 0;
  padding: 0;
  box-sizing: border-box;
  height: var(--header-height);
  width: 56px;
  color: var(--color-white);
  display: flex;
  justify-content: center;
  align-items: center;

  &:hover {
    background-color: var(--color-hover);
  }
`;

const Icon = styled(Tractor)`
  margin: auto;
`;

export default function Logo() {
  return (
    <Anchor to={"/"} title="Hem" reloadDocument>
      <Icon size={50} strokeWidth={1} />
    </Anchor>
  );
}
