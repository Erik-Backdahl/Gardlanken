import { BASE_URL, PATH_FILTER, PATH_PRODUCTS } from "@/common/types/endpointUrl";

/**
 * An example of a search obj to be used for filtering.
 *
 * Each property can be `null`.
 */
// export const searchParam = {
//   rekoRingId,
//   ownerId,
//   categories,
//   minPriceSek,
//   maxPriceSek,
//   inStock,
//   productType,
//   numberOfProducts,
// };

/**
 * Gets an array of products by search parameter.
 * @param {Object | null} Each searchParam except {@linkcode numberOfProducts} can be nullable.
 * @returns {Promise<Array<Object>> | null} An array of product info as JS objects, otherwise returns `null` on error.
 */
export async function getProductsByFilter(searchParam) {
  let results = await fetch(`${BASE_URL}${PATH_PRODUCTS}${PATH_FILTER}`, {
    method: "POST",
    headers: {
      Accept: "application/json",
      "Content-Type": "application/json",
    },
    body: JSON.stringify({
      rekoRingGuid: searchParam.rekoRingId,
      ownerGuid: searchParam.ownerId,
      categories: searchParam.categories,
      minPriceSek: searchParam.minPriceSek,
      maxPriceSek: searchParam.maxPriceSek,
      inStock: searchParam.inStock,
      productType: searchParam.productType,
    }),
  })
    .then(async (response) => {
      console.debug(`HTTP ${response.status} ${response.statusText}`);
      if (!response.ok) {
        throw throwError(response);
      }
      return await response.json();
    })
    .catch((error) => {
      console.error(error.message);
      return null;
    });
  // console.debug(results.length, " ", results);
  return results;
}

/**
 * Get product by Guid.
 * @param {*} productId The product's {@link https://en.wikipedia.org/wiki/Universally_unique_identifier#/media/File:Example_UUIDs.svg Guid}.
 * @returns {Promise<Object> | Promise<null>} Product info as JS Object, otherwise returns `null` on error.
 */
export async function getProductById(productId) {
  return await fetch(`${BASE_URL}${PATH_PRODUCTS}/${productId}`, {
    method: "GET",
    headers: {
      Accept: "application/json",
    },
  })
    .then(async (response) => {
      console.debug(`HTTP ${response.status} ${response.statusText}`);
      if (!response.ok) {
        throw throwError(response);
      }
      return await response.json();
    })
    .catch((error) => {
      console.error(error.message);
      return null;
    });
}

/**
 *
 * @param {*} response Response object that failed the validation check.
 * @example
 * // Simple validation check
 * if (!response.ok) {
 *   throw throwError(response);
 * }
 * @returns Error message including the reason for error.
 */
async function throwError(response) {
  let err = await response.json();
  return new Error(`Error:\n${JSON.stringify(err)}`);
}
