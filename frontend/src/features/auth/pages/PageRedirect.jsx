import { requestOauth } from "../services/authOauthService";

export default function PageRedirect({ url }) {
  return <>{requestOauth(url)}</>;
}
