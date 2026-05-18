// Misc. utility functions

/**
 * Compares a time to the current GMT/UTC time.
 * @param {number} timeToCompare A number in {@link https://currentmillis.com/ UNIX time} format (milliseconds since January 1, 1970, 0:00 UTC).
 * @returns `True`, if {@linkcode timeToCompare} is bigger than or equal to current time. Otherwise, returns `false`.
 */
export function compareCurrentTime(timeToCompare) {
  let current = Date.now().toString().slice(0, 10);
  console.debug(`Current time is: ${current}\nTime to compare: ${timeToCompare}`);
  if (timeToCompare >= current) {
    return true;
  }
  return false;
}

/**
 * Checks if a file name has a valid file extension (e.g. `.jpeg`, `.png`) and then returns it.
 * @param {String} file The file name to check.
 * @param {RegExp} pattern A regex pattern used to check if {@linkcode file} has a valid extension.
 * @returns
 * - The file's extention as string.
 * - Returns `null` if no match was found.
 */
export function checkFileExtension(file, pattern) {
  let extension = file.match(pattern);
  return extension
    ? (console.debug("Valid extension found: ", extension), extension[1])
    : (console.debug("No valid extension found."), null);
}

/**
 * Helper function for converting invalid {@linkcode Response} objects from `.fetch()` into error messages.
 *
 * Should be called inside a `try...catch` or a `.catch` function.
 * @param {Response} respo The {@linkcode Response} object that failed the validation check.
 * @returns {Error} An new {@linkcode Error} object with debug message. This debug message should be defined by the server, but if {@linkcode respo} does not contain one, returns a generic debug message instead.
 * @example
 * // How to use this function after a validation check
 * .then ((response) => {
 *   if (!response.ok) {
 *     throw throwError(response);
 *   }
 * }).catch((err) => {
 *   console.error(err.message); // 'Error: 404 NOT FOUND. Caused by undefined reason.'
 * })
 */
export async function throwError(respo) {
  try {
    let msg = await respo.json();
    return new Error(`Error: ${respo.status ?? null} ${respo.statusText ?? null}\n${JSON.stringify(msg)}`);
  } catch {
    return new Error(`Error: ${respo.status ?? null} ${respo.statusText ?? null}\nCaused by undefined reason.`);
  }
}
