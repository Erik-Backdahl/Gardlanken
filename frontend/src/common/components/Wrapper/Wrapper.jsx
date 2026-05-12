

import React from "react";
import styled from "styled-components";

const Wrap = styled.div`
  --color-cream: #fffde6;
  --color-card: #f5f5f5;
  --color-event-date: #7d927b;
  --color-order-button: #f6d1bc;

  --color-fruit: #8CC6E8;
  --color-bread: #E8D2A8;
  --color-milk: #F3E9A6;
  --color-meat: #F29AA0;
  --color-potato: #8cd78a;
  --color-eggs: #a8b2d7;
  --color-honey: #B6D7A8;
  --color-mushroom: #d7c0a8;
  --color-jam: #d7a8cf;

  --color-producer-card: #baad9f;

  min-height: ${(props) =>
    props.$minHeight || (props.$stretch ? "100%" : "initial")};

  min-width: ${(props) =>
    props.$minWidth || (props.$stretch ? "100%" : "initial")};

  background: ${(props) => props.$background || "transparent"};

  color: ${(props) =>
    props.$color || "inherit"};
  min-height: ${(props) =>
    props.$minHeight || (props.$stretch ? "100%" : "initial")};
  min-width: ${(props) =>
    props.$minWidth || (props.$stretch ? "100%" : "initial")};

  background: ${(props) => props.$background || "transparent"};
  color: ${(props) =>
  props.$color || "inherit"};

  border-radius: ${(props) =>
    (props.$radius === "s" && "8px") ||
    (props.$radius === "m" && "16px") ||
    (props.$radius === "l" && "999px") ||
    (props.$radius === "xl" && "24px") ||
    "0"};

  border: ${(props) =>
    props.$border || "none"};

  clip-path: ${(props) =>
    props.$clipPath || "none"};

  width: ${(props) =>
    props.$width || "auto"};
  max-width: ${(props) =>
  props.$maxWidth || "none"};
  height: ${(props) =>
    props.$height || "auto"};
  max-height: ${(props) =>
    props.$maxHeight || "none"};
  position: ${(props) =>
    props.$position || "static"};
  top: ${(props) =>
    props.$top || "auto"};
left: ${(props) =>
  props.$leftPos || "auto"};

right: ${(props) =>
  props.$rightPos || "auto"};

transform: ${(props) =>
  props.$transform || "none"};

 will-change: ${(props) => props.$willChange};
 backface-visibility: ${(props) => props.$backfaceVisibility};


z-index: ${(props) =>
  props.$zIndex || "auto"};
  display: ${(props) =>
    props.$display || (props.$flex ? "flex" : "block")};
  flex-direction: ${(props) =>
    props.$direction || "row"};

  justify-content: ${(props) =>
    props.$justify || "initial"};
  align-items: ${(props) =>
    props.$align || "initial"};
  gap: ${(props) =>
    props.$gap || "0"};
  flex-wrap: ${(props) =>
    props.$wrap || "nowrap"};
  flex-shrink: ${(props) =>
    props.$flexShrink || "1"};
  flex-basis: ${(props) =>
    props.$flexBasis || "auto"};
 flex: ${(props) =>
    props.$flexValue || "initial"};
    overflow-x: ${(props) =>
    props.$overflowX || "visible"};
  overflow-y: ${(props) =>
    props.$overflowY || "visible"};
  -webkit-overflow-scrolling: ${(props) =>
    props.$webkitScroll || "auto"};
  overscroll-behavior-inline: ${(props) =>
    props.$overscrollInline || "auto"};
  scroll-snap-type: ${(props) =>
    props.$snap || "none"};
  scroll-snap-align: ${(props) =>
    props.$snapAlign || "none"};
  scroll-snap-type: ${(props) =>
    props.$snap || "none"};
  scroll-snap-align: ${(props) =>
    props.$snapAlign || "none"};
    scrollbar-width: none;
    &::-webkit-scrollbar {
    display: none;
    }
    text-align: ${(props) =>
    props.$textAlign || "initial"};
  cursor: ${(props) =>
    props.$cursor || "default"};
  font-size: ${(props) =>
    props.$fontSize || "inherit"};
  font-weight: ${(props) =>
    props.$fontWeight || "inherit"};

  margin: ${(props) =>
    (props.$margin === undefined && "0") ||
    (props.$margin === "xs" && "var(--space-xs)") ||
    (props.$margin === "s" && "var(--space-sm)") ||
    (props.$margin === "m" && "var(--space-md)") ||
    (props.$margin === "l" && "var(--space-lg)") ||
    (props.$margin === "xl" && "var(--space-xl)") ||
     props.$margin};

  margin-bottom: ${(props) =>
    props.$marginBottom || "0"};

    margin-top: ${(props) =>
    props.$marginTop || "0"};

  padding: ${(props) =>
    (props.$padding === "xs" && "4px") ||
    (props.$padding === "s" && "8px") ||
    ((props.$padding === "m" ||
      props.$padding === undefined) &&
      "16px") ||
    (props.$padding === "sm" && "20px") ||
    (props.$padding === "l" && "24px") ||
    (props.$padding === "xl" && "32px") ||
    (props.$padding === "2xl" && "64px") ||
    props.$padding};

  @media (max-width: 768px) {
    flex-direction: ${(props) =>
      props.$mobileDirection ||
      props.$direction ||
    "row"};
    flex-basis: ${(props) =>
      props.$mobileFlexBasis ||
      props.$flexBasis ||
    "auto"};

    gap: ${(props) =>
      props.$mobileGap ||
      props.$gap ||
      "0"};

    width: ${(props) =>
      props.$mobileWidth ||
      props.$width ||
      "auto"};

    min-width: ${(props) =>
      props.$mobileMinWidth ||
      props.$minWidth ||
      (props.$stretch ? "100%" : "initial")};

    max-width: ${(props) =>
      props.$mobileMaxWidth ||
      props.$maxWidth ||
      "none"};

    height: ${(props) =>
      props.$mobileHeight ||
      props.$height ||
      "auto"};

    min-height: ${(props) =>
      props.$mobileMinHeight ||
      props.$minHeight ||
      (props.$stretch ? "100%" : "initial")};

    margin: ${(props) =>
      props.$mobileMargin ||
      ((props.$margin === undefined && "0") ||
      (props.$margin === "xs" && "var(--space-xs)") ||
      (props.$margin === "s" && "var(--space-sm)") ||
      (props.$margin === "m" && "var(--space-md)") ||
      (props.$margin === "l" && "var(--space-lg)") ||
      (props.$margin === "xl" && "var(--space-xl)") ||
      props.$margin)};

    padding: ${(props) =>
      props.$mobilePadding ||
      ((props.$padding === "xs" && "4px") ||
      (props.$padding === "s" && "8px") ||
      ((props.$padding === "m" ||
        props.$padding === undefined) &&
        "16px") ||
      (props.$padding === "sm" && "20px") ||
      (props.$padding === "l" && "24px") ||
      (props.$padding === "xl" && "32px") ||
      (props.$padding === "2xl" && "64px") ||
      props.$padding)};

    clip-path: ${(props) =>
      props.$mobileClipPath ||
      props.$clipPath ||
      "none"};

    font-size: ${(props) =>
      props.$mobileFontSize ||
      props.$fontSize ||
      "inherit"};
  }
`;

