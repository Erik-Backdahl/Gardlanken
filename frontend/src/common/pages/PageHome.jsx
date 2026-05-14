import SearchBar from "../components/SearchBar/SearchBar";
import Hero from "../components/Hero/Hero";
import { Wrapper } from "../components/Wrapper";
import { useRef, useState } from "react";
import { ChevronLeft, ChevronRight } from "lucide-react";
import { getNearbyRekoRings } from "../services/rekoRingService"; 

export default function PageHome() {

  const [rekoRing, setRekoRing] = useState();
  const [loading, setLoading] = useState(true);
  const [amount, setAmount] = useState(10);
const productsScrollRef = useRef(null);
const producersScrollRef = useRef(null);

const isDown = useRef(false);
const startX = useRef(0);
const scrollLeft = useRef(0);

const slideLeft = (ref) => {
if (!ref.current) return;

ref.current.scrollBy({
  left: -(ref.current.offsetWidth * 0.8),
  behavior: "smooth",
});
};

const slideRight = (ref) => {
if (!ref.current) return;

ref.current.scrollBy({
  left: ref.current.offsetWidth * 0.8,
  behavior: "smooth",
});
};

const handleMouseDown = (e, ref) => {
isDown.current = true;

ref.current.style.cursor = "grabbing";

startX.current = e.pageX - ref.current.offsetLeft;
scrollLeft.current = ref.current.scrollLeft;
};

const handleMouseLeave = (ref) => {
isDown.current = false;
ref.current.style.cursor = "grab";
};

const handleMouseUp = (ref) => {
isDown.current = false;
ref.current.style.cursor = "grab";
};

const handleMouseMove = (e, ref) => {
if (!isDown.current) return;

if (!ref.current) return;

e.preventDefault();

const x = e.pageX - ref.current.offsetLeft;
const walk = (x - startX.current) * 1.5;

ref.current.scrollLeft = scrollLeft.current - walk;
};
return (

<Wrapper
  $width={"100%"}
  $maxWidth={"100%"}
  $overflowX={"hidden"}
  $background={"var(--color-primary)"}
>
  <title>Hem</title>
  <Hero
    $background={
      "center / cover no-repeat url(src/assets/images/hero1.jpg)"
    }
  >
    <Wrapper
      $background={"var(--color-tertiary)"}
      $width={"min(640px, calc(100% - 32px))"}
      $padding={"32px"}
      $mobilePadding={"24px 16px"}
      $textAlign={"center"}
    >
    <Wrapper
        as={"h1"}
        $marginBottom={"24px"}
        $textAlign={"center"}
        $fontSize={"clamp(1.5rem, 7vw, 3.25rem)"}
        style={{
          lineHeight: "1.05",
          overflowWrap: "break-word",
        }}
      >
        Hitta ditt nästa REKO-ring
   </Wrapper>

      <Wrapper
        $width={"min(420px, 100%)"}
        $maxWidth={"100%"}
        $margin={"0 auto"}
      >
        <SearchBar
          placeholder="Välj kommun"
          onSearch={(text) => console.log(text)}
          variant={"event"}
        />
          </Wrapper>
    </Wrapper>
    </Hero>

 <Wrapper
  as={"section"}
  $padding={"0"}
  $margin={"0"}
  $background={"var(--color-primary)"}
>

    <Wrapper
      as={"img"}
      src={"src/assets/images/HurFunkarDet.png"}
      alt={"Hur funkar det"}
      $width={"100%"}
      $maxWidth={"none"}
      $height={"auto"}
      $display={"block"}
    />
   </Wrapper>

  <Wrapper
    as={"section"}
    $background={"var(--color-primary)"}
    $padding={"0"}
  >
    <Wrapper
      $background={"var(--color-cream)"}
      $padding={"140px 64px 64px 64px"}
      $mobilePadding={"96px 20px 32px 20px"}
      $clipPath="
        polygon(
          0 0,
          100% 56px,
          100% 100%,
          0 100%)"
      $textAlign={"center"}
    >
      <Wrapper
        $maxWidth={"760px"}
        $mobileWidth={"100%"}
        $margin={"0 auto"}
        $textAlign={"center"}
      >
        <h2>Kommande utlämningar</h2>

        <Wrapper
          $flex={true}
          $justify={"center"}
          $padding={"m"}
          $mobilePadding={"16px 0"}
        >
        <Wrapper
          $width={"min(420px, 100%)"}
          $maxWidth={"100%"}
          $margin={"0 auto"}
        >
        <SearchBar
            placeholder="Välj kommun"
            onSearch={(text) => console.log(text)}
            variant={"event"}
          />
          <SearchBar
             placeholder="Välj kommun"
             onSearch={async (text) => {
                try {
                   setLoading(true);

                   const data = await getNearbyRekoRings(text, amount);

                   setRekoRings(data);
                   } catch (error) {
                     console.error(error);
                   } finally {
                     setLoading(false);
                   }
                }}
             />
          <select value={amount} onChange={(e) => setAmount(Number(e.target.value))}>
            <option value={5}>5</option>
            <option value={10}>10</option>
            <option value={20}>20</option>
          </select>
        </Wrapper>
      </Wrapper>

        <Wrapper
          $width={"100%"}
          $maxWidth={"760px"}
          $margin={"32px auto"}
          $flex={true}
          $direction={"column"}
          $gap={"16px"}
        >
          <Wrapper
            $background={"var(--color-card)"}
            $radius={"m"}
            $padding={"16px"}
            $marginBottom={"16px"}
            $flex={true}
            $justify={"space-between"}
            $align={"center"}
            $gap={"16px"}
            $mobileDirection={"row"}
          >
            <Wrapper
              $background={"var(--color-event-date)"}
              $radius={"s"}
              $padding={"12px 8px"}
              $width={"72px"}
              $textAlign={"center"}
              style={{ flexShrink: 0 }}
            >
              <p>1 maj</p>
              <p>19:00-20:00</p>
            </Wrapper>

            <Wrapper style={{ flex: 1, minWidth: 0}}>
              <h3>REKO Globen</h3>
              <p>Stockholm</p>
            </Wrapper>

            <Wrapper
              as={"button"}
              $background={"var(--color-order-button)"}
              $border={"none"}
              $radius={"l"}
              $padding={"8px 12px"}
              $fontSize={"12px"}
              $cursor={"pointer"}
              style={{
                flexShrink: 0,
                minWidth: "fit-content",
                padding: "8px",
              }}
            >
              <p>Beställ</p>
            </Wrapper>
          </Wrapper>

          <Wrapper
            $padding={"sm"}
            $maxWidth={"500px"}
            $margin={"0 auto"}
            $textAlign={"center"}
          >
            <p>
              Se alla kommande utlämningar, events och marknader i vår
              kalender.
            </p>
          </Wrapper>

          <Wrapper
            $flex={true}
            $justify={"center"}
            $padding={"m"}
          >
            <Wrapper
              as={"button"}
              $background={"var(--color-primary)"}
              $color={"var(--color-white)"}
              $border={"none"}
              $radius={"l"}
              $padding={"m"}
              $cursor={"pointer"}
              $fontSize={"16px"}
              $fontWeight={"600"}
              $width={"260px"}
              $mobileWidth={"100%"}
              $textAlign={"center"}
            >
              Kalender
            </Wrapper>
          </Wrapper>
        </Wrapper>
      </Wrapper>
    </Wrapper>
  </Wrapper>

  <Wrapper
    as={"section"}
    $background={"var(--color-cream)"}
    $padding={"0"}
    $mobilePadding={"0"}
  >
    <Wrapper
      $background={"var(--color-primary)"}
      $padding={"96px 64px 64px 64px"}
      $mobilePadding={"72px 20px 32px 20px"}
      $transform={"translateZ(0)"}
      $willChange={"transform"}
      $backfaceVisibility={"hidden"}
      $clipPath="
        polygon(
          0 0,
          50% 56px,
          100% 0,
          100% 100%,
          0 100%
        )"
    >
      <Wrapper
        $maxWidth={"520px"}
        $mobileWidth={"100%"}
        $margin={"0 auto"}
        $textAlign={"center"}
      >
        <h2>Varor</h2>
        <p>
          Det säljs mängder av olika varor på marknader och genom REKO-ringar över hela landet. Gemensamt för alla är att dom produceras lokalt och säljs direkt via producenten.
        </p>
        <Wrapper $padding={"l"}>
          <p>
            Genom att handla lokalt bidrar du till ett levande lokalsamhälle och får samtidigt tillgång till färska råvaror och hantverksprodukter.
          </p>
        </Wrapper>
      </Wrapper>

      <Wrapper
        $position={"relative"}
        $flex={true}
        $align={"center"}
        $justify={"center"}
        $gap={"16px"}
        $overflowX={"hidden"}
        $width={"100%"}
        $maxWidth={"100%"}
      >
        <Wrapper
          as={"button"}
          onClick={() => slideLeft(productsScrollRef)}
          $position={"absolute"}
          $leftPos={"4px"}
          $top={"50%"}
          $transform={"translateY(-50%)"}
          $zIndex={"10"}
          $width={"40px"}
          $height={"40px"}
          $radius={"l"}
          $background={"rgba(255,255,255,0.2)"}
          $border={"none"}
          $flex={true}
          $justify={"center"}
          $align={"center"}
          $cursor={"pointer"}
        >
          <ChevronLeft size={32} color="white" />
        </Wrapper>

        <Wrapper
          ref={productsScrollRef}
          $willChange={"scroll-position"}
          onMouseDown={(e) => handleMouseDown(e, productsScrollRef)}
          onMouseLeave={() => handleMouseLeave(productsScrollRef)}
          onMouseUp={() => handleMouseUp(productsScrollRef)}
          onMouseMove={(e) => handleMouseMove(e, productsScrollRef)}
          style={{ cursor: "grab" }}
          $flex={true}
          $gap={"20px"}
          $wrap={"nowrap"}
          $overflowY={"hidden"}
          $webkitScroll={"touch"}
          $overscrollInline={"contain"}
          $snap={"x proximity"}
          $maxWidth={"760px"}
          $mobileWidth={"100%"}
          $margin={"0 auto"}
          $padding={"24px 40px"}
          $mobilePadding={"24px 48px"}
        >
          <Wrapper
            $background={"var(--color-fruit)"}
            $padding={"m"}
            $radius={"m"}
            $textAlign={"center"}
            $width={"180px"}
            $mobileWidth={"160px"}
          >
            <Wrapper
              $background={"var(--color-white)"}
              $radius={"l"}
              $width={"120px"}
              $height={"120px"}
              $marginBottom={"12px"}
            ></Wrapper>
            <p>Frukt</p>
          </Wrapper>

          <Wrapper
            $background={" var(--color-bread)"}
            $padding={"m"}
            $radius={"m"}
            $textAlign={"center"}
            $width={"180px"}
            $mobileWidth={"160px"}
          >
            <Wrapper
              $background={"var(--color-white)"}
              $radius={"l"}
              $width={"120px"}
              $height={"120px"}
              $marginBottom={"12px"}
            ></Wrapper>
            <p>Bröd</p>
          </Wrapper>

          <Wrapper
            $background={" var(--color-milk)"}
            $padding={"m"}
            $radius={"m"}
            $textAlign={"center"}
            $width={"180px"}
            $mobileWidth={"160px"}
          >
            <Wrapper
              $background={"var(--color-white)"}
              $radius={"l"}
              $width={"120px"}
              $height={"120px"}
              $marginBottom={"12px"}
            ></Wrapper>
            <p>Mjölk</p>
          </Wrapper>

          <Wrapper
            $background={"var(--color-meat)"}
            $padding={"m"}
            $radius={"m"}
            $textAlign={"center"}
            $width={"180px"}
            $mobileWidth={"160px"}
          >
            <Wrapper
              $background={"var(--color-white)"}
              $radius={"l"}
              $width={"120px"}
              $height={"120px"}
              $marginBottom={"12px"}
            ></Wrapper>
            <p>Chark</p>
          </Wrapper>

          <Wrapper
            $background={"var(--color-potato)"}
            $padding={"m"}
            $radius={"m"}
            $textAlign={"center"}
            $width={"180px"}
            $mobileWidth={"160px"}
          >
            <Wrapper
              $background={"var(--color-white)"}
              $radius={"l"}
              $width={"120px"}
              $height={"120px"}
              $marginBottom={"12px"}
            ></Wrapper>
            <p>Potatis</p>
          </Wrapper>

          <Wrapper
            $background={"var(--color-eggs)"}
            $padding={"m"}
            $radius={"m"}
            $textAlign={"center"}
            $width={"180px"}
            $mobileWidth={"160px"}
          >
            <Wrapper
              $background={"var(--color-white)"}
              $radius={"l"}
              $width={"120px"}
              $height={"120px"}
              $marginBottom={"12px"}
            ></Wrapper>
            <p>Ägg</p>
          </Wrapper>

          <Wrapper
            $background={"var(--color-honey)"}
            $padding={"m"}
            $radius={"m"}
            $textAlign={"center"}
            $width={"180px"}
            $mobileWidth={"160px"}
          >
            <Wrapper
              $background={"var(--color-white)"}
              $radius={"l"}
              $width={"120px"}
              $height={"120px"}
              $marginBottom={"12px"}
            ></Wrapper>
            <p>Honung</p>
          </Wrapper>

          <Wrapper
            $background={"var(--color-mushroom)"}
            $padding={"m"}
            $radius={"m"}
            $textAlign={"center"}
            $width={"180px"}
            $mobileWidth={"160px"}
          >
            <Wrapper
              $background={"var(--color-white)"}
              $radius={"l"}
              $width={"120px"}
              $height={"120px"}
              $marginBottom={"12px"}
            ></Wrapper>
            <p>Svamp</p>
          </Wrapper>

          <Wrapper
            $background={"var(--color-jam)"}
            $padding={"m"}
            $radius={"m"}
            $textAlign={"center"}
            $width={"180px"}
            $mobileWidth={"160px"}
          >
            <Wrapper
              $background={"var(--color-white)"}
              $radius={"l"}
              $width={"120px"}
              $height={"120px"}
              $marginBottom={"12px"}
            ></Wrapper>
            <p>Sylt</p>
          </Wrapper>
        </Wrapper>

        <Wrapper
          as={"button"}
          onClick={() => slideRight(productsScrollRef)}
          $position={"absolute"}
          $rightPos={"4px"}
          $top={"50%"}
          $transform={"translateY(-50%)"}
          $zIndex={"10"}
          $width={"40px"}
          $height={"40px"}
          $radius={"l"}
          $background={"rgba(255,255,255,0.2)"}
          $border={"none"}
          $flex={true}
          $justify={"center"}
          $align={"center"}
          $cursor={"pointer"}
        >
          <ChevronRight size={32} color="white" />
        </Wrapper>
      </Wrapper>

      <Wrapper
        $flex={true}
        $justify={"center"}
        $padding={"xl"}
      >
        <Wrapper
          as={"button"}
          $background={"var(--color-secondary)"}
          $color={"var(--color-white)"}
          $border={"none"}
          $radius={"l"}
          $padding={"m"}
          $cursor={"pointer"}
          $fontWeight={"600"}
          $width={"260px"}
          $mobileWidth={"100%"}
          $textAlign={"center"}
        >
          Se alla varor
        </Wrapper>
      </Wrapper>
    </Wrapper>
  </Wrapper>

  <Wrapper
    as={"section"}
    $background={"var(--color-primary)"}
    $margin={"-80px 0 0 0"}
    $mobileMargin={"0"}
    $padding={"0"}
  >
    <Wrapper
      $background={"var(--color-cream)"}
      $padding={"140px 64px 64px 64px"}
      $mobilePadding={"96px 20px 32px 20px"}
      $transform={"translateZ(0)"}
      $willChange={"transform"}
      $backfaceVisibility={"hidden"}
      $clipPath="
        polygon(
          0 80px,
          50% 0,
          100% 80px,
          100% 100%,
          0 100%
        )"
    >
      <Wrapper
        $maxWidth={"520px"}
        $mobileWidth={"100%"}
        $margin={"0 auto"}
        $textAlign={"center"}
      >
        <h2>Våra Producenter</h2>
        <Wrapper $padding={"l"}>
          <p>
            Våra producenter finns över hela Sverige och producerar alla möjliga typer av varor. Klicka på producenten för att se vad som säljs och när.
          </p>
        </Wrapper>
      </Wrapper>

      <Wrapper
        $position={"relative"}
        $flex={true}
        $align={"center"}
        $justify={"center"}
        $gap={"16px"}
        $overflowX={"hidden"}
        $width={"100%"}
        $maxWidth={"100%"}
      >
        <Wrapper
          as={"button"}
          onClick={() => slideLeft(producersScrollRef)}
          $position={"absolute"}
          $leftPos={"4px"}
          $top={"50%"}
          $transform={"translateY(-50%)"}
          $zIndex={"10"}
          $width={"40px"}
          $height={"40px"}
          $radius={"l"}
          $background={"rgba(59, 58, 58, 0.2)"}
          $border={"none"}
          $flex={true}
          $justify={"center"}
          $align={"center"}
          $cursor={"pointer"}
        >
          <ChevronLeft size={32} color="white" />
        </Wrapper>

        <Wrapper
          ref={producersScrollRef}
          $willChange={"scroll-position"}
          onMouseDown={(e) => handleMouseDown(e, producersScrollRef)}
          onMouseLeave={() => handleMouseLeave(producersScrollRef)}
          onMouseUp={() => handleMouseUp(producersScrollRef)}
          onMouseMove={(e) => handleMouseMove(e, producersScrollRef)}
          style={{ cursor: "grab" }}
          $flex={true}
          $gap={"20px"}
          $wrap={"nowrap"}
          $overflowX={"auto"}
          $overflowY={"hidden"}
          $maxWidth={"760px"}
          $mobileWidth={"100%"}
          $margin={"0 auto"}
          $padding={"24px 40px"}
          $mobilePadding={"24px 48px"}
        >
          <Wrapper
            $background={"var(--color-fruit)"}
            $padding={"m"}
            $radius={"m"}
            $textAlign={"center"}
            $width={"180px"}
            $mobileWidth={"220px"}
          >
            <p>Frukt</p>
            <Wrapper
              $marginTop={"12px"}
              $background={"var(--color-white)"}
              $radius={"l"}
              $width={"120px"}
              $height={"120px"}
              $marginBottom={"12px"}
            ></Wrapper>
            <p>Frukt</p>
          </Wrapper>

          <Wrapper
            $background={" var(--color-bread)"}
            $padding={"m"}
            $radius={"m"}
            $textAlign={"center"}
            $width={"180px"}
            $mobileWidth={"220px"}
          >
            <p>Bröd</p>
            <Wrapper
              $marginTop={"12px"}
              $background={"var(--color-white)"}
              $radius={"l"}
              $width={"120px"}
              $height={"120px"}
              $marginBottom={"12px"}
            ></Wrapper>
            <p>Bröd</p>
          </Wrapper>

          <Wrapper
            $background={" var(--color-milk)"}
            $padding={"m"}
            $radius={"m"}
            $textAlign={"center"}
            $width={"180px"}
            $mobileWidth={"220px"}
          >
            <p>Mjölk</p>
            <Wrapper
              $marginTop={"12px"}
              $background={"var(--color-white)"}
              $radius={"l"}
              $width={"120px"}
              $height={"120px"}
              $marginBottom={"12px"}
            ></Wrapper>
            <p>Mjölk</p>
          </Wrapper>

          <Wrapper
            $background={"var(--color-meat)"}
            $padding={"m"}
            $radius={"m"}
            $textAlign={"center"}
            $width={"180px"}
            $mobileWidth={"220px"}
          >
            <p>Chark</p>
            <Wrapper
              $marginTop={"12px"}
              $background={"var(--color-white)"}
              $radius={"l"}
              $width={"120px"}
              $height={"120px"}
              $marginBottom={"12px"}
            ></Wrapper>
            <p>Chark</p>
          </Wrapper>

          <Wrapper
            $background={"var(--color-potato)"}
            $padding={"m"}
            $radius={"m"}
            $textAlign={"center"}
            $width={"180px"}
            $mobileWidth={"220px"}
          >
            <p>Potatis</p>
            <Wrapper
              $marginTop={"12px"}
              $background={"var(--color-white)"}
              $radius={"l"}
              $width={"120px"}
              $height={"120px"}
              $marginBottom={"12px"}
            ></Wrapper>
            <p>Potatis</p>
          </Wrapper>

          <Wrapper
            $background={"var(--color-eggs)"}
            $padding={"m"}
            $radius={"m"}
            $textAlign={"center"}
            $width={"180px"}
            $mobileWidth={"220px"}
          >
            <p>Ägg</p>
            <Wrapper
              $marginTop={"12px"}
              $background={"var(--color-white)"}
              $radius={"l"}
              $width={"120px"}
              $height={"120px"}
              $marginBottom={"12px"}
            ></Wrapper>
            <p>Ägg</p>
          </Wrapper>

          <Wrapper
            $background={"var(--color-honey)"}
            $padding={"m"}
            $radius={"m"}
            $textAlign={"center"}
            $width={"180px"}
            $mobileWidth={"220px"}
          >
            <p>Honung</p>
            <Wrapper
              $marginTop={"12px"}
              $background={"var(--color-white)"}
              $radius={"l"}
              $width={"120px"}
              $height={"120px"}
              $marginBottom={"12px"}
            ></Wrapper>
            <p>Honung</p>
          </Wrapper>

          <Wrapper
            $background={"var(--color-mushroom)"}
            $padding={"m"}
            $radius={"m"}
            $textAlign={"center"}
            $width={"180px"}
            $mobileWidth={"220px"}
          >
            <p>Svamp</p>
            <Wrapper
              $marginTop={"12px"}
              $background={"var(--color-white)"}
              $radius={"l"}
              $width={"120px"}
              $height={"120px"}
              $marginBottom={"12px"}
            ></Wrapper>
            <p>Svamp</p>
          </Wrapper>

          <Wrapper
            $background={"var(--color-jam)"}
            $padding={"m"}
            $radius={"m"}
            $textAlign={"center"}
            $width={"180px"}
            $mobileWidth={"220px"}
          >
            <p>Sylt</p>
            <Wrapper
              $marginTop={"12px"}
              $background={"var(--color-white)"}
              $radius={"l"}
              $width={"120px"}
              $height={"120px"}
              $marginBottom={"12px"}
            ></Wrapper>
            <p>Sylt</p>
          </Wrapper>
        </Wrapper>

        <Wrapper
          as={"button"}
          onClick={() => slideRight(producersScrollRef)}
          $position={"absolute"}
          $rightPos={"4px"}
          $top={"50%"}
          $transform={"translateY(-50%)"}
          $zIndex={"10"}
          $width={"40px"}
          $height={"40px"}
          $radius={"l"}
          $background={"rgba(59, 58, 58, 0.2)"}
          $border={"none"}
          $flex={true}
          $justify={"center"}
          $align={"center"}
          $cursor={"pointer"}
        >
          <ChevronRight size={32} color="white" />
        </Wrapper>
      </Wrapper>

      <Wrapper
        $flex={true}
        $justify={"center"}
        $direction={"column"}
        $align={"center"}
        $padding={"xl"}
      >
        <Wrapper
          as={"button"}
          $background={"var(--color-secondary)"}
          $color={"var(--color-white)"}
          $border={"none"}
          $radius={"l"}
          $padding={"m"}
          $cursor={"pointer"}
          $fontWeight={"600"}
          $width={"260px"}
          $mobileWidth={"100%"}
          $textAlign={"center"}
        >
          Se alla våra producenter
        </Wrapper>

        <Wrapper $padding={"sm"}></Wrapper>

        <Wrapper
          $background={"var(--color-producer-card)"}
          $width={"100%"}
          $maxWidth={"500px"}
          $radius={"xl"}
          $margin={"xl"}
          $mobileMargin={"24px 0"}
          $padding={"l"}
          $mobilePadding={"24px 16px"}
          $textAlign={"center"}
        >
          <h2>Vill du bli producent?</h2>
          <Wrapper $padding={"l"} $mobilePadding={"16px 0"}>
            <p>
            Börja med att Skapa ett konto och fyll sedan i producentformuläret. När anmälan är godkänt kan du sälja via REKO-ringar.
            </p>
          </Wrapper>

          <Wrapper
            $flex={true}
            $justify={"center"}
          >
            <Wrapper
              as={"button"}
              $background={"var(--color-secondary)"}
              $color={"var(--color-white)"}
              $border={"none"}
              $radius={"l"}
              $padding={"m"}
              $cursor={"pointer"}
              $fontWeight={"600"}
              $width={"260px"}
              $mobileWidth={"100%"}
              $textAlign={"center"}
            >
              Läs mer här!
            </Wrapper>
          </Wrapper>
        </Wrapper>

        <Wrapper $padding={"sm"}></Wrapper>
         </Wrapper>
    </Wrapper>
  </Wrapper>
</Wrapper>
);
}
