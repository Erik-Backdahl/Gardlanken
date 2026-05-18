import styled from "styled-components";
import { breakpointWidth } from "@/common/types/breakpoints";
import Flex from "@/common/components/Flexbox/Flex";
import Avatar from "../components/Avatar";
import DashboardButtons from "../components/DashboardButtons";

const Info = styled.div`
  width: 100%;
  height: max-content;
  padding: var(--space-lg);
  background: #f0e5dc;
  /* background: var(--color-surface-alt); */
  border: var(--border-default);
  border-radius: var(--border-radius-card);
  display: flex;
  flex-flow: row nowrap;
  justify-content: space-around;
  align-items: center;
  gap: var(--gap-m);
`;
const InfoNumb = styled.div`
  font: var(--font-weight-medium) var(--font-size-xl) var(--font-title);
  color: var(--color-primary);
`;
const InfoText = styled.div`
  font: var(--font-weight-regular) var(--font-size-m) var(--font-title);
  color: var(--color-primary);
`;

const FlexAvatar = styled.div`
  width: calc(100vw - var(--space-xl));

  display: flex;
  gap: var(--gap-s);
  flex-flow: column nowrap;
  justify-content: center;
  align-items: center;

  @media (min-width: ${breakpointWidth.tablet}px) {
  }
`;

/**
 *
 * @param {*} props
 * @param {Object} props.data Dashboard
 * @returns
 */
export function DashboardProducer({ data, children, ...props }) {
  return (
    <>
      <Flex $direction={"col"} $stretch={"width"} $gap={"m"}>
        <Flex $direction={"col"} $stretch={"width"} $gap={"s"}>
          <FlexAvatar>
            <Avatar {...props} />
            <h1>{data.displayName}</h1>
            <Info>
              <Flex $direction={"col"} $gap={"s"}>
                <InfoNumb>{data.followersCount}</InfoNumb>
                <InfoText>Följare</InfoText>
              </Flex>
              <Flex $direction={"col"} $gap={"s"}>
                <InfoNumb>{data.producerProducts ? data.producerProducts.length : 0}</InfoNumb>
                <InfoText>Produkter</InfoText>
              </Flex>
            </Info>
          </FlexAvatar>
        </Flex>
        <DashboardButtons />
      </Flex>
    </>
  );
}
