import { createContext, useContext, useEffect, useState } from "react";
import { jwtDecode } from "jwt-decode";
import {
  setLoginToken,
  removeLoginToken,
  getLoginToken,
  checkExpiredToken,
} from "@/common/services/localStorage";

const AuthContext = createContext();

/**
 * Provides 2 values for checking user login status.
 * - `isLoggedIn`
 *   - Returns `true` if user is logged in.
 *   - Returns `false` if user is not logged in.
 * - `user`
 *   - Returns an object if user is logged in.
 *   - This object has the following properties.
 *     - `user.id` Returns the current user's Guid.
 * @example
 * // How to use this hook.
 * const {user, isLoggedIn} = useAuth();
 *
 * console.log("Is user logged in? ", isLoggedIn);
 * console.log("User GUID: ", user.id);
 * @see {@linkcode AuthProvider} for each hook definitions.
 */
export function useAuth() {
  return useContext(AuthContext);
}

export function AuthProvider({ children }) {
  const [isLoggedIn, setIsLoggedIn] = useState(false);
  const [user, setUser] = useState(null);

  useEffect(() => {
    const token = getLoginToken();

    if (token) {
      // Logs out if loginToken has expired
      if (!checkExpiredToken(token.token)) {
        setUser({
          id: token.decoded.sub,
        });
        setIsLoggedIn(true);
      } else {
        setUser(null);
        setIsLoggedIn(false);
        removeLoginToken();
      }
    } else {
      setUser(null);
      setIsLoggedIn(false);
    }
  }, []);

  function login(token) {
    console.log("Logging in...");
    setLoginToken(token);
    const decoded = jwtDecode(token);
    setUser({
      id: decoded.sub,
    });
    setIsLoggedIn(true);
  }
  function logout() {
    console.log("Logging out...");
    setUser(null);
    setIsLoggedIn(false);
    removeLoginToken();
  }

  return (
    <AuthContext.Provider value={{ login, logout, isLoggedIn, user }}>
      {children}
    </AuthContext.Provider>
  );
}
