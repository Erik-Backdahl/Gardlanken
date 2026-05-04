// This file contains every RegEx pattern used in the website.

/**
 * This Regex pattern validates email. Sourced at [MDN](https://developer.mozilla.org/en-US/docs/Web/HTML/Reference/Elements/input/email#basic_validation).
 */
const EMAIL_REGEX =
  /^[\w.!#$%&'*+/=?^`{|}~-]+@[a-z\d](?:[a-z\d-]{0,61}[a-z\d])?(?:\.[a-z\d](?:[a-z\d-]{0,61}[a-z\d])?)*$/i;

/**
 * This Regex pattern states that a password must match the following criteria.
 * - The password is between 8 and 24 characters long
 * - The password contain at least:
 *   - one uppercase letter (A-Z)
 *   - one lowercase letter (a-z)
 *   - one digit number (0-9)
 *   - one special character positioned at `33` to `126` of the [`ASCII table`](https://ajsmith.org/tools/ascii-table/ascii_table.png)
 */
const PWD_REGEX = /^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[!-/:-@[-`{-~])[A-Za-z\d!-/:-@[-`{-~]{8,24}$/;

// Previous RegEX pattern
// const PWD_REGEX = /^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)[A-Za-z\d]{8,}$/;
// const PWD_REGEX = /^[!-~]{8,24}$/

export { EMAIL_REGEX, PWD_REGEX };
