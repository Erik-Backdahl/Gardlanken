import styled from "styled-components";
import { useEffect, useState, useRef } from "react";
import { Navigate, useNavigate } from "react-router-dom";
import { CircleAlert, CircleCheck } from "lucide-react";
import { registerNewUser } from "../services/authService";
import { EMAIL_REGEX, PWD_REGEX } from "@/common/types/regex";

import Flexbox from "@/common/components/Flexbox/Flexbox";
import Title from "@/common/components/Headings/Title";
import Button from "@/common/components/Button/Button";
import { useToken } from "../hooks/useToken";

export default function FormRegister() {
  const navigate = useNavigate();
  const errRef = useRef();

  const [email, setEmail] = useState("");
  const [validEmail, setValidEmail] = useState(false);
  const [focusEmail, setFocusEmail] = useState(false);

  const [pwd, setPwd] = useState("");
  const [validPwd, setValidPwd] = useState(false);
  const [focusPwd, setFocusPwd] = useState(false);

  const [match, setMatch] = useState("");
  const [validMatch, setValidMatch] = useState(false);
  const [focusMatch, setFocusMatch] = useState(false);

  const [ErrMsg, setErrMsg] = useState("");
  const [success, setSuccess] = useState(false);

  const emailRef = useEffect(() => {
    const result = EMAIL_REGEX.test(email);
    console.log(`Is input valid? ${result}.`);
    setValidEmail(result);
  }, [email]);

  useEffect(() => {
    const result = PWD_REGEX.test(pwd);
    console.log(`Is input valid? ${result}`);
    setValidPwd(result);
    const matching = pwd === match;
    setValidMatch(matching);
  }, [pwd, match]);

  useEffect(() => {
    setErrMsg("");
  }, [pwd, match]);

  const { addToken } = useToken();

  async function handleSubmit(event) {
    event.preventDefault();
    let result = await registerNewUser(email, pwd);
    if (!result) {
      // Set error message.
      return;
    }
    // The code below should be inside its own file: useToken.jsx
    addToken();
    //
    console.log("Successfully registered.");
    setSuccess(true);
  }

  return (
    <>
      {success ? <Navigate to="/user/" /> : undefined}
      <p ref={errRef} className={ErrMsg ? "visible" : "hidden"}>
        {ErrMsg}
      </p>
      <Title $align="center">Registrera konto</Title>
      <form onSubmit={handleSubmit}>
        <Flexbox $direction="col" $gap="m">
          <div>
            <label htmlFor="email" className="flex row">
              E-postadress:
              <span className={validEmail || !email ? "collapse" : "visible"}>
                <CircleAlert size={"1em"} color={"red"} />
              </span>
            </label>
            <input
              type="email"
              id="email"
              autoComplete="off"
              ref={emailRef}
              onChange={(e) => setEmail(e.target.value)}
              onFocus={() => setFocusEmail(true)}
              onBlur={() => setFocusEmail(false)}
              aria-invalid={validEmail ? "false" : "true"}
              required
              autoFocus
            />
          </div>
          <div>
            <label htmlFor="pwd" className="flex row">
              Lösenord:
              <span className={validPwd || !pwd ? "collapse" : "visible"}>
                <CircleAlert size={"1em"} color={"red"} />
              </span>
            </label>
            <input
              type="password"
              id="pwd"
              onChange={(e) => setPwd(e.target.value)}
              onFocus={() => setFocusPwd(true)}
              onBlur={() => setFocusPwd(false)}
              aria-invalid={validPwd ? "false" : "true"}
              required
            />
          </div>
          <div>
            <label htmlFor="match" className="flex row">
              Bekräfta lösenord:
              <span className={validMatch && match ? "visible" : "collapse"}>
                <CircleCheck size={"1em"} color={"green"} />
              </span>
              <span className={validMatch || !match ? "collapse" : "visible"}>
                <CircleAlert size={"1em"} color={"red"} />
              </span>
            </label>
            <input
              type="password"
              id="match"
              onChange={(e) => setMatch(e.target.value)}
              onFocus={() => setFocusMatch(true)}
              onBlur={() => setFocusMatch(false)}
              aria-invalid={validMatch ? "false" : "true"}
              required
            />
          </div>
          <Flexbox $direction={"row"} $justify={"center"} $gap={"s"}>
            <Button onClick={() => navigate("/auth")} type={"button"}>
              Avbryt
            </Button>
            <Button
              $variant={"primary"}
              disabled={!validEmail || !validPwd || !validMatch ? true : false}
            >
              Skapa konto
            </Button>
          </Flexbox>
        </Flexbox>
      </form>
    </>
  );
}
