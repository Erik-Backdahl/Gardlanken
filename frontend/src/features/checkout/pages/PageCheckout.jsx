import { Wrapper } from "@/common/components/Wrapper";
import { getCheckout, addItemToCheckout, removeItemFromCheckout } from "../services/checkoutService";
import { useEffect, useState } from "react";
import { CheckoutList } from "../components/CheckoutList";
import OrderButton from "../components/OrderButton";

export default function PageCheckout() {
  const [checkout, setCheckout] = useState(null);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    getCheckout().then((data) => {
      setCheckout(data);
      setIsLoading(false);
    });
  }, []);

  async function handleUpdateItem(item, action) {
    const newQuantity = item.quantity + (action === "add" ? 1 : -1);
    const previousCheckout = checkout;

    setCheckout(prev => ({
      ...prev,
      items: prev.items.map(i =>
        i.productGuid === item.productGuid
          ? { ...i, quantity: newQuantity }
          : i
      )
    }));

  try {
    if (newQuantity <= 0) {
      await removeItemFromCheckout(item.productGuid);
    } else {
      await addItemToCheckout(item.productGuid, newQuantity);
    }
  } catch (error) {
    console.error("Failed to update item:", error);
    setCheckout(previousCheckout);
    alert("Inte tillräckligt i lager.");
  }
}

  return (
    <>
      <title>Varukorg</title>
      <Wrapper as={"article"} $background={"var(--color-text-alt)"}>
        <h1>Varukorg</h1>
        {isLoading && <p>Laddar...</p>}
        {!isLoading && (
          <CheckoutList checkout={checkout} updateItem={handleUpdateItem} />
        )}
      </Wrapper>
      <OrderButton />
    </>
  );
}
