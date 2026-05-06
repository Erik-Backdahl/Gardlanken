import { compareCurrentTime } from "./utils";
import { jwtDecode } from "jwt-decode";
// Contains functions for user login and logout.
//
// To login, a token with an expiration date is stored in localStorage.
// To logout, this token should be removed.
//
//
// Data stored in localStorage will persist even after the browser is closed and reopened.
// ( The exception is when browser is opened in "private" or "incognito" mode, data will expire when the last
// "private" tab is closed. )

/**
 * Checks if `localStorage` has `"loginToken"` set.
 * @returns {boolean} `True`, if `"loginToken"` is set.
 * @returns {boolean} False, if `"loginToken"` does not exist.
 * @example
 * if (checkLoginToken()) {
 *   console.log("True")
 * } else {
 *   console.log("False");
 * }
 */
export function checkLoginToken() {
  if (!localStorage.getItem("loginToken")) {
    console.debug("loginToken not found in localStorage. User should not be logged in.");
    return false;
  } else {
    console.debug(`loginToken found in localStorage. User should be logged in.`);
    return true;
  }
}

/**
 * Adds `token` as a string value to the `"loginToken"` key in `localStorage`.
 * This function should only be called when user logs in.
 * @param token The JS Web Token sent by the server HTTP Response.
 * @returns `True` if successful. Otherwise, returns `false`.
 * @throws When there is an existing `"loginToken"` in `localStorage`. If this error occurs, that means there's something wrong with the website. A logged in user shouldn't be able to use this function.
 */
export function setLoginToken(token) {
  try {
    localStorage.setItem("loginToken", JSON.stringify(token));
    console.debug("Adding new loginToken to localStorage.");
    return true;
  } catch {
    console.error(
      `Error: Failed to add ${token} to localStorage because "loginToken" already exists. \nLogged in users should not be able to add new loginToken.`,
    );
    return false;
  }
}

/**
 * Removes `"loginToken"` value from `localStorage`.
 * @returns {boolean} `True` if successful. Otherwise, returns `false`.
 * @description This function should only be called when user logs out or when the `"loginToken"` expires.
 */
export function removeLoginToken() {
  if (checkLoginToken()) {
    localStorage.removeItem("loginToken");
    console.debug("Removing loginToken. User is logged out.");
    return true;
  } else {
    console.debug("Could not remove loginToken.");
    return false;
  }
}

/**
 * Gets the `"loginToken"` value from `localStorage`.
 * @returns {*} The `token` as a JS object.
 * @private This function should not be exported.
 */
export function getLoginToken() {
  if (checkLoginToken()) {
    console.log("Getting loginToken...");

    const token = JSON.parse(localStorage.getItem("loginToken"));

    if (!token) return null;

    try {
      const decoded = jwtDecode(token);

      console.log("Decoded token:", decoded);

      return {
        token,
        decoded
      };
    } catch (err) {
      console.error("Invalid token:", err);
      return null;
    }
  }
}

/**
 * Checks if `"loginToken"` in `localStorage` has expired. If it has expired, `"loginToken"` will be removed and the user is logged out.
 * @returns {boolean} `True`, if `token` has expired and is no longer valid. Otherwise, returns `false`.
 */
export function checkExpiredToken() {
  let token = getLoginToken();
  console.debug("Token retrieved:\n" + token + "\nToken expiration date: " + token.expires);

  if (compareCurrentTime(token.expires) === false) {
    console.debug("loginToken has not expired yet.");
    return false;
  }
  console.debug("loginToken has expired.");
  localStorage.removeItem("loginToken");
  return true;
}

/**
 * Some circumstances, such as loading a web page in "incognito" mode, can limit the Web Storage.
 * This function checks if Web Storage works.
 * @see {@link https://developer.mozilla.org/en-US/docs/Web/API/Web_Storage_API/Using_the_Web_Storage_API#testing_for_availability}
 * @param {*} type Either `localStorage` or `sessionStorage`.
 * @returns True if {@linkcode type} is able .
 * @example
 * if (storageAvailable(localStorage || sessionStorage)) {
 *   console.debug("This storage is available.");
 * }
 * else {
 *  console.debug("Storage is not available.")
 * }
 */
function storageAvailable(type) {
  let storage;
  try {
    storage = window[type];
    const x = "__storage_test__";
    storage.setItem(x, x);
    storage.removeItem(x);
    return true;
  } catch (e) {
    return (
      e instanceof DOMException &&
      e.name === "QuotaExceededError" &&
      // acknowledge QuotaExceededError only if there's something already stored
      storage &&
      storage.length !== 0
    );
  }
}
