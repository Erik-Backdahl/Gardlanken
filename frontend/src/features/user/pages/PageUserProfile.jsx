import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";

export default function PageUserProfile() {
  const { userId } = useParams();
  const [isLoading, setIsLoading] = useState(true);

  useEffect(()=> {

  }, [])

  return (
    <>
      <title>{`Profil | ${userId}`}</title>
      {isLoading && <h1>{`Loading...`}</h1>}
      {!isLoading && <h1>Welcome User {userId}</h1>}
    </>
  );
}
