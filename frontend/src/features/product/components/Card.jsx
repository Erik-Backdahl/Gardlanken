import styled from "styled-components";

export function Card({
  image,
  title,
  subtitle,
  price,
  priceUnit,
}) {
  return (
    <CardContainer>
      <CardImage src={image} alt={title} />

      <CardContent>
        <Title>{title}</Title>

        <Subtitle>{subtitle}</Subtitle>

        <PriceRow>
          <Price>{price}</Price>

          <PriceUnit>{priceUnit}</PriceUnit>
        </PriceRow>
      </CardContent>
    </CardContainer>
  );
}

export const CardRow = styled.div`
  display: flex;
  gap: 16px;
  padding: 20px;
`;

const CardContainer = styled.div`
  width: 220px;
  background: white;
  border-radius: 16px;
  overflow: hidden;
  border: 1px solid #ddd;
`;

const CardImage = styled.img`
  width: 100%;
  height: 150px;
  object-fit: cover;
`;

const CardContent = styled.div`
  padding: 12px;
`;

const Title = styled.h3`
  margin: 0;
`;

const Subtitle = styled.p`
  margin-top: 4px;
`;

const PriceRow = styled.div`
  display: flex;
  gap: 4px;
  margin-top: 10px;
`;

const Price = styled.span`
  font-size: 24px;
  font-weight: bold;
`;

const PriceUnit = styled.span`
  font-size: 14px;
`;
