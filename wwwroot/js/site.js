(() => {
  const shell = document.getElementById("app-shell");
  const toggle = document.querySelector("[data-nav-toggle]");
  if (!shell || !toggle) {
    return;
  }

  const setOpen = (open) => {
    shell.classList.toggle("nav-open", open);
    toggle.setAttribute("aria-expanded", open ? "true" : "false");
    toggle.textContent = open ? "Cerrar" : "Menú";
    const backdrop = shell.querySelector("[data-nav-close]");
    if (backdrop) {
      backdrop.hidden = !open;
    }
  };

  toggle.addEventListener("click", () => {
    setOpen(!shell.classList.contains("nav-open"));
  });

  shell.querySelector("[data-nav-close]")?.addEventListener("click", () => setOpen(false));

  document.addEventListener("keydown", (event) => {
    if (event.key === "Escape") {
      setOpen(false);
    }
  });

  shell.querySelectorAll(".app-sidebar a").forEach((link) => {
    link.addEventListener("click", () => setOpen(false));
  });
})();
