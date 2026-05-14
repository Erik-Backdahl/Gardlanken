export async function getNearbyRekoRings(address, amount = 10) {
  const res = await fetch(
    `http://localhost:5000/find-nearby-reko?address=${encodeURIComponent(address)}`
  );

  if (!res.ok) {
    throw new Error("Kunde inte hämta rekoringar");
  }

  const data = await res.json();

  return data.slice(0, amount);
}