import { useState } from "react";
import { Outlet } from "react-router-dom";
import "./App.css";
import Header from "@/common/layouts/Header/Header";
import Footer from "@/common/layouts/Footer/Footer";

export default function App() {
  return (
    <>
      <Header />
      <main>
        <Outlet />
      </main>
      <Footer/>
    </>
  );
}
