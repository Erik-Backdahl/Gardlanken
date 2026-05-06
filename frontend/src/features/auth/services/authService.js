import { BASE_URL, PATH_NEW_USER, PATH_LOGIN } from "@/common/types/endpointUrl";
import { setLoginToken } from "@/common/services/localStorage";
import { getLoginToken } from "@/common/services/localStorage";
/**
 * Sends API request to backend server to register new users.
 * @param {string} email Email address to register.
 * @param {string} pwd Password to register.
 * @return `True` if successfully registered. Otherwise, returns `false`.
 * @async
 */
export async function registerNewUser(email, pwd) {
  return await fetch(`${BASE_URL}${PATH_NEW_USER}`, {
    method: "POST",
    credentials: "include",
    headers: {
      Accept: "application/json",
      "Content-Type": "application/json",
    },
    body: JSON.stringify({
      email: email,
      password: pwd,
    }),
  })
    .then(async (response) => {
      console.debug(`HTTP ${response.status} ${response.statusText}`);
      if (response.status === 409) {
        return await response.json().then((data) => {
          throw new Error(`Error:\n${JSON.stringify(data)}`);
        });
      } else if (!response.ok) {
        await response.json().then((data) => {
          throw new Error(`Error:\n${JSON.stringify(data)}`);
        });
      }
      console.log(response);  
      return await response.json();
    })
    .then((data) => {
      let loginSuccess = setLoginToken(data.token);
      if (!loginSuccess) {
        throw new Error(`Unable to login.`);
      }
      getLoginToken() 
      return true;
    })
    .catch((error) => {
      console.error(error.message);
      return false;
    });
}

/**
 * Sends HTTP request to backend server. If both `email` and `pwd` matches an id in the database, user will be logged in.
 * @param {string} email The email address to search for in the server database.
 * @param {string} pwd The password to search for in the server database.
 * @returns `True` if server returns 200 OK status AND a valid `token`. Otherwise returns `false`.
 */
export async function loginUser(email, pwd) {
  return await fetch(`${BASE_URL}${PATH_LOGIN}`, {
    method: "POST",
    credentials: "include",
    headers: {
      Accept: "application/json",
      "Content-Type": "application/json",
    },
    body: JSON.stringify({
      email: email,
      password: pwd,
    }),
  })
    .then(async (response) => {
      console.debug(`HTTP Code ${response.status} ${response.statusText}`);
      if (!response.ok) {
        return await response.json().then((data) => {
          throw new Error(`Error:\n${JSON.stringify(data)}`);
        });
      }
      return await response.json();
    })
    .then((data) => {
      let loginSuccess = setLoginToken(data.token);
      if (!loginSuccess) {
        throw new Error(`Unable to login.`);
      }
      return true;
    })
    .catch((error) => {
      console.error(error.message);
      return false;
    });
}
