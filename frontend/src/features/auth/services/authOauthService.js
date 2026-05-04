import { BASE_URL, PATH_OATH, PATH_NEW_USER } from "@/common/types/endpointUrl";

// const BASE_URL = `http://localhost:7298/`;
// const PATH_OATH = `/login/oauth`;
// const PATH_CREATE_USER = `/create-user`;

// The client wants to login using Google.
// 1. Client sends request to Backend.
// 2. Backend sends request to Google's Auth Server.
// 3. Google redirect Client to new site and requests log in.
//   a. Client signs in via Google.
// 4. Google Auth Server sends response approval to Backend.
//   a. Response contains email address.
// 5. Backend checks if that email address exists in database
//   a. If exists, Backend returns Response with login token and
//      HTTP code.
//     i. Client confirms that the HTTP code is correct.
//     j. Saves login token to localStorage and redirects Client to
//        user dashboard.
//   b. If not, Backend returns Response with HTTP code.
//     i. Client checks HTTP Code and redirects to register
//        account page 2.
export function requestOauth(pathAuth) {
  const url = `${BASE_URL}${PATH_OATH}${pathAuth}`;
  console.log("Navigating to:", url); // Check this in browser console
  window.location.href = url;

  // pathAuth = "/google"
  // await fetch(`${BASE_URL}${PATH_OATH}${pathAuth}`, {
  //   method: "GET",
  // })
  //   .then((response) => {
  //     if (!response.redirected) {
  //       throw new Error(`HTTP ${response.status}\nStatus:${response.statusText}`);
  //     }
  //     return response.json();
  //   })
  //   .then((data) => {
  //     console.log(`Redirect URL: ${data}`);
  //     window.location.search(data);
  //   })
  //   .catch((error) => {
  //     console.error(error.message);
  //   });
}

async function createNewAccountOauth(formData) {
  await fetch(`${BASE_URL}${PATH_NEW_USER}`, {
    method: "POST",
    credentials: "include",
    headers: {
      Accept: "application/json",
      "Content-Type": "application/json",
      // Date: new Date(),
    },
    body: JSON.stringify({
      firstName: newUser.firstName,
      lastName: newUser.lastName,
      displayName: newUser.displayName,
      privateEmailAddress: newUser.privateEmailAddress,
      isUser: newUser.isUser,
      optionalUserParameters: {
        contactEmail: newUser.contactEmail,
        phoneNumber: newUser.phoneNumber,
        addresses: newUser.addresses,
      },
      // there's no age or date of birth in database table currently
    }),
  })
    .then((response) => {
      if (!response.ok) {
        throw new Error(`HTTP ${response.status}\nStatus:${response.statusText}`);
      }
      return response.json();
    })
    .then((data) => {
      console.log(data);
    })
    .catch((error) => {
      console.error(error.message);
    });
}
