import styled from "styled-components";
import { useEffect } from "react";
import { useNavigate } from "react-router-dom";
import {
  AlertCircle,
  Apple,
  ArrowLeft,
  BadgeCheck,
  CirclePile,
  CircleQuestionMark,
  Heart,
  Package,
  Share2,
  ThermometerSnowflake,
  Tractor,
  Truck,
  Weight,
  X,
} from "lucide-react";
import Button from "@/common/components/Button/Button";
import CircleBtn from "@/common/components/Button/CircleButton";
import { Wrapper } from "@/common/components/Wrapper";
import Flex from "@/common/components/Flexbox/Flex";

const ProductDisplay = styled.div`
  font-family: var(--font-text);
`;
const TopGrid = styled.div`
  display: grid;
  grid-template-columns: 1fr 3fr 1fr;
  align-items: center;
  height: 64px;
`;
const ImageWrapper = styled.div`
  text-align: center;
  background-color: var(--text-color-alt);
  ${(props) => (props.$url ? `background-image: var(${props.$url});` : "")};
  margin-block: var(--space-md);
  max-width: 100%;
  height: 300px;
  width: 100%;
  border-radius: var(--border-radius-menu);
  box-shadow: var(--shadow-lg);
`;
const Center = styled.p`
  font: var(--font-weight-bold) var(--font-size-xl) var(--font-title);
  text-align: center;
`;
const Title = styled.h1`
  font: var(--font-weight-bold) var(--font-size-2xl) var(--font-title);
`;
const Price = styled.p`
  font: var(--font-weight-bold) var(--font-size-xl) var(--font-title);
  font-size: 24px;
  min-width: max-content;
`;
const CalloutSection = styled.section`
  display: grid;
  grid-template-columns: 24px 1fr;
  gap: var(--gap-s);

  width: 100%;
  padding: var(--space-md);

  color: var(--color-orange);
  background-color: beige;
  font: var(--font-weight-regular) var(--font-size-m) var(--font-text);
  border: 2px solid var(--color-orange);
  border-radius: var(--border-radius-menu);
  & p {
    color: var(--color-orange);
    word-break: break-word;
  }
`;

function Callout({ $productType }) {
  switch ($productType) {
    case "stocked":
      return (
        <CalloutSection>
          <CirclePile size={20} color={"#ff8800"} />
          <p>
            Stocked; Sint non eius nostrum aut. Doloremque et at ex dolorem sit labore. Assumenda
            repellendus rerum et consequatur enim consequatur est ut. Provident aperiam placeat
            omnis omnis. Eaque praesentium consequatur sint corrupti molestias accusamus qui est.
          </p>
        </CalloutSection>
      );
    case "fresh_critical":
      return (
        <CalloutSection>
          <Apple size={20} color={"#ff8800"} />
          <p>
            fresh_critical; Sint non eius nostrum aut. Doloremque et at ex dolorem sit labore.
            Assumenda repellendus rerum et consequatur enim consequatur est ut. Provident aperiam
            placeat omnis omnis. Eaque praesentium consequatur sint corrupti molestias accusamus qui
            est.
          </p>
        </CalloutSection>
      );
    case "weight_unique":
      return (
        <CalloutSection>
          <Weight size={20} color={"#ff8800"} />
          <p>
            weight_unique; Sint non eius nostrum aut. Doloremque et at ex dolorem sit labore.
            Assumenda repellendus rerum et consequatur enim consequatur est ut. Provident aperiam
            placeat omnis omnis. Eaque praesentium consequatur sint corrupti molestias accusamus qui
            est.
          </p>
        </CalloutSection>
      );
    case "climate_sensitive":
      return (
        <CalloutSection>
          <ThermometerSnowflake size={20} color={"#ff8800"} />
          <p>
            climate_sensitive; Sint non eius nostrum aut. Doloremque et at ex dolorem sit labore.
            Assumenda repellendus rerum et consequatur enim consequatur est ut. Provident aperiam
            placeat omnis omnis. Eaque praesentium consequatur sint corrupti molestias accusamus qui
            est.
          </p>
        </CalloutSection>
      );
    case "variable_supply":
      return (
        <CalloutSection>
          <Package size={20} color={"#ff8800"} />
          <p>
            variable_supply; Sint non eius nostrum aut. Doloremque et at ex dolorem sit labore.
            Assumenda repellendus rerum et consequatur enim consequatur est ut. Provident aperiam
            placeat omnis omnis. Eaque praesentium consequatur sint corrupti molestias accusamus qui
            est.
          </p>
        </CalloutSection>
      );
    default:
      console.error(`Error: ${$productType} is an invalid product type.`);
      return (
        <CalloutSection>
          <CircleQuestionMark size={20} />
          <p>NaN</p>
        </CalloutSection>
      );
  }
}

