import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import { getProductsByFilter } from "@/features/product/services/productServices";
import { Wrapper } from "../components/Wrapper";
import { CardGrid } from "@/features/product/components/Card";

export default function PageReko() {
  let {rekoId} = useParams();
  // If 'isLoading' is 'false', it can show a loading bar component.
  const [isLoading, setIsLoading] = useState(true);
  const [products, setProducts] = useState([]);

  // 'useEffect' will run each time user navigates to this page.
  useEffect(() => {
    getProductsByFilter({
      rekoRingId: "627c75f6-d3b6-4c47-8b88-e73b252b6986", //627c75f6-d3b6-4c47-8b88-e73b252b6986
      ownerId: null,
      categories: null,
      minPriceSek: null,
      maxPriceSek: null,
      inStock: null,
      productType: null,
      numberOfProducts: null,
    }).then((results) => {
      setProducts(results);
      setIsLoading(false);
    });
    // Create functions to sort 'products' by categories and then
    // dynamically give them to different <CardGrid />
    //   If there's not products in a category, that <CardGrid /> should be hidden
  }, []);

  return (
    <>
      <title>{rekoId}</title>
      <Wrapper>
        {!isLoading && <CardGrid $big $array={products}></CardGrid>}
      </Wrapper>
    </>
  );
}
