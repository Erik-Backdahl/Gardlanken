import { useState } from "react";
import { Outlet } from "react-router-dom";
import "./App.css";
import GlobalStyle from "./styles/GlobalStyles";
import Header from "@/common/layouts/Header/Header";
import Footer from "@/common/layouts/Footer/Footer";

export default function App() {
  return (
    <>
      <GlobalStyle />
      <Header />
      <main>
        <Outlet />
      </main>
      <Footer/>
    </>
  );
}
