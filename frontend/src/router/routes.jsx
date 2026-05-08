import { createBrowserRouter, Navigate } from "react-router-dom";
import App from "@/App";
import ProtectedRoutes from "./ProtectedRoutes";
import AuthGuard from "./AuthGuard";
import Product, { serverLoader } from "@/features/product/components/Product";

// Import any pages that should be accessible on the client
// Pages can be found in:
//   ./src/common/pages/                   for common generic pages
//   ./src/features/<feature-name>/pages/  for pages specfic to a feature
import Page from "@/common/pages";
import PageLogin from "@/features/auth/pages/PageLogin";
import PageRegister from "@/features/auth/pages/PageRegister";
import PageAuth from "@/features/auth/pages/PageAuth";
import PageRedirect from "@/features/auth/pages/PageRedirect";
import PageProduct from "@/features/product/pages/PageProduct";
import {
  getProductById,
} from "@/features/product/services/productServices";

const routes = createBrowserRouter([
  {
    path: "/",
    element: <App />,
    errorElement: <Page.NotFound />,
    children: [
      {
        index: true,
        element: <Page.Home />,
      },
      {
        path: "/om-oss",
        element: <Page.AboutUs />,
      },
      {
        path: "/search",
        element: <Page.Search />,
        children: [{}],
      },
      {
        path: "/produkt/:productId",
        loader: async () => {
          return getProductById("18b984f1-ae78-4a4b-939c-bdc0e19b1da6");
        },
        element: <PageProduct />,
      },
      {
        path: "/reko/:rekoId",
        element: <Page.Reko />,
      },
      {
        path: "/producent/:producerId",
        element: <Page.Producer />,
      },
      {
        // WIP: Testing user page routing
        path: "/user",
        element: <ProtectedRoutes />,
        children: [
          {
            path: true,
            path: ":userId",
          },
        ],
      },
      {
        path: "/auth",
        element: <AuthGuard />,
        children: [
          {
            index: true,
            element: <PageAuth />,
          },
          {
            path: "logga-in",
            element: <PageLogin />,
          },
          {
            path: "registrera",
            element: <PageRegister />,
          },
          {
            path: "redirect",
            element: <PageRedirect url={"/google"} />,
          },
        ],
      },
    ],
  },
  {
    path: "/test",
    element: <Page.Test />,
  },
]);

export default routes;
