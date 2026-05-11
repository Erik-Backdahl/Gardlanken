import { Outlet } from "react-router-dom";
import Header from "@/common/layouts/Header/Header";
import Footer from "@/common/layouts/Footer/Footer";
import { ThemeProvider } from "@/styles/theme/ThemeProvider";
import { LayoutWrapper } from "./common/components/Wrapper";

export default function App() {
  return (
    <>
      <ThemeProvider>
        <Header />
        <main>
          <LayoutWrapper>
            <Outlet />
          </LayoutWrapper>
        </main>
        <Footer />
      </ThemeProvider>
    </>
  );
}
