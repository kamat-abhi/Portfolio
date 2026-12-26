/* -------------------------------------------------------------------------- */
/*  Abhishek Kamat — Portfolio: small vanilla JS enhancements                  */
/*  Theme toggle, mobile menu, scroll-spy, scroll reveals and copy buttons.   */
/*  All markup is server-rendered; this file only wires behaviour.            */
/* -------------------------------------------------------------------------- */
(function () {
  "use strict";

  var site = (window.portfolioSite = window.portfolioSite || {});

  /* Called from Blazor after a valid contact form submission (mailto hand-off). */
  site.openMailto = function (href) {
    if (typeof href === "string" && href.indexOf("mailto:") === 0) {
      window.location.assign(href);
    }
  };

  var state = {
    globalsBound: false,
    menuOpen: false,
    previousOverflow: "",
    revealObserver: null,
    revealMutationObserver: null,
    spyObserver: null,
    observedReveals: new WeakSet(),
    copyTimers: new WeakMap(),
  };

  /* ------------------------------- Theme ---------------------------------- */

  function applyTheme(isDark) {
    document.documentElement.classList.toggle("dark", isDark);
    try {
      localStorage.setItem("theme", isDark ? "dark" : "light");
    } catch (e) {
      /* storage can be unavailable in private modes — ignore */
    }
  }

  /* ----------------------------- Copy buttons ----------------------------- */

  function markCopied(button, label) {
    var previous = state.copyTimers.get(button);
    if (previous) window.clearTimeout(previous);

    button.classList.add("is-copied");
    button.setAttribute("aria-label", label + " copied");
    button.setAttribute("title", "Copied!");
    var status = button.querySelector("[data-copy-status]");
    if (status) status.textContent = label + " copied to clipboard";

    var timer = window.setTimeout(function () {
      button.classList.remove("is-copied");
      button.setAttribute("aria-label", "Copy " + label);
      button.setAttribute("title", "Copy " + label);
      if (status) status.textContent = "";
      state.copyTimers.delete(button);
    }, 2000);
    state.copyTimers.set(button, timer);
  }

  function handleCopy(button) {
    var value = button.getAttribute("data-copy-value") || "";
    var label = button.getAttribute("data-copy-label") || "text";

    var write = navigator.clipboard && navigator.clipboard.writeText
      ? navigator.clipboard.writeText(value)
      : Promise.reject(new Error("Clipboard API unavailable"));

    write.then(
      function () {
        markCopied(button, label);
      },
      function () {
        /* Clipboard API unavailable (older browsers / insecure context) */
        window.prompt("Copy " + label + ":", value);
      }
    );
  }

  /* --------------------------- Mobile menu -------------------------------- */

  function getMenuParts() {
    return {
      toggle: document.querySelector("[data-menu-toggle]"),
      menu: document.getElementById("mobile-menu"),
    };
  }

  function openMenu() {
    var parts = getMenuParts();
    if (!parts.toggle || !parts.menu || state.menuOpen) return;

    state.menuOpen = true;
    state.previousOverflow = document.body.style.overflow;
    document.body.style.overflow = "hidden";
    parts.menu.hidden = false;
    parts.menu.scrollTop = 0;
    parts.toggle.setAttribute("aria-expanded", "true");
    parts.toggle.setAttribute("aria-label", "Close navigation menu");
  }

  function closeMenu(options) {
    options = options || {};
    var parts = getMenuParts();
    if (!state.menuOpen) return;

    state.menuOpen = false;
    if (parts.menu) parts.menu.hidden = true;
    if (parts.toggle) {
      parts.toggle.setAttribute("aria-expanded", "false");
      parts.toggle.setAttribute("aria-label", "Open navigation menu");
      if (options.restoreFocus) parts.toggle.focus();
    }
    document.body.style.overflow = state.previousOverflow || "";
  }

  function toggleMenu() {
    if (state.menuOpen) closeMenu({ restoreFocus: true });
    else openMenu();
  }

  /* Close the menu, let the overlay hide, then smooth-scroll to the section
     (native hash jump is used for desktop links). */
  function goToSection(href) {
    closeMenu();
    var id = String(href || "").replace(/^#/, "");
    var reduceMotion =
      typeof window.matchMedia === "function" &&
      window.matchMedia("(prefers-reduced-motion: reduce)").matches;

    window.setTimeout(function () {
      var target = document.getElementById(id);
      if (target) {
        target.scrollIntoView({ behavior: reduceMotion ? "auto" : "smooth", block: "start" });
      }
      window.history.replaceState(null, "", href);
    }, 90);
  }

  function initMenu() {
    var parts = getMenuParts();
    if (!parts.toggle || !parts.menu) return;
    if (parts.toggle.getAttribute("data-site-menu-bound") === "true") return;

    parts.toggle.setAttribute("data-site-menu-bound", "true");
    parts.menu.hidden = true;
    parts.toggle.setAttribute("aria-expanded", "false");
    parts.toggle.setAttribute("aria-label", "Open navigation menu");
    state.menuOpen = false;

    parts.toggle.addEventListener("click", function (event) {
      event.preventDefault();
      toggleMenu();
    });

    var links = parts.menu.querySelectorAll('a[href^="#"]');
    for (var i = 0; i < links.length; i++) {
      (function (link) {
        link.addEventListener("click", function (event) {
          if (!state.menuOpen) return;
          event.preventDefault();
          goToSection(link.getAttribute("href"));
        });
      })(links[i]);
    }

    var logo = document.querySelector("[data-menu-logo]");
    if (logo && logo.getAttribute("data-site-menu-bound") !== "true") {
      logo.setAttribute("data-site-menu-bound", "true");
      logo.addEventListener("click", function (event) {
        if (!state.menuOpen) return;
        event.preventDefault();
        goToSection(logo.getAttribute("href") || "#home");
      });
    }
  }

  /* ------------------------------ Scroll-spy ------------------------------ */

  function applyActiveSection(sectionId) {
    var desktopLinks = document.querySelectorAll("[data-nav-link]");
    for (var i = 0; i < desktopLinks.length; i++) {
      var link = desktopLinks[i];
      var isActive = link.getAttribute("data-section") === sectionId;
      link.classList.toggle("bg-elevated", isActive);
      link.classList.toggle("text-ink", isActive);
      link.classList.toggle("text-muted", !isActive);
      link.classList.toggle("hover:bg-elevated/60", !isActive);
      link.classList.toggle("hover:text-ink", !isActive);
      if (isActive) link.setAttribute("aria-current", "true");
      else link.removeAttribute("aria-current");
    }

    var mobileLinks = document.querySelectorAll("[data-mobile-link]");
    for (var j = 0; j < mobileLinks.length; j++) {
      var mobileLink = mobileLinks[j];
      var mobileActive = mobileLink.getAttribute("data-section") === sectionId;
      mobileLink.classList.toggle("text-accent", mobileActive);
      mobileLink.classList.toggle("text-ink", !mobileActive);
      mobileLink.classList.toggle("hover:text-accent", !mobileActive);
      if (mobileActive) mobileLink.setAttribute("aria-current", "true");
      else mobileLink.removeAttribute("aria-current");
    }
  }

  function initScrollSpy() {
    if (state.spyObserver) {
      state.spyObserver.disconnect();
      state.spyObserver = null;
    }
    if (typeof IntersectionObserver === "undefined") return;

    var ids = ["home"];
    var desktopLinks = document.querySelectorAll("[data-nav-link]");
    for (var i = 0; i < desktopLinks.length; i++) {
      var section = desktopLinks[i].getAttribute("data-section");
      if (section && ids.indexOf(section) === -1) ids.push(section);
    }

    var targets = [];
    for (var j = 0; j < ids.length; j++) {
      var element = document.getElementById(ids[j]);
      if (element) targets.push(element);
    }
    if (targets.length === 0) return;

    state.spyObserver = new IntersectionObserver(
      function (entries) {
        var current = null;
        for (var k = 0; k < entries.length; k++) {
          if (entries[k].isIntersecting) {
            current = entries[k];
            break;
          }
        }
        if (!current) return;
        var id = current.target.id;
        applyActiveSection(id === "home" ? "" : id);
      },
      { rootMargin: "-38% 0px -54% 0px", threshold: 0 }
    );

    for (var t = 0; t < targets.length; t++) state.spyObserver.observe(targets[t]);
  }

  /* ------------------------------ Reveals --------------------------------- */

  function initReveal() {
    if (state.revealObserver) {
      state.revealObserver.disconnect();
      state.revealObserver = null;
    }
    if (state.revealMutationObserver) {
      state.revealMutationObserver.disconnect();
      state.revealMutationObserver = null;
    }
    state.observedReveals = new WeakSet();

    var reduceMotion =
      (typeof window.matchMedia === "function" &&
        window.matchMedia("(prefers-reduced-motion: reduce)").matches) ||
      typeof IntersectionObserver === "undefined";

    var observer = null;
    if (!reduceMotion) {
      observer = new IntersectionObserver(
        function (entries) {
          for (var i = 0; i < entries.length; i++) {
            var entry = entries[i];
            if (entry.isIntersecting) {
              entry.target.classList.add("is-visible");
              observer.unobserve(entry.target);
            }
          }
        },
        { threshold: 0.12, rootMargin: "0px 0px -6% 0px" }
      );
      state.revealObserver = observer;
    }

    function observe(element) {
      if (!element || !element.classList || !element.classList.contains("reveal")) return;
      if (state.observedReveals.has(element)) return;
      state.observedReveals.add(element);
      if (reduceMotion) {
        element.classList.add("is-visible");
        return;
      }
      observer.observe(element);
    }

    function scan(root) {
      if (!root || (root.nodeType !== 1 && root.nodeType !== 9)) return;
      if (root.nodeType === 1 && root.classList.contains("reveal")) {
        observe(root);
        return;
      }
      if (!root.querySelectorAll) return;
      var nodes = root.querySelectorAll(".reveal");
      for (var i = 0; i < nodes.length; i++) observe(nodes[i]);
    }

    scan(document);

    /* Re-scan nodes created later by Blazor (e.g. after filtering certifications). */
    if ("MutationObserver" in window) {
      state.revealMutationObserver = new MutationObserver(function (mutations) {
        for (var m = 0; m < mutations.length; m++) {
          var added = mutations[m].addedNodes;
          for (var n = 0; n < added.length; n++) {
            var node = added[n];
            if (node && node.nodeType === 1) scan(node);
          }
        }
      });
      state.revealMutationObserver.observe(document.body, { childList: true, subtree: true });
    }
  }

  /* ---------------------------- Global listeners -------------------------- */

  function bindGlobals() {
    if (state.globalsBound) return;
    state.globalsBound = true;

    document.addEventListener("click", function (event) {
      var target = event.target && event.target.nodeType === 1 ? event.target : null;
      if (!target) return;

      var themeToggle = target.closest("[data-theme-toggle]");
      if (themeToggle) {
        applyTheme(!document.documentElement.classList.contains("dark"));
        return;
      }

      var copyButton = target.closest(".copy-btn");
      if (copyButton) {
        handleCopy(copyButton);
      }
    });

    window.addEventListener("keydown", function (event) {
      if (event.key === "Escape" && state.menuOpen) closeMenu({ restoreFocus: true });
    });

    if (typeof window.matchMedia === "function") {
      var desktopQuery = window.matchMedia("(min-width: 1280px)");
      var onBreakpointChange = function (query) {
        if (query.matches) closeMenu();
      };
      if (desktopQuery.addEventListener) desktopQuery.addEventListener("change", onBreakpointChange);
      else if (desktopQuery.addListener) desktopQuery.addListener(onBreakpointChange);
    }
  }

  /* ------------------------------- Boot ----------------------------------- */

  function initPage() {
    if (state.menuOpen) {
      state.menuOpen = false;
      document.body.style.overflow = state.previousOverflow || "";
    }
    bindGlobals();
    initMenu();
    initScrollSpy();
    initReveal();
  }

  site.refresh = initPage;

  if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", initPage);
  } else {
    initPage();
  }

  /* Blazor enhanced navigation (if ever used) replaces the page content without a reload,
     so re-run the page-level wiring once the framework is available. */
  window.addEventListener("load", function () {
    if (window.Blazor && typeof window.Blazor.addEventListener === "function") {
      window.Blazor.addEventListener("enhancedload", initPage);
    }
  });
})();
