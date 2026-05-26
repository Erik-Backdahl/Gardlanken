import { createContext, useContext, useState, useRef, useEffect } from "react";
import styled from "styled-components";
import { ChevronDown, ChevronUp } from "lucide-react";
import HeaderButton from "../Button/HeaderButton";

const Container = styled.div`
  position: relative;
  color: var(--color-white);
`;

const Content = styled.div`
  z-index: 1000;
  position: absolute;

  ${(props) => (props.$center ? "transform: translateX(-25%);" : "")}

  overflow-x: hidden;
  overflow-y: auto;
  background: var(--color-text-alt);
  border-radius: var(--border-radius-menu);

  width: max-content;
  min-width: 100%;
  ${(props) => (props.$open ? "visibility: visible;" : "visibility: collapse;")}
`;

const Btn = styled.button`
  background: none;
  border: none;
  outline: none;

  height: var(--header-height);
  width: 56px;

  &:hover {
    background-color: var(--color-hover);
  }
`;

const List = styled.ul`
  list-style: none;
  width: 100%;
`;

const Item = styled.li`
  display: flex;
  flex-flow: row nowrap;
  justify-content: center;
  align-items: center;

  height: var(--header-height);
  min-width: 24px;
  width: 100%;
  background: none;
  border: none;
`;

const ItemBtn = styled.button`
  background: none;
  border: none;
  outline: none;
  padding: var(--space-sm);
  width: 100%;
  height: 100%;

  display: flex;
  flex-flow: row nowrap;
  justify-content: flex-start;
  align-items: center;
  gap: var(--gap-s);

  &:hover {
    background-color: var(--color-hover);
  }
`;

const DropdownContext = createContext({
  open: false,
  setOpen: () => {},
});

/**
 * The root component for wrapping and providing context.
 *
 * Nestled within {@linkcode Dropdown} tags is where the rest of the components should grow from.
 * @example
 * <Dropdown>
 *   <Dropdown.Toggle>
 *     {children}
 *   </Dropdown.Toggle>
 *   <Dropdown.Content>
 *     <Dropdown.List>
 *       <Dropdown.Item>Link 1</Dropdown.Item>
 *       <Dropdown.Item>Link 2</Dropdown.Item>
 *     </Dropdown.List>
 *   </Dropdown.Content>
 * </Dropdown>
 */
function Dropdown({ children, ...props }) {
  const [open, setOpen] = useState(false);
  const dropdownRef = useRef(null);

  useEffect(() => {
    // Closes dropdown if clicked outside it
    function closeDropdown(e) {
      if (!dropdownRef.current.contains(e.target)) {
        setOpen(false);
      }
    }
    // If dropdown is open, activates closeDropdown.
    if (open) {
      window.addEventListener("click", closeDropdown);
    }
    // Removes event listener
    return function removeListener() {
      window.removeEventListener("click", closeDropdown);
    };
  }, [open]); // useEffect will only run when 'open' state changes.

  return (
    <DropdownContext.Provider value={{ open, setOpen }}>
      <Container ref={dropdownRef}>{children}</Container>
    </DropdownContext.Provider>
  );
}

// Button for changing the 'open' state.
function DropdownToggle({ $inHeader, children, ...props }) {
  const { open, setOpen } = useContext(DropdownContext); // Checks if menu is open or closed

  // Open or closes content
  function toggleOpen() {
    setOpen(!open);
  }
  if ($inHeader) {
    return <HeaderButton onClick={toggleOpen}>{children}</HeaderButton>;
  }
  return <Btn onClick={toggleOpen}>{children}</Btn>;
}

// Dropdown button will open and close this component.
function DropdownContent({ $center, children }) {
  const { open } = useContext(DropdownContext); // Checks if menu is open or closed

  return <Content $center={$center} $open={open}>{children}</Content>;
}

// Dropdown list that contains every item
function DropdownList({ children, ...props }) {
  const { setOpen } = useContext(DropdownContext); // Checks if menu is open or closed

  return (
    <List onClick={() => setOpen(false)} {...props}>
      {children}
    </List>
  );
}

// Items in the list.
function DropdownItem({ $isButton, children, ...props }) {
  if ($isButton) {
    return (
      <Item {...props}>
        <ItemBtn onClick={props.onClick}>{children}</ItemBtn>
      </Item>
    );
  }
  return <Item {...props}>{children}</Item>;
}

/**
 * @summary The button that opens and closes {@linkcode Dropdown.Content}.
 * @parent {@linkcode Dropdown}
 */
Dropdown.Toggle = DropdownToggle;
/**
 * @summary Contains the actual dropdown menu. Is hidden by default and must be activated by {@linkcode Dropdown.Toggle}.
 * @param {*} $center If set, centers the dropdown menu below the button.
 * @parent {@linkcode Dropdown}
 * @child {@linkcode Dropdown.Content}
 */
Dropdown.Content = DropdownContent;
/**
 * @summary The list of items of the dropdown menu.
 * @parent {@linkcode Dropdown.Content}
 * @child {@linkcode Dropdown.Item}
 */
Dropdown.List = DropdownList;
/**
 * @summary {@linkcode Dropdown.Item} should wrap around each item you want inside the dropdown menu.
 * @parent {@linkcode Dropdown.List}
 */
Dropdown.Item = DropdownItem;

export default Dropdown;
