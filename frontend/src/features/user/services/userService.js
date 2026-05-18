import { BASE_URL } from "@/common/types/endpointUrl";
import { checkFileExtension, throwError } from "@/common/services/utils";

const PATH_PIC_ADD = "/upload";
const PATH_PIC_DEL = "/remove";
const PATH_PFP = "/profile-picture";

/**
 * Gets the profile page info of an user. Works for both regular users and producers.
 * @param {*} userId The logged in user's Guid.
 * @returns {Promise<Object> | Promise<null>}
 * - Returns an object with user page info.
 * - Returns `null` on error.
 * @example
 * // Properties of the returned user page object
 * {
 *   displayName,
 *   givenReviewsCount,
 *   followingCount,
 *   followersCount,
 *   optionalUserParameters{
 *     contactEmail[],
 *     phoneNumber[],
 *     address[],
 *   },
 *   admin[],
 * }
 * // If user is a producer, the user page object contains two additional properties
 * {
 *   producerProducts[],
 *   memberIn[],
 * }
 */
export async function getUserProfileById(userId) {
  return await fetch(`${BASE_URL}/user/${userId}`, {
    method: "GET",
    headers: {
      Accept: "application/json",
    },
  })
    .then(async (response) => {
      if (!response.ok) {
        throw throwError(response);
      }
      return await response.json();
    })
    .then((data) => {
      console.debug(`${Object.entries(data)}`);
      return data;
    })
    .catch((err) => {
      console.error(err.message);
      return null;
    });
}

/**
 * NEEDS TESTING. Upload an image for the logged in users profile picture.
 * @param {*} userId The logged in user's Guid.
 * @param {*} file The image file that has one of the following .jpeg, .jpg, .png, .webp or .bmp.
 * @returns `true` if successful, otherwise returns `false`.
 */
export async function addUserProfilePic(userId, file) {
  let ext = checkFileExtension(file, /\.(jpeg|jpg|png|webp|bmp)$/);
  if (!ext) {
    console.error(
      "Could not upload file because it has an invalid file extension.\n" +
        "Valid image files ends with .jpeg, .jpg, .png, .webp or .bmp.",
    );
    return false;
  }

  const req = new Request(`${BASE_URL}${PATH_PIC_ADD}${PATH_PFP}/${userId}}`, {
    method: "POST",
    headers: {
      Accept: "application/json",
      "Content-Type": `image/${ext}`,
    },
  });

  return await fetch(req)
    .then(async (response) => {
      if (!response.ok) {
        throw throwError(response);
      }
      return await response.json();
    })
    .then((data) => {
      console.debug(`${data.message}\n${data.url}`);
      return true;
    })
    .catch((err) => {
      console.error(err.message);
      return false;
    });
}

/**
 * Deletes logged in user's current profile picture.
 * @param {*} userId The logged in user's Guid.
 * @returns `true` if successful, otherwise returns `false`.
 */
export async function removeUserProfilePic(userId) {
  return await fetch(`${BASE_URL}${PATH_PIC_DEL}${PATH_PFP}/${userId}`, {
    method: "DELETE",
    headers: {
      Accept: "application/json",
    },
  })
    .then(async (response) => {
      if (!response.ok) {
        throw throwError(response);
      }
      return await response.json();
    })
    .then((data) => {
      console.debug("Removing profile picture debug message:\n", data, "\n", data.message);
      return true;
    })
    .catch((err) => {
      console.error(err.message);
      return false;
    });
}

/**
 * Adds another user to the logged in user's follower list.
 * @param {*} userId The logged in user's Guid.
 * @param {*} targetUserId The Guid of the user to follow.
 * @returns `true` if successful, otherwise returns `false`.
 */
export async function followUser(userId, targetUserId) {
  return await fetch(`${BASE_URL}/follow?originGuid=${userId}&targetGuid=${targetUserId}`, {
    method: "POST",
    headers: {
      Accept: "application/json",
    },
  })
    .then(async (response) => {
      if (!response.ok) {
        throw throwError(response);
      }
      return await response.json();
    })
    .then((data) => {
      console.debug(`Result: ${data}`);
      return true;
    })
    .catch((err) => {
      console.error(err.message);
      return false;
    });
}

/**
 * Removes an user from the logged in user's follower list.
 * @param {*} userId The logged in user's Guid.
 * @param {*} targetUserId The Guid of the user to unfollow.
 * @returns `true` if successful, otherwise returns `false`.
 */
export async function unfollowUser(userId, targetUserId) {
  return await fetch(`${BASE_URL}/follow?originGuid=${userId}&targetGuid=${targetUserId}`, {
    method: "DELETE",
    headers: {
      Accept: "application/json",
    },
  })
    .then(async (response) => {
      if (!response.ok) {
        throw throwError(response);
      }
      return await response.json();
    })
    .then((data) => {
      console.debug(`Result: ${data}`);
      return true;
    })
    .catch((err) => {
      console.error(err.message);
      return false;
    });
}
