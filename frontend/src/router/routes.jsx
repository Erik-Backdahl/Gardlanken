import { createBrowserRouter, Navigate } from "react-router-dom";
import App from "@/App";
import ProtectedRoutes from "./ProtectedRoutes";

// Import any pages that should be accessible on the client
// Pages can be found in:
//   ./src/common/pages/                   for common generic pages
//   ./src/features/<feature-name>/pages/  for pages specfic to a feature
import PageNotFound from "@/common/pages/PageNotFound";
import PageHome from "@/common/pages/PageHome";
import PageAboutUs from "@/common/pages/PageAboutUs";
import PageUserProfile from "@/features/user/pages/PageUserProfile";
import PageLogin from "@/features/auth/pages/PageLogin";
import PageRegister from "@/features/auth/pages/PageRegister";
import PageTest from "@/common/pages/PageTest";

const routes = createBrowserRouter([
  {
    path: "/",
    element: <App />,
    errorElement: <PageNotFound />,
    children: [
      {
        index: true,
        element: <PageHome />,
      },
      {
        path: "/om-oss",
        element: <PageAboutUs />,
      },
      {
        // WIP: Testing user page routing
        path: "/user",
        element: <ProtectedRoutes />,
        children: [
          {
            index: true,
            path: ":userId",
          },
        ],
      },
    ],
  },
  {
    path: "/auth",
    element: "",
    children: [
      {
        index: true,
        path: "logga-in",
        element: <PageLogin />,
      },
      {
        path: "registrera",
        element: <PageRegister />,
      },
    ],
  },
  {
    path: "test",
    element: <PageTest />,
  }
]);

export default routes;
