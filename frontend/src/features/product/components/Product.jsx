import styled from "styled-components";
import {
  AlertCircle,
  ArrowLeft,
  BadgeCheck,
  Heart,
  Share2,
  ThermometerSnowflake,
  Tractor,
  Truck,
  X,
} from "lucide-react";
import { useNavigate } from "react-router-dom";
import { getProductById } from "../services/productServices";
import Button from "@/common/components/Button/Button";
import CircleBtn from "@/common/components/Button/CircleButton";
import { Wrapper } from "@/common/components/Wrapper";
import Flex from "@/common/components/Flexbox/Flex";

const TopGrid = styled.div`
  display: grid;
  grid-template-columns: 1fr 3fr 1fr;
  align-items: center;
  height: 64px;
`;
const Display = styled.div`
  text-align: center;
  background-color: var(--text-color-alt);
  margin-block: var(--space-md);
  max-width: 100%;
  height: 600px;
  width: 100%;
  border-radius: var(--border-radius-menu);
  box-shadow: var(--shadow-lg);
`;
const Center = styled.p`
  font-size: var(--font-size-2xl);
  font-weight: var(--font-weight-bold);
  text-align: center;
`;
const Price = styled.p`
  font-size: 24px;
  min-width: max-content;
`;
const Callout = styled.section`
  display: grid;
  grid-template-columns: 24px 1fr;
  gap: var(--gap-s);

  width: 100%;
  padding: var(--space-md);

  color: var(--color-orange);
  background-color: beige;
  border: 2px solid var(--color-orange);
  border-radius: var(--border-radius-menu);
  & p {
    color: var(--color-orange);
    word-break: break-word;
  }
`;

/**
 *
 * @param {*} param0
 */
export async function serverLoader(productId) {
  const product = await getProductById(productId);
  if (product === null) return;

  console.log(product);
  return product;
}

export default function Product({ loaderData }) {
  const navigate = useNavigate();

  let {
    productGuid,
    title,
    ownerInfo,
    imagePath,
    note,
    priceSek,
    productType,
    categories,
    inStock,
    quantity,
  } = loaderData;

  return (
    <>
      <TopGrid>
        <div>
          <CircleBtn $variant={"boring"} onClick={() => navigate("/produkt")}>
            <X size={20} />
          </CircleBtn>
        </div>
        <Center>Mjölkboden</Center>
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
      <Display>Not Implemented: Product image should be displayed here</Display>
      <Flex $direction={"col"} $gap={"l"}>
        <Flex.Item $stretch={"width"}>
          <Wrapper $padding={"none"}>
            <Flex
              as={"header"}
              $direction={"row wrap"}
              $justify={"space-between"}
              $align={"center"}
            >
              <h1>Gårdssmör</h1>
              <Price>48 kr</Price>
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
        <Flex.Item stretch={"width"}>
          <h2>OM VARAN</h2>
          <p>Gammaldags kärnat smör med flingsalt från gårdens egna kor.</p>
        </Flex.Item>
        <Flex.Item $stretch={"width"}>
          <Wrapper $stretch $corner $background={"var(--color-tertiary)"} $padding={"m"}>
            <i>
              <h4>Möt bonden</h4>
              "Våra kor betar fritt på ängarna
              <br />
              Mjölkboden Saltas på ditt ärsle asdasfsjakgssd
              <br />
              dsadkhassdhjfajjfhfka"
            </i>
          </Wrapper>
        </Flex.Item>
        <Callout>
          <ThermometerSnowflake size={20} color={"#ff8800"} />
          <p>
            Sint non eius nostrum aut. Doloremque et at ex dolorem sit labore. Assumenda repellendus
            rerum et consequatur enim consequatur est ut. Provident aperiam placeat omnis omnis.
            Eaque praesentium consequatur sint corrupti molestias accusamus qui est.
          </p>
        </Callout>
        <Flex.Item $stretch={"width"}>
          <Flex $direction={"row"}>
            <Button>1</Button>
            <Button $variant={"primary"}>Köp</Button>
          </Flex>
        </Flex.Item>
      </Flex>
    </>
  );
}
