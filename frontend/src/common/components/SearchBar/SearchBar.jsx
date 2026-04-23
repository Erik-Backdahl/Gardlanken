import { useState } from "react";

const SearchBar = ({ onSearch, placeholder = "Sök..." }) => {
  const [value, setValue] = useState("");

  const handleChange = (e) => {
    setValue(e.target.value);
  };

  const handleSubmit = (e) => {
    e.preventDefault();

    const trimmedValue = value.trim();

    if (!trimmedValue) return;

    if (onSearch) {
      onSearch(trimmedValue);
    }
  };

  const handleClear = () => {
    setValue("");
    if (onSearch) {
      onSearch("");
    }
  };

  return (
    <form
  onSubmit={handleSubmit}
    style={{
    display: "flex",
    flexDirection: "column",
    gap: "8px"
  }}
>
  <div style={{ position: "relative", display: "flex", alignItems: "center" }}>
  <input
    type="text"
    value={value}
    placeholder={placeholder}
    onChange={handleChange}
    style={{ padding: "8px", paddingRight: "30px", flex: 1 }}
  />

  {value && (
    <button
      type="button"
      onClick={handleClear}
      style={{
        position: "absolute",
        right: "8px",
        background: "transparent",
        border: "none",
        cursor: "pointer"
      }}
    >
      ✕
    </button>
  )}
</div>

     <button
  type="submit"
  style={{ width: "100%", padding: "8px" }}
>
  Sök
</button>
    </form>
  );
};
export default SearchBar;

/*  <SearchBar onSearch={(text) => console.log(text)} - Detta är sökvägen vi implimenterar i olika delar av koden för att få fram en sökruta & en placeholder med valfritt namn)*/
