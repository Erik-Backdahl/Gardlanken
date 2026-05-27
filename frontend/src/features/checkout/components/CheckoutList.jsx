import styled from "styled-components";
import Button from "@/common/components/Button/Button";
import List from "@/common/components/List/List";

const AddOrRemoveBtn = styled(Button)`
  display: inline-flex;
`;

export function CheckoutList ({checkout, updateItem}) {
  if (!checkout?.items?.length) return <p>Din varukorg är tom</p>;

  return (
    <><List>
      {checkout.items.map((item) => (
        <CheckoutItem key={item.productGuid} item={item} updateItem={updateItem} />
      ))}
      <>Summa: {checkout.totalPrice} SEK</>
    </List>
    </>
  );
}

function CheckoutItem ({item, updateItem}) {
  return (
    <>
      {item.title} - {item.priceSek} SEK -
      <AddOrRemoveBtn onClick={() => updateItem(item, 'remove')}>-</AddOrRemoveBtn>
      {item.quantity}
      <AddOrRemoveBtn onClick={() => updateItem(item, 'add')}>+</AddOrRemoveBtn>
    </>
  );
}