export default function Product({ $data, ...props }) {
  const navigate = useNavigate();

  // This creates an array of categories
  let arrayCategories = Array.from($data.categories?.map((category) => category).values()).map(
    (category) => category.title,
  );

  return (
    <ProductDisplay>
      <TopGrid>
        <div>
          <CircleBtn $variant={"boring"} onClick={() => navigate(-1)}>
            <ArrowLeft size={20} />
          </CircleBtn>
        </div>
        <Center>{$data.ownerInfo.ownerName}</Center>
        <Flex $direction={"row"} $gap={"s"} $justify={"flex-end"}>
          {/* The share and heart button can be their own components */}
          <CircleBtn $variant={"boring"}>
            <Share2 size={20} />
          </CircleBtn>
          <CircleBtn $variant={"boring"}>
            <Heart size={20} />
          </CircleBtn>
        </Flex>
      </TopGrid>
      <ImageWrapper $url={$data.imagePath}>
        Not Implemented: Product image should be displayed here
      </ImageWrapper>
      <Flex $direction={"col"} $gap={"l"}>
        <Flex.Item $stretch={"width"}>
          <Wrapper $padding={"none"}>
            <Flex
              as={"header"}
              $direction={"row wrap"}
              $justify={"space-between"}
              $align={"center"}
            >
              <Title>{$data.title}</Title>
              <Price>{$data.priceSek} kr</Price>
            </Flex>
            <Flex $direction={"row"} $justify={"flex-start"}>
              <Tractor />
              Lokal producent
            </Flex>
          </Wrapper>
        </Flex.Item>
        <Flex.Item $stretch={"width"}>
          <Flex $direction={"row"} $align={"center"} $justify={"space-between"}>
            <Wrapper $padding={"l"} $corner $background={"#dddddd"}>
              <Flex $direction={"col"}>
                <BadgeCheck />
                GARANTERAT REKO
              </Flex>
            </Wrapper>
            <Wrapper $padding={"l"} $corner $background={"#dddddd"}>
              <Flex $direction={"col"}>
                <AlertCircle />
                HÄMTAS TOR
              </Flex>
            </Wrapper>
            <Wrapper $padding={"l"} $corner $background={"#dddddd"}>
              <Flex $direction={"col"}>
                <Truck />
                DIREKT KÖP
              </Flex>
            </Wrapper>
          </Flex>
        </Flex.Item>
        <Flex.Item $stretch={"width"}>
          <h2>OM VARAN</h2>
          <p>{$data.note}</p>
        </Flex.Item>
        <Flex.Item $stretch={"width"}>
          <Wrapper $stretch $corner $background={"var(--color-tertiary)"} $padding={"m"}>
            <i>
              <h3>Möt bonden</h3>
              "Våra kor betar fritt på ängarna
              <br />
              Mjölkboden Saltas på ditt ärsle asdasfsjakgssd
              <br />
              dsadkhassdhjfajjfhfka"
            </i>
          </Wrapper>
        </Flex.Item>
        <Callout $productType={$data.productType} />
        <Flex.Item $stretch={"width"}>
          <Flex $direction={"row"}>
            <Button>Kvantitet: 1/{$data.quantity}</Button>
            <Button $variant={"primary"}>Köp</Button>
          </Flex>
        </Flex.Item>
      </Flex>
    </ProductDisplay>
  );
}
