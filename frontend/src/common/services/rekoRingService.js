import { BASE_URL, PATH_GET_REKO } from "../types/endpointUrl";

export async function getNearbyRekoRings(address, amount = 10) {
  const res = await fetch(`${BASE_URL}${PATH_GET_REKO}?address=${encodeURIComponent(address)}`);

  if (!res.ok) {
    throw new Error("Kunde inte hämta rekoringar");
  }

  const data = await res.json();

  return data.slice(0, amount);
}

/**
 * Get REKO rings near selected {@linkcode coordinates}.
 * @param {Object} coordinates Object with latitude and longitude.
 * @param {Number} coordinates.latitude Corresponds to real life latitude.
 * @param {Number} coordinates.longitude Corresponds to real life longitude.
 * @returns {Promise<Object> | Promise<null>}
 * - Returns info about the nearest REKO-ring.
 * - Returns `null` on failure.
 * @example
 * // These coordinates example points to Stockholm
 * getRekoRingsByCoordinate({
 *   latitude: 59.3020496,
 *   longitude: 18.082295
 * });
 */
export async function getRekoRingsByCoordinate(coordinates) {
  return await fetch(`${BASE_URL}${PATH_GET_REKO}/coordinate?coordinate=${coordinates.latitude},${coordinates.longitude}`, {
    method: "GET",
    headers: {
      Accept: "application/json",
    },
  })
    .then(async (response) => {
      if (response.status === 400) {
        throw new Error(
          `HTTP ${response.status} ${response.statusText}\n` +
            `Invalid or missing coordinates. Expected url query format: ?coordinate=lat,lng`,
        );
      }
      if (!response.ok) {
        throw new Error(`HTTP ${response.status} ${response.statusText}`);
      }
      return await response.json();
    })
    .catch((err) => {
      console.error(err);
      return null;
    });
}
