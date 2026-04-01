import { Link } from "react-router-dom";

export default function PageNotFound() {
  return (
    <>
      <title>404 Not Found</title>
      <div>
        <h1>404 Not Found</h1>
        <p>Sidan du försökte hitta finns inte.</p>
        <Link to={"/"}>
          <button>Gå tillbaka</button>
        </Link>
      </div>
    </>
  );
}
