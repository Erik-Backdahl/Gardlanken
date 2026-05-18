import styled from "styled-components";
import { Home, BookUser, ShoppingBag } from "lucide-react";
import { useNavigate } from "react-router-dom";
import { breakpointWidth } from "@/common/types/breakpoints";
import Flex from "@/common/components/Flexbox/Flex";
import { useAuth } from "@/features/auth/hooks/useAuth";

const Square = styled.button`
  background-color: var(--color-primary);
  border: var(--border-default);
  border-radius: var(--border-radius-button);
  width: 120px;
  height: 120px;
`;

function SquareBtn({ children, ...props }) {
  return (
    <Square {...props}>
      <Flex as={"span"} $direction={"col"} $gap={"s"} $align={"center"} $justify={"space-between"}>
        {children}
      </Flex>
    </Square>
  );
}

const SquareTitle = styled.p`
  font: var(--font-weight-medium) var(--font-size-l) var(--font-title);
  color: var(--color-text-alt);
`;
const SquareText = styled.p`
  font: var(--font-weight-regular) var(--font-size-m) var(--font-text);
  color: var(--color-text-alt);
`;

const Grid = styled.div`
  height: max-content;
  padding: var(--space-sm);
  display: grid;
  grid-template: 1fr 1fr/1fr 1fr;
  gap: var(--gap-m) var(--gap-m);
  place-content: center;
  place-items: center;

  @media (min-width: ${breakpointWidth.tablet}px) {
    grid-template: 1fr / repeat(4, 1fr);
  }
`;

export default function DashboardButtons({ ...props }) {
  const navigate = useNavigate();
  const { user } = useAuth();
  return (
    <Grid>
      <SquareBtn onClick={() => navigate(`/user/${user.id}/produkt`)}>
        <ShoppingBag />
        <SquareTitle>Produkter</SquareTitle>
        <SquareText>Hantera varor</SquareText>
      </SquareBtn>
      <SquareBtn onClick={() => navigate()}>
        <ShoppingBag />
        <SquareTitle>Flöde</SquareTitle>
        <SquareText>Nytt inlägg</SquareText>
      </SquareBtn>
      <SquareBtn onClick={() => navigate(`/user/${user.id}`)}>
        <Home />
        <SquareTitle>Profilsida</SquareTitle>
        <SquareText>Till din profil</SquareText>
      </SquareBtn>
      <SquareBtn onClick={() => navigate(`/user/${user.id}/reko`)}>
        <BookUser />
        <SquareTitle>REKO-ringar</SquareTitle>
        <SquareText>Anslutna ringar</SquareText>
      </SquareBtn>
    </Grid>
  );
}
