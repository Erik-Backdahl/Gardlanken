import { Navigate, Outlet } from "react-router-dom";
import { useAuth } from "@/features/auth/hooks/useAuth";

/**
 * A route element that stops logged in users from accessing login/register pages by redirecting them to the user profile page.
 *
 * Should only be used in `src/router/routes.jsx`
 */
export default function AuthGuard() {
  const { isLoggedIn } = useAuth();

  if (!isLoggedIn) {
    return <Outlet />;
  } else {
    console.log(`Redirected to user page.`);
    return <Navigate to="/user/dashboard" replace />;
  }
}
