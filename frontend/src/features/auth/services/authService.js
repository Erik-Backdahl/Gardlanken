import { BASE_URL, PATH_NEW_USER, PATH_LOGIN } from "@/common/types/endpointUrl";

/**
 * Sends API request to backend server to register new users.
 * @async
 * @param {string} email Email address to register.
 * @param {string} pwd Password to register.
 * @returns {* | null} A JavaScript Web Token. Otherwise returns `null` on error.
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
      if (response.status === 409 || response.status === 400) {
        return await response.json().then((data) => {
          throw new Error(`Error:\n${JSON.stringify(data)}`);
        });
      } else if (!response.ok) {
        throw new Error(`Error: Unknown error.`);
      }
      return await response.json();
    })
    .then((data) => {
      return data.token;
    })
    .catch((error) => {
      console.error(error.message);
      return null;
    });
}

/**
 * Sends HTTP request to backend server. If both `email` and `pwd` matches an id in the database, user will be logged in.
 * @async
 * @param {string} email The email address to search for in the server database.
 * @param {string} pwd The password to search for in the server database.
 * @returns {* | null} A JavaScript Web Token. Otherwise returns `null` on error.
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
        throw new Error(`Error: Invalid login.`);
      }
      return await response.json();
    })
    .then((data) => {
      return data.token;
    })
    .catch((error) => {
      console.error(error.message);
      return null;
    });
}
