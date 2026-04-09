import styled from "styled-components";

export default function Icon({size,scr,alt}) {

  return(
    <>
      <img
        width={size}
        height={size}
        scr={scr}
        alt={alt}
      />
    </>
  )
}
