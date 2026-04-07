import { createBrowserRouter } from "react-router-dom";

import App from "@/App";

// Import any pages that should be accessible on the client
// Pages can be found in:
//   ./src/common/pages/                   for common generic pages
//   ./src/features/<feature-name>/pages/  for pages specfic to a feature
import PageNotFound from "@/common/pages/PageNotFound";
import PageHome from "@/common/pages/PageHome";
import PageAboutUs from "@/common/pages/PageAboutUs";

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
        path: "about-us",
        element: <PageAboutUs />,
      },
      {
        // WIP: Testing user page routing
        path: "user",
        element: "",
        children: [
          {
            path: "user/:userId",
            element: "",
          },
        ],
      },
    ],
  },
]);

export default routes;
