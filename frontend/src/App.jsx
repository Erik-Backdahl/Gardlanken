import { useState } from "react";
import { Outlet } from "react-router-dom";
import reactLogo from "@/assets/images/hero.png";
import Header from "@/common/layouts/Header/Header";

export default function App() {
  return (
    <>
      <img src={reactLogo} width="100px" height="100px" />
      <Header />
      <main>
        <Outlet />
      </main>
    </>
  );
}
