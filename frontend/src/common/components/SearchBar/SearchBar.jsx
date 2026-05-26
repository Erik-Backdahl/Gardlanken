import { useState } from "react";

const SearchBar = ({
  onSearch,
  placeholder = "Sök...",
  variant = "default",
  showIcon = true,
}) => {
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
    style={{
    width: "420px",
    padding: "14px 48px 14px 18px",
    borderRadius: "999px",
    border: "1px solid #d9d9d9",
    fontSize: "16px",
    outline: "none",
    background: "var(--color-white)",
  }}
  />

  {showIcon && (
  <span
    style={{
      position: "absolute",
      right: "16px",
      fontSize: "12px",
      pointerEvents: "none",
      color: "#666",
    }}
  >
    {variant === "event" ? "▼" : "🔍"}
  </span>
)}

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
