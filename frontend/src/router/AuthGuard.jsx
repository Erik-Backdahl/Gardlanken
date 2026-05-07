import { checkLoginToken } from "@/common/services/localStorage";
import { Navigate, Outlet } from "react-router-dom";

/**
 * A route element that stops logged in users from accessing login/register pages by redirecting them to the user profile page.
 *
 * Should only be used in `src/router/routes.jsx`
 */
export default function AuthGuard() {
  if (checkLoginToken()) {
    console.log(`Redirected to user page.`);
    return <Navigate to="/user/:userid" replace/>;
  } else {
    return <Outlet />;
  }
}