/**
 * Basic parent component that provides margin, padding and background for its {@linkcode children} components.
 *
 * @param {*} $background Set this component's background color or image. If none is set, background is `transparent`.
 * @example <Wrapper $background={"transparent"}></Wrapper>
 * @param {*} $margin Sets margin size.
 * @param {*} $padding Sets padding size. The values are:
 * @example
 * <Wrapper $padding={"xs"}></Wrapper>
 * <Wrapper $padding={"s"}></Wrapper>
 * <Wrapper $padding={"m"}></Wrapper>
 * <Wrapper $padding={"l"}></Wrapper>
 * <Wrapper $padding={"xl"}></Wrapper>
 * <Wrapper $padding={"2xl"}></Wrapper>
 * @param {*} $stretch If set, this component will fill up available space in parent component.
 * @param {*} as Changes this component to a different HTML element (polymorphism). By default, {@linkcode Wrapper} is a div.
 * @example
 * // This example transforms the Wrapper into a section.
 * <Wrapper as={"section"}></Wrapper>
 * @param {*} className Set this component's HTML class.
 * @param {*} id Set this component's HTML id.
 * @param {*} children Child components between the {@linkcode Wrapper} tags.
 */
export const Wrapper = React.forwardRef(({
  $background,
  $margin,
  $padding,
  $stretch,
  $radius,
  $left,
  $width,
  $maxWidth,
  $height,

  $position,
  $top,
  $leftPos,
  $rightPos,
  $transform,
  $willChange,
  $backfaceVisibility,
  $zIndex,

  $flex,
  $direction,
  $justify,
  $align,
  $overflowX,
  $snapAlign,
  $snap,
  $textAlign,
  $gap,
  $wrap,
  $marginBottom,
  $marginTop,
  $color,
  $border,
  $clipPath,
  $cursor,
  $fontSize,
  $fontWeight,
  $mobileDirection,

  as,
  className,
  id,
  children,
  ...props
}, ref) => {
  return (
    <Wrap
      ref={ref}
      $background={$background}
      $margin={$margin}
      $padding={$padding}
      $stretch={$stretch}
      $radius={$radius}
      $left={$left}
      $width={$width}
      $maxWidth={$maxWidth}
      $height={$height}
      $position={$position}
      $top={$top}
      $leftPos={$leftPos}
      $rightPos={$rightPos}
      $transform={$transform}
      $willChange={$willChange}
      $backfaceVisibility={$backfaceVisibility}
      $zIndex={$zIndex}

      $flex={$flex}
      $direction={$direction}
      $justify={$justify}
      $align={$align}
      $textAlign={$textAlign}
      $overflowX={$overflowX}
      $snapAlign={$snapAlign}
      $snap={$snap}
      $mobileDirection={$mobileDirection}
      $gap={$gap}
      $wrap={$wrap}
      $marginBottom={$marginBottom}
      $marginTop={$marginTop}
      $color={$color}
      $border={$border}
      $clipPath={$clipPath}
      $cursor={$cursor}
      $fontSize={$fontSize}
      $fontWeight={$fontWeight}

      as={as}
      className={className}
      id={id}
      {...props}
    >
      {children}
    </Wrap>
  );
});
export default Wrapper;
