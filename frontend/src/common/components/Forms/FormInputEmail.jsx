export default function FormInputEmail({placeholder}) {
  return(
    <>
      <input
        type="email"
        name="email-address"
        placeholder={placeholder}
        style={{background: "#fff", color: "#000"}}
      >
      </input>
    </>
  );
}
