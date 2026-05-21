import { Outlet, useLocation } from "react-router-dom";
import Header from "@/common/layouts/Header/Header";
import Footer from "@/common/layouts/Footer/Footer";
import { ThemeProvider } from "@/styles/theme/ThemeProvider";
import { LayoutWrapper } from "./common/components/Wrapper";

export default function App() {
  const { pathname } = useLocation();
  const isAuthRoute = pathname.startsWith("/auth");

  return (
    <>
      <ThemeProvider>
        <Header />
        <main>
          <LayoutWrapper>
            <Outlet />
          </LayoutWrapper>
        </main>
        {!isAuthRoute && <Footer />}
      </ThemeProvider>
    </>
  );
}
