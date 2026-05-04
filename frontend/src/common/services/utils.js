// Misc. utility functions

/**
 * Compares a time to the current GMT/UTC time.
 * @param {string} dateTime A string in the {@link https://currentmillis.com/ UNIX time} format (milliseconds since January 1, 1970, 0:00 UTC).
 * @returns `True`, if `dateTime` is bigger than or equal to current time. Otherwise, returns `false`.
 * @example
 * // Convert date format ("Fri, 02 Feb 1996 03:04:05 GMT") to millisecond format before calling function.
 * compareCurrentTime(dateTime.valueOf().toString());
 *
 * // Convert number format (823226645000) to string before calling function.
 * compareCurrentTime(dateTime.toString());
 */
export function compareCurrentTime(dateTime) {
  let current = Date.now().toString();
  console.debug(`Current time is: ${current}\nTime to compare: ${dateTime}`);
  if (dateTime >= current) {
    return true;
  }
  return false;
}
