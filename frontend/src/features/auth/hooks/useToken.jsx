import { useContext, useState } from "react";
import { AuthContext, useAuth } from "./useAuth";
import { getLoginToken } from "@/common/services/localStorage";

export function useToken() {
  const { user, setUser } = useAuth();

  function addToken() {
    let obj = getLoginToken();

    let user = {
      subjectId: JSON.stringify(obj.decoded.sub),
      expireDate: JSON.stringify(obj.decoded.exp),
    };

    console.debug(
      `Subject Id:${obj.decoded.sub}\nExpiration time\nMilliseconds: ${obj.decoded.exp}\nLocal UTC format: ${new Date(obj.decoded.exp).toString()}`,
    );
    setUser(user);
    console.log(user);
  }

  return { addToken };
}
