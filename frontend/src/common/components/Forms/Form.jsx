import { useState } from "react";

function Form(props) {
  //   Ex: <input value={name}/>
  const [name, setName] = useState("");

  // This is used to detect changes to an input field and update it to reflect
  // what the user have typed.
  //   Ex: <input onChange={handleChange}/>
  function handleChange(event) {
    setName(event.target.value);
  }

  // This prevents form submission and page reload
  function handleSubmit(event) {
    event.preventDefault();
    props.addTask("Form submission prevented.");
    setName("");
  }

  return (
    <>
      <form onSubmit={handleSubmit} addTask={addTask}>
        {}
      </form>
    </>
  );
}

export default Form;
