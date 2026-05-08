import styled from "styled-components";
import { Wrapper } from "@/common/components/Wrapper";
import Flex from "@/common/components/Flexbox/Flex";
import { Outlet, useParams } from "react-router-dom";
import Product from "../components/Product";

export default function PageProduct() {
  let params = useParams();
  return (
    <>
      <title>Produkt</title>
      <Wrapper as={"article"} $background={"var(--color-text-alt)"}>
        <h1>{params.productId}</h1>
        <Flex $direction={"col"} $gap={"m"}>
          <Flex.Item $stretch={"width"}>
            <Product />
          </Flex.Item>
        </Flex>
      </Wrapper>
      <Wrapper $padding={"2xl"}></Wrapper>
    </>
  );
}
