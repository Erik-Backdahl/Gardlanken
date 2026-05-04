import { Outlet } from "react-router-dom";
import "./App.css";
import Header from "@/common/layouts/Header/Header";
import Footer from "@/common/layouts/Footer/Footer";
import { ThemeProvider } from "@/styles/theme/ThemeProvider";

export default function App() {
  return (
    <>
      <ThemeProvider>
        <Header />
        <main>
          <Outlet />
        </main>
        <Footer />
      </ThemeProvider>
    </>
  );
}
