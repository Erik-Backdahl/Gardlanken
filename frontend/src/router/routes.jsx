import { createBrowserRouter, Navigate } from "react-router-dom";
import App from "@/App";
import ProtectedRoutes from "./ProtectedRoutes";
import AuthGuard from "./AuthGuard";

// Import any pages that should be accessible on the client
// Pages can be found in:
//   ./src/common/pages/                   for common generic pages
//   ./src/features/<feature-name>/pages/  for pages specfic to a feature
import Page from "@/common/pages";
import PageUser from "@/features/user/pages";
import PageRegister from "@/features/auth/pages/PageRegister";
import PageAuth from "@/features/auth/pages/PageAuth";
import PageRedirect from "@/features/auth/pages/PageRedirect";
import PageProduct from "@/features/product/pages/PageProduct";
import PageOauthCallback from "@/features/auth/pages/PageOauthCallback";
import PageCheckout from "@/features/checkout/pages/PageCheckout";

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
        path: "/search-reko-ring",
        element: <Page.RekoSearch />
      },
      {
        path: "/produkt/:productId",
        element: <PageProduct />,
      },
      {
        path: "/hitta/reko",
        children: [
          {
            path: ":rekoId",
            element: <Page.Reko />,
          },
        ],
      },
      {
        path: "/producent/:producerId",
        element: <Page.Producer />,
      },
      {
        path: "/varukorg",
        element: <ProtectedRoutes />,
        children: [
          {
            index: true,
            element: <PageCheckout />,
          }],
      },
      {
        path: "/user",
        element: <ProtectedRoutes />,
        children: [
          {
            path: ":userId",
            element: <PageUser.Profile />,
            children: [
              {
                path: "reko",
              },
              {
                path: "produkt",
              },
            ],
          },
          {
            path: "dashboard",
            element: <PageUser.Dashboard />,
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
            path: "registrera",
            element: <PageRegister />,
          },
          {
            path: "redirect",
            element: <PageRedirect url={"/google"} />,
          },
        ],
      },
      {
        path: "/oauth/callback",
        element: <PageOauthCallback />,
      }
    ],
  },
  {
    path: "/test",
    element: <Page.Test />,
  },
]);

export default routes;
