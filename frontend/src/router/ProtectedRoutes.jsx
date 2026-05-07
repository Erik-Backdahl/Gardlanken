import { checkLoginToken } from "@/common/services/localStorage";
import { Outlet, Navigate } from "react-router-dom";

/**
 * A route element that stops non-logged in users from accessing user profile page by redirecting them to the login page.
 *
 * Should only be used in `src/router/routes.jsx`
 */
export default function ProtectedRoutes() {
  if (checkLoginToken()) {
    return <Outlet />;
  } else {
    console.log(`Redirected to auth page.`);
    return <Navigate to="/auth/logga-in" replace/>;
  }
}
