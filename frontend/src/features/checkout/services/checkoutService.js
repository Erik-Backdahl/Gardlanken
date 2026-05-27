import { BASE_URL, PATH_CHECKOUT, PATH_CHECKOUT_ITEMS } from "@/common/types/endpointUrl";
import { getLoginToken } from "@/common/services/localStorage";

export async function getCheckout() {
  const token = getLoginToken()?.token;
  return await fetch(`${BASE_URL}${PATH_CHECKOUT}`, {
      method: "GET",
      headers: {
        Authorization: `Bearer ` + token,
        Accept: "application/json",
      },
    }).then(async (response) => {
      return await response.json();
  });
}

export async function addItemToCheckout(productGuid, quantity) {
  const token = getLoginToken()?.token;
  const response = await fetch(`${BASE_URL}${PATH_CHECKOUT_ITEMS}?productGuid=${productGuid}&quantity=${quantity}`, {
    method: "POST",
    headers: {
      Authorization: `Bearer ${token}`,
      Accept: "application/json",
    },
  });

  if (!response.ok) {
    throw new Error(`${response.status}`);
  }

  return response.json();
}

export async function removeItemFromCheckout(productGuid) {
  const token = getLoginToken()?.token;
  return await fetch(`${BASE_URL}${PATH_CHECKOUT_ITEMS}?productGuid=${productGuid}`, {
    method: "DELETE",
    headers: {
      Authorization: `Bearer ${token}`,
      Accept: "application/json",
    },
  });
}

export async function clearCheckout() {
  const token = getLoginToken()?.token;
  return await fetch(`${BASE_URL}${PATH_CHECKOUT}`, {
    method: "DELETE",
    headers: {
      Authorization: `Bearer ${token}`,
      Accept: "application/json",
      "Content-Type": "application/json",
    },
  })
}
