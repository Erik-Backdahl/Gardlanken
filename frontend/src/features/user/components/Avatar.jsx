import styled from "styled-components";

const AvatarWrapper = styled.div`
  border: var(--border-default);
  border-radius: 1000px;
  background-color: #f0e5dc;
  width: 100px;
  height: 100px;

  &img {
    width: 100%;
    height: 100%;
  }
`;

export default function Avatar({ ...props }) {
  return (
    <AvatarWrapper {...props}>
      <img alt={props.alt ?? ``} src={props.src ?? `Profil bild`} />
    </AvatarWrapper>
  );
}
