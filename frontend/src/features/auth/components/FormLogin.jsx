import styled from "styled-components";
import { useEffect, useRef, useState } from "react";
import { NavLink, useNavigate } from "react-router-dom";
import { loginUser } from "../services/authService";
import { useAuth } from "../hooks/useAuth";

import Button from "@/common/components/Button/Button";
import Flexbox from "@/common/components/Flexbox/Flexbox";
import Title from "@/common/components/Headings/Title";

export default function FormLogin() {
  const { login, isLoggedIn } = useAuth();
  const navigate = useNavigate();
  const errRef = useRef();
  const [errMsg, setErrMsg] = useState();

  const [email, setEmail] = useState("");
  const [pwd, setPwd] = useState("");

  useEffect(() => {
    setErrMsg("");
  }, []);

  async function handleSubmit(event) {
    event.preventDefault();
    await loginUser(email, pwd)
      .then((token) => {
        if (!token) {
          // Set error message.
          return;
        }
        login(token);
      })
      .then(() => {
        navigate("/user/dashboard");
      });
  }

  return (
    <>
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
