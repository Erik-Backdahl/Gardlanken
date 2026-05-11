import styled from "styled-components";
import { Outlet, useParams } from "react-router-dom";
import { useEffect, useState } from "react";
import Flex from "@/common/components/Flexbox/Flex";
import Product from "../components/Product";
import { Wrapper } from "@/common/components/Wrapper";
import { getProductById } from "../services/productServices";

export default function PageProduct() {
  let { productId } = useParams();

  const [isLoading, setIsLoading] = useState(true);
  const [product, setProduct] = useState({
    productGuid: "Placeholder Guid",
    title: "Placeholder Product",
    ownerInfo: {
      ownerGuid: "Placeholder Guid",
      pathToProfilePicture: null,
      ownerName: "Placeholder Name",
    },
    imagePath: null,
    note: "Lorem ipsum doset",
    priceSek: 0.0,
    productType: "Placeholder Type",
    categories: [
      {
        Id: 0,
        title: "Placeholder Category",
      },
    ],
    inStock: false,
    quantity: 0,
  });

  useEffect(() => {
    console.debug(`Fetching product id: ${productId}`);
    getProductById(productId).then((result) => {
      setProduct({
        ...product,
        productGuid: result.productGuid,
        title: result.title,
        ownerInfo: result.ownerInfo,
        imagePath: result.imagePath,
        note: result.note,
        priceSek: result.priceSek,
        productType: result.productType,
        categories: result.categories,
        inStock: result.inStock,
        quantity: result.quantity,
      });
      setIsLoading(false);
      // console.debug(result);
    });
  }, [productId]);

  return (
    <>
      <title>{`Produkt | ${productId}`}</title>
      <Wrapper as={"article"} $background={"var(--color-text-alt)"}>
        {!isLoading && <Product $data={product} />}
      </Wrapper>
      <Wrapper $padding={"2xl"}></Wrapper>
    </>
  );
}
