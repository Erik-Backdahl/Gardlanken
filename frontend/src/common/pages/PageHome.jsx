import Container from "@/common/layouts/Container/Container";
import Image from "@/common/components/Image/Image";
import SearchBar from "../components/SearchBar/SearchBar";
import Hero from "../components/Hero/Hero";
import { Wrapper } from "../components/Wrapper";

export default function PageHome() {
  return (
    <>
      <title>Hem</title>
      <Hero $background={"center / cover no-repeat url(src/assets/images/hero1.jpg)"}>
        <Wrapper $background={"var(--color-tertiary)"}>
          <h1>Hitta ditt nästa REKO-ring</h1>
          <SearchBar placeholder="Välj kommun" onSearch={(text) => console.log(text)} />
        </Wrapper>
      </Hero>
      <Container align="center">
        <h2>Hur funkar det</h2>
        <Container align="left" padding="xl">
          <ul>
            <li>
              Lorem, ipsum dolor sit amet consectetur adipisicing elit. Est, doloremque, aliquid,
              explicabo ad placeat odit qui cumque praesentium saepe quasi odio nostrum! Odio
              eveniet, pariatur quod ab totam necessitatibus blanditiis!
            </li>
            <li>
              Lorem ipsum dolor, sit amet consectetur adipisicing elit. Ullam consequatur ea
              obcaecati quaerat totam eos dicta quia voluptas eius nobis. Illum, labore! Nihil illo
              voluptate incidunt, animi voluptas sint itaque!
            </li>
          </ul>
        </Container>
      </Container>
    </>
  );
}
