import { createContext, useContext, useEffect, useState } from "react";
import {
  setLoginToken,
  removeLoginToken,
  getLoginToken,
  checkExpiredToken,
} from "@/common/services/localStorage";

const AuthContext = createContext();

export function useAuth() {
  return useContext(AuthContext);
}

export function AuthProvider({ children }) {
  const [isLoggedIn, setIsLoggedIn] = useState(false);

  useEffect(() => {
    const token = getLoginToken();

    if (token) {
      // Logs out if loginToken has expired
      if (!checkExpiredToken(token.token)) {
        setIsLoggedIn(true);
      } else {
        logout();
      }
    } else {
      setIsLoggedIn(false);
    }

    return () => {
      token;
    };
  }, []);

  function login(token) {
    console.log("Logging in...");
    setLoginToken(token);
    setIsLoggedIn(true);
  }
  function logout() {
    console.log("Logging out...");
    removeLoginToken();
    setIsLoggedIn(false);
  }

  return (
    <AuthContext.Provider value={{ login, logout, isLoggedIn }}>{children}</AuthContext.Provider>
  );
}
