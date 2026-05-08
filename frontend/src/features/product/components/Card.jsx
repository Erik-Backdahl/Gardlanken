import styled from "styled-components";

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
      <CardImage
        src={imagePath}
        alt={title}
      />

      <CardContent>
        <Title>{title}</Title>

        <Price>{priceSek} kr</Price>

        <Category>
          {categories?.join(", ")}
        </Category>

        <Stock>
          {inStock ? "I lager" : "Slut i lager"}
        </Stock>

      </CardContent>
    </CardContainer>
  );
}

//Små kort
export function SmallCard({
    title,
    imagePath,
    priceSek,
    categories,
    ...props
  }) {

  return (
    <SmallCardContainer {...props}>

      <SmallImage
        src={imagePath}
        alt={title}
      />

      <SmallContent>

        <SmallTitle>
          {title}
        </SmallTitle>

        <SmallCategory>
          {categories?.join(", ")}
        </SmallCategory>

        <SmallPrice>
          {priceSek} kr
        </SmallPrice>

      </SmallContent>
    </SmallCardContainer>
  );
}

// Grid
export const CardRow = styled.div`
  display: grid;
  grid-template-columns: repeat(
    auto-fit,
    minmax(220px, 1fr)
  );
  gap: 16px;
  padding: 20px;
  min-width: 300px;
  overflow-x: scroll;

  @media (max-width: 768px) {
    grid-template-columns: repeat(
      2,
      160px
    );
    justify-content: start;
  }
`;

// Stora cards styling
const CardContainer = styled.div`
  width: 100%;
  background: white;
  border-radius: 16px;
  overflow: hidden;
  border: 1px solid #ddd;
  @media (max-width: 768px) {
    width: 160px;
  }
`;

const CardImage = styled.img`
  width: 100%;
  height: 150px;
  object-fit: cover;
  @media (max-width: 768px) {
    height: 110px;
  }
`;

const CardContent = styled.div`
  padding: 12px;
`;

const Title = styled.h3`
  margin: 0;
  font-size: 20px;
`;

const Price = styled.p`
  font-size: 24px;
  font-weight: bold;
  margin-top: 8px;
`;

const Category = styled.p`
  font-size: 14px;
  color: gray;
  margin-top: 6px;
`;

const Stock = styled.p`
  font-size: 14px;
  margin-top: 8px;
`;


// Små cards styling

const SmallCardContainer = styled.div`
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
