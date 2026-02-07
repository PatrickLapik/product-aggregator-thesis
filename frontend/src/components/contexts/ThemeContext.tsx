"use client";

import * as React from "react";

type Theme = "light" | "dark";

interface ThemeContextInterface {
  theme: Theme;
  toggleTheme: () => void;
}

export const ThemeContext = React.createContext<
  ThemeContextInterface | undefined
>(undefined);

export const ThemeProvider: React.FunctionComponent<React.PropsWithChildren> = (
  props,
) => {
  const [theme, setTheme] = React.useState<Theme>("light");
  const [isMounted, setIsMounted] = React.useState(false);

  React.useEffect(() => {
    const savedTheme = localStorage.getItem("theme") as Theme;
    if (savedTheme) {
      setTheme(savedTheme);
    }
    setIsMounted(true);
  }, []);

  React.useEffect(() => {
    const body = document.body;
    if (theme === "light") {
      body.classList.add("light");
    } else {
      body.classList.remove("light");
    }

    localStorage.setItem("theme", theme);
  }, [theme]);

  const toggleTheme = () => {
    setTheme((prev) => (prev === "light" ? "dark" : "light"));
  };

  if (!isMounted) return null;

  return (
    <ThemeContext.Provider value={{ theme, toggleTheme }}>
      {props.children}
    </ThemeContext.Provider>
  );
};
