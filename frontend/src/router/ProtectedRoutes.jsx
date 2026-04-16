import { Outlet, Navigate } from "react-router-dom";

// This component will be used by ./router.jsx to check the user's login status.
//   If user is logged in, Outlet will open one of the components stored in its
//   'children' property.
//   If user is not, the user will be redirected to the sign in page.
export default function ProtectedRoutes() {

  let auth = { token: false };
  return auth.token ? <Outlet /> : <Navigate to="/logga-in" /> ;
};
