import styled from "styled-components";
import { breakpointWidth } from "@/common/types/breakpoints";
import { NavLink } from "react-router-dom";

// Stora kort
export function Card({
  productGuid,
  title,
  ownerGuid,
  imagePath,
  priceSek,
  categories,
  inStock,
  ...props
}) {
  return (
    <CardContainer {...props}>
      <CardImgWrapper>
        <CardImage src={imagePath} alt={title} />
      </CardImgWrapper>

      <CardContent>
        <Title>{title}</Title>

        <Price>{priceSek} kr</Price>
        <Producer>{ownerGuid}</Producer>
        <Category>{categories.join(", ")}</Category>

        <Stock>{inStock ? "I lager" : "Slut i lager"}</Stock>
      </CardContent>
    </CardContainer>
  );
}

//Små kort
export function SmallCard({ title, imagePath, priceSek, ...props }) {
  return (
    <SmallCardContainer {...props}>
      <SmallImage src={imagePath} alt={title} />

      <SmallContent>
        <SmallTitle>{title}</SmallTitle>
        <SmallPrice>{priceSek} kr</SmallPrice>
      </SmallContent>
    </SmallCardContainer>
  );
}

export function CardGrid({ $array, $big, ...props }) {
  if ($array.length <= 0 || $array === undefined || !$array) {
    console.warn("Error: $array is empty.");
    return <CardGridError>Inga produkter hittades &#128531;</CardGridError>;
  }
  let cards = $array.map((obj) => {
    // This creates an array of categories
    let arrayCategories = Array.from(obj.categories?.map((category) => category).values()).map(
      (category) => category.title,
    );
    // console.debug(arrayCategories);
    // console.debug(obj.productGuid);

    let linkProduct = `/produkt/${obj.productGuid}`;
    if ($big) {
      return (
        <CardLink to={linkProduct} key={obj.productGuid}>
          <Card
            imagePath={obj.imagePath}
            ownerGuid={obj.ownerGuid}
            title={obj.title}
            categories={arrayCategories}
            inStock={obj.inStock}
            priceSek={obj.priceSek}
            {...props}
          ></Card>
        </CardLink>
      );
    } else {
      return (
        <CardLink to={linkProduct} key={obj.productGuid}>
          <SmallCard
            title={obj.title}
            imagePath={obj.imagePath}
            priceSek={obj.priceSek}
            {...props}
          ></SmallCard>
        </CardLink>
      );
    }
  });
  return <CardRow>{cards}</CardRow>;
}

// Grid
const CardRow = styled.section`
  display: grid;
  grid-template-columns: repeat(3, 200px);
  gap: var(--gap-m);
  justify-content: start;

  min-width: ${breakpointWidth.mobilePortrait}px;
  padding: var(--space-xs);
  padding-bottom: var(--space-md);
  overflow-x: scroll;

  @media (min-width: ${breakpointWidth.tablet}px) {
    grid-template-columns: repeat(auto-fill, 200px);
    justify-content: center;
  }
`;

const CardGridError = styled.p`
  font-size: var(--font-size-2xl);
  width: 100%;
  padding-top: var(--space-md);
  display: flex;
  flex-flow: column nowrap;
  justify-content: flex-start;
  align-items: center;
`;

const CardLink = styled(NavLink)`
  color: var(--color-text);
  text-decoration: none;
  border-radius: var(--border-radius-card);

  &:hover {
    outline: 2px solid var(--color-blue);
  }
`;

// Stora cards styling
const CardContainer = styled.article`
  width: 200px;
  height: 240px;
  background: white;
  border-radius: var(--border-radius-card);
  overflow: hidden;
  border: 1px solid #ddd;
  box-shadow: var(--shadow-sm);
`;

const CardImgWrapper = styled.div`
  width: 100%;
  height: 60%;
  background: var(--color-accent);
`;

const CardImage = styled.img`
  width: 100%;
  height: 100%;
  object-fit: cover;
`;

const CardContent = styled.div`
  padding: var(--space-sm);
  height: 40%;
  width: 100%;
  display: grid;
  place-content: stretch space-between;
  place-items: stretch stretch;
  gap: var(--gap-s);
  grid-template-columns: auto auto;
  grid-template-areas:
    "title price"
    "producer producer"
    "category in-stock";
`;

const Title = styled.h1`
  grid-area: title;
  word-break: break-all;
  font: var(--font-weight-bold) var(--font-size-m) var(--font-title);
`;

const Price = styled.p`
  grid-area: price;
  place-self: start end;
  font: var(--font-weight-bold) var(--font-size-m) var(--font-text);
  text-align: right;
`;

const Producer = styled.h2`
  grid-area: producer;
  font: var(--font-weight-light) var(--font-size-s) var(--font-text);
  color: grey;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
`;

const Category = styled.p`
  grid-area: category;
  font: var(--font-weight-regular) var(--font-size-s) var(--font-text);
  color: gray;
`;

const Stock = styled.p`
  grid-area: in-stock;
  font: var(--font-weight-regular) var(--font-size-s) var(--font-text);
  text-align: right;
`;

// Små cards styling
const SmallCardContainer = styled.article`
  display: flex;
  flex-direction: column;
  width: 120px;
`;

const SmallImage = styled.img`
  width: 100%;
  height: 120px;
  object-fit: cover;
  border-radius: 16px;
`;

const SmallContent = styled.div`
  margin-top: 8px;
`;

const SmallTitle = styled.h4`
  margin: 0;
  font-size: 14px;
`;

const SmallCategory = styled.p`
  margin-top: 4px;
  font-size: 12px;
  color: gray;
`;

const SmallPrice = styled.p`
  margin-top: 4px;
  font-size: 14px;
  font-weight: bold;
`;
