import { checkLoginToken } from "@/common/services/localStorage";
import { createContext, useContext, useEffect } from "react";
import { useState } from "react";

export const AuthContext = createContext();

export function AuthProvider({ children }) {
  const [isLoggedIn, setIsLoggedIn] = useState(false);
  const [user, setUser] = useState(null);

  (useEffect(() => {
    if (user) {
      setIsLoggedIn(true);
      console.debug(
        `User login info set to AuthProvider.\nIs logged in: ${isLoggedIn}\nUser info: ${user}`,
      );
    } else {
      setIsLoggedIn(false);
      console.debug(
        `No loginInfo in AuthProvider.\nIs logged in: ${isLoggedIn}\nUser info: ${user}`,
      );
    }
  }),
    [user]); // useEffect runs everytime 'user' is affected by 'setUser'.

  return <AuthContext.Provider value={{ user, setUser }}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  return useContext(AuthContext);
}
