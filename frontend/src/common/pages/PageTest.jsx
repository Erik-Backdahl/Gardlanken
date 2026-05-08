import { Card, CardRow } from "../../features/product/components/Card";

function PageTest() {
  return (
    <div>
      <h1>Test Page</h1>

      <CardRow>
        <Card
          image="https://placehold.co/300x200"
          title="Fläskfilé"
          subtitle="UTEGRIS"
          price="289"
          priceUnit="kr/kg"
        />

        <Card
          image="https://placehold.co/300x200"
          title="Surdegsbröd"
          subtitle="DINKEL"
          price="55"
          priceUnit="kr"
        />

        <Card
          image="https://placehold.co/300x200"
          title="Smör"
          subtitle="GÅRDSMEJERI"
          price="48"
          priceUnit="kr"
        />
      </CardRow>
    </div>
  );
}

export default PageTest;
