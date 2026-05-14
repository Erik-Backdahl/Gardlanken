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
