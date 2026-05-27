import styled from "styled-components";
import { useEffect, useState } from "react";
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
  color:
  var(--color-primary-dark);
  margin: 0;
`;
const Price = styled.p`
  font: var(--font-weight-bold) var(--font-size-2xl) var(--font-title);
  color:
  var(--color-primary);
  margin: 0;
  min-width: max-content;
`;
const ProducerRow = styled.div`
  margin-top: var(--space-xs);
`;
const ProducerTitle = styled.h3`
margin-bottom:
var(--space-sm);
color:
var(--color-white);
font:
var(--font-weight-bold)
var(--font-size-l)
var(--font-title);
`;

const ProducerText = styled.p`
color:
var(--color-white);
margin:0;
`;

const InfoCard = styled(Wrapper)`
border:
1px solid
var(--color-black-transparent-25);
border-radius:
20px;
box-shadow:
var(--shadow-sm);
background:
var(--color-surface-alt);
padding:
var(--space-md);
`;

const CalloutSection = styled.section`
  display: grid;
  grid-template-columns: 24px 1fr;
  gap: var(--gap-s);

  width: 100%;
  padding: var(--space-md);

  color: var(--color-orange);
  background-color:
  var(--color-surface-alt);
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
          <CirclePile size={20} color={"var(--color-orange)"} />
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
          <Apple size={20} color={"var(--color-orange)"} />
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
          <Weight size={20} color={"var(--color-orange)"} />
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
          <ThermometerSnowflake size={20} color={"var(--color-orange)"} />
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
          <Package size={20} color={"var(--color-orange)"} />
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
  const [quantity, setQuantity] = useState(1);
  const [showProducerInfo, setShowProducerInfo] = useState(true);
  function increaseQuantity() {

  if(quantity < ($data.quantity || 1)){
    setQuantity(quantity + 1);
  }
}
function decreaseQuantity() {
  if(quantity > 1){
    setQuantity(quantity - 1);
  }
}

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
        <Center>{$data.ownerInfo?.ownerName}</Center>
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
              <Price>{$data.priceSek} KR</Price>
            </Flex>
            <ProducerRow>
            <Flex $direction={"row"} $justify={"flex-start"} $align={"center"} $gap={"s"}>
              <Tractor />
              {$data.ownerInfo?.ownerName}
            </Flex>
            </ProducerRow>
          </Wrapper>
        </Flex.Item>
        <Flex.Item $stretch={"width"}>
          <Flex $direction={"row"} $align={"stretch"} $justify={"space-between"} $gap={"s"}>
           <InfoCard>
            <Flex $direction={"col"}>
            <BadgeCheck />
            GARANTERAT REKO
            </Flex>
            </InfoCard>
            <InfoCard>
            <Flex $direction={"col"}>
            <AlertCircle />
            HÄMTAS TOR
            </Flex>
            </InfoCard>
            <InfoCard>
            <Flex $direction={"col"}>
            <Truck />
            DIREKT KÖP
            </Flex>
            </InfoCard>
          </Flex>
        </Flex.Item>
        <Flex.Item $stretch={"width"}>

        <h2
        style={{
        color:
        "var(--color-primary-muted)",
        fontFamily:
        "var(--font-title)",
        fontWeight:
        "var(--font-weight-bold)"
        }}
        >
        OM VARAN
        </h2>
        <p>
        {$data.note}
        </p>
        </Flex.Item>
                <Flex.Item $stretch={"width"}>
                <Wrapper
        $stretch
        $background={"var(--color-primary-muted)"}
        style={{
        borderRadius:"24px",
        overflow:"hidden",
        boxShadow:"var(--shadow-sm)"
        }}
        >
        <Flex

$direction={"row"}

$justify={"space-between"}

$align={"center"}

style={{

padding:"20px",

cursor:"pointer"

}}

onClick={() =>
setShowProducerInfo(
!showProducerInfo
)
}
>

        <ProducerTitle>
        Om {$data.ownerInfo?.ownerName}
        </ProducerTitle>
        <span
        style={{
        fontSize:"24px",
        color:
        "var(--color-white)"
        }}
        >
        {showProducerInfo ? "▲" : "▼"}
        </span>
        </Flex>
        {showProducerInfo && (
        <>
        <hr
        style={{
        margin:0,
        borderColor:
        "rgba(255,255,255,0.4)"
        }}
        />
        <ProducerText
        style={{
        padding:"20px"
        }}
        >
        {$data.ownerInfo?.introText}
        </ProducerText>
        </>
        )}
        </Wrapper>
        </Flex.Item>
        <Callout $productType={$data.productType} />
        <Flex.Item $stretch={"width"}>
        <Flex
          $direction={"row"}
          $gap={"s"}
    >
      <Wrapper
      $background={"var(--color-surface-alt)"}

      style={{

      border:
      "1px solid var(--color-black-transparent-25)",

      borderRadius:
      "16px",

      boxShadow:
      "var(--shadow-sm)",

      padding:
      "6px 10px"

      }}
      >
     <Flex
 $direction={"row"}
 $align={"center"}
 $gap={"m"}
>

<Button
 onClick={decreaseQuantity}
 $variant={"tertiary"}

 style={{

padding:0,

minWidth:"auto"

}}

>

-

</Button>

<span
style={{

font:
"var(--font-weight-bold) var(--font-size-l) var(--font-text)",

color:
"var(--color-primary-dark)",

minWidth:"28px",

textAlign:"center"

}}
>
{quantity}
</span>
<Button
 onClick={increaseQuantity}
 $variant={"tertiary"}
 style={{
padding:0,
minWidth:"auto"
}}
>
+
</Button>
</Flex>
      </Wrapper>
   <Button
    $variant={"primary"}
    style={{
    minHeight:"60px",
    minWidth:"170px",
    borderRadius:"16px"
  }}
  >
  KÖP · {$data.priceSek} KR
     </Button>
    </Flex>
  </Flex.Item>
        </Flex>
      </ProductDisplay>
    );
  }
