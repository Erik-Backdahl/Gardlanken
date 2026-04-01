import { useParams } from "react-router-dom";

export default function PageUserProfile(){
  const params = useParams();

  return(
    <>
      <h1>Welcome User {params.userId}</h1>
    </>
  )
}
