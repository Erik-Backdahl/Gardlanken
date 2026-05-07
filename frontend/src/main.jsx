// main.jsx is the entry point

import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import { RouterProvider } from "react-router-dom";
import { AuthProvider } from "./features/auth/hooks/useAuth";
import routes from "./router/routes";
import GlobalStyle from "./styles/GlobalStyles";

// <RouterProvider/> checks if the webaddress matches a path from
// the routes.jsx file
//   If not - shows .src/common/pages/PageNotFound as a failsafe
createRoot(document.getElementById("root")).render(
  <StrictMode>
    <AuthProvider>
      <GlobalStyle />
      <RouterProvider router={routes} />
    </AuthProvider>
  </StrictMode>,
);
