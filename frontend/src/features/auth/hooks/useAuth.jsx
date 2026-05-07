import { checkLoginToken } from "@/common/services/localStorage";
import { createContext, useContext, useEffect } from "react";
import { useState } from "react";


export const AuthContext = createContext();

export function AuthProvider({ children }) {
  const [isLoggedIn, setIsLoggedIn] = useState(false);
  const [userId, setUserId] = useState(null);

  useEffect(() => {
    if (checkLoginToken()) {
      setIsLoggedIn(true);
      setUserId(getUserId()); // pull from localStorage however you store it
    } else {
      setIsLoggedIn(false);
      setUserId(null);
    }
  }, []);

  return (
    <AuthContext.Provider value={{ isLoggedIn, userId }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  return useContext(AuthContext);
}