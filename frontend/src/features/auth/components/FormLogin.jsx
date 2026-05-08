import styled from "styled-components";
import { useEffect, useRef, useState } from "react";
import { NavLink, Navigate, useNavigate } from "react-router-dom";
import { loginUser } from "../services/authService";

import Button from "@/common/components/Button/Button";
import Flexbox from "@/common/components/Flexbox/Flexbox";
import Title from "@/common/components/Headings/Title";
import { useToken } from "../hooks/useToken";

export default function FormLogin() {
  const navigate = useNavigate();
  const errRef = useRef();
  const [errMsg, setErrMsg] = useState();

  const [email, setEmail] = useState("");
  const [pwd, setPwd] = useState("");

  const [success, setSuccess] = useState(false);

  useEffect(() => {
    setErrMsg("");
  }, []);

  const { addToken } = useToken();
  async function handleSubmit(event) {
    event.preventDefault();
    let result = await loginUser(email, pwd);
    if (!result) {
      // Set error message.
      return;
    }
    addToken();
    console.log("Login submission form success.");
    setSuccess(true);
  }

  return (
    <>
      {success ? <Navigate to="/user" /> : undefined}
      <p></p>
      <Title $align="center">Logga in</Title>
      <form onSubmit={handleSubmit}>
        <Flexbox $direction="col" $gap="m">
          <div>
            <label htmlFor="email" className="flex row">
              E-postadress:
            </label>
            <input
              type="email"
              id="email"
              autoComplete="off"
              onChange={(e) => setEmail(e.target.value)}
              autoFocus
              required
            />
          </div>
          <div>
            <label htmlFor="pwd" className="flex row">
              Lösenord:
            </label>
            <input type="password" id="pwd" onChange={(e) => setPwd(e.target.value)} required />
            <div className="width-max flex row end">
              <NavLink>Glömt lösenord?</NavLink>
            </div>
          </div>
          <Flexbox $direction={"row"} $justify={"center"} $gap={"s"}>
            <Button onClick={() => navigate("/auth")} type={"button"}>
              Avbryt
            </Button>
            <Button $variant={"primary"}>Logga in</Button>
          </Flexbox>
        </Flexbox>
      </form>
    </>
  );
}
