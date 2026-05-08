import { use, useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import { getProductsByFilter } from "@/features/product/services/productServices";
import { Wrapper } from "../components/Wrapper";
import List from "../components/List/List";
import { CardRow, Card } from "@/features/product/components/Card";

export default function PageReko() {
  let params = useParams();
  // isLoading can be used to show a loading bar.
  const [isLoading, setIsLoading] = useState(true);
  const [products, setProducts] = useState();

  useEffect(() => {
    setProducts(
      getProductsByFilter({
        rekoRingId: "627c75f6-d3b6-4c47-8b88-e73b252b6986",
        ownerId: null,
        categories: null,
        minPriceSek: null,
        maxPriceSek: null,
        inStock: null,
        productType: null,
        numberOfProducts: null,
      }),
    );
  }, []);

  return (
    <>
      <Wrapper>
        <CardRow>
          <Card></Card>
          <Card></Card>
        </CardRow>
        <List>
          {[
            <button>Kort1</button>,
            <button>Kort2</button>,
            <button>Kort3</button>,
            <button>Kort4</button>,
          ]}
        </List>
      </Wrapper>
    </>
  );
}
