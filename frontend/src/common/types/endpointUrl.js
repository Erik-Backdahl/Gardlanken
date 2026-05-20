// Endpoint URLs for our backend APIs.

const BASE_URL = import.meta.env.VITE_API_URL || "http://localhost:5000";
const PATH_LOGIN = "/login";
const PATH_OATH = "/login/oauth";
const PATH_NEW_USER = "/register";

const PATH_PRODUCTS = "/products";
const PATH_FILTER = "/filter";

const PATH_GET_REKO = "/find-nearby-reko";

export {
  BASE_URL,
  PATH_OATH,
  PATH_NEW_USER,
  PATH_LOGIN,
  PATH_PRODUCTS,
  PATH_FILTER,
  PATH_GET_REKO,
};
