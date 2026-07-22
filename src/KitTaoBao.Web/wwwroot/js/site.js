/*!
 * KitTaoBao — site.js
 * Vanilla JS helpers: toasts, mobile nav, countdown, cart AJAX, copy-to-clipboard.
 * No jQuery / Bootstrap. Alpine.js (if present) is used only for tiny declarative bits.
 */
(function (window, document) {
  "use strict";

  var KTB = window.KTB || {};

  /* ---------------------------------------------------------------------
   * CSRF helper
   * ------------------------------------------------------------------- */
  function csrfToken() {
    var meta = document.querySelector('meta[name="csrf-token"]');
    return meta ? meta.getAttribute("content") : "";
  }
  KTB.csrfToken = csrfToken;

  function jsonFetch(url, options) {
    options = options || {};
    var headers = Object.assign(
      {
        "Content-Type": "application/json",
        "X-CSRF-TOKEN": csrfToken(),
        "X-Requested-With": "XMLHttpRequest"
      },
      options.headers || {}
    );
    return fetch(url, Object.assign({ method: "POST", credentials: "same-origin" }, options, { headers: headers })).then(
      function (res) {
        return res.json().then(function (data) {
          if (!res.ok) {
            throw data;
          }
          return data;
        });
      }
    );
  }
  KTB.jsonFetch = jsonFetch;

  /* ---------------------------------------------------------------------
   * Toasts
   * ------------------------------------------------------------------- */
  function ensureToastContainer() {
    var el = document.getElementById("toast-container");
    if (!el) {
      el = document.createElement("div");
      el.id = "toast-container";
      document.body.appendChild(el);
    }
    return el;
  }

  function toast(message, type, duration) {
    if (!message) return;
    type = type || "info";
    duration = duration || 4200;
    var container = ensureToastContainer();
    var el = document.createElement("div");
    el.className = "toast " + type;
    el.innerHTML =
      '<span aria-hidden="true">' + iconFor(type) + "</span><span>" + escapeHtml(message) + "</span>";
    container.appendChild(el);
    window.setTimeout(function () {
      el.classList.add("leaving");
      window.setTimeout(function () {
        el.remove();
      }, 220);
    }, duration);
  }
  KTB.toast = toast;

  function iconFor(type) {
    if (type === "success") return "&#10003;";
    if (type === "error") return "&#33;";
    return "&#8226;";
  }

  function escapeHtml(str) {
    var div = document.createElement("div");
    div.textContent = str;
    return div.innerHTML;
  }

  function initFlashMessages() {
    var flash = document.getElementById("flash-data");
    if (!flash) return;
    var success = flash.getAttribute("data-success");
    var error = flash.getAttribute("data-error");
    if (success) toast(success, "success");
    if (error) toast(error, "error");
  }

  /* ---------------------------------------------------------------------
   * Mobile navigation drawer
   * ------------------------------------------------------------------- */
  function initMobileNav() {
    var drawer = document.getElementById("mobile-drawer");
    var openBtn = document.getElementById("mobile-nav-open");
    var closeBtn = document.getElementById("mobile-nav-close");
    var backdrop = drawer ? drawer.querySelector(".mobile-drawer-backdrop") : null;
    if (!drawer || !openBtn) return;

    function open() {
      drawer.classList.add("open");
      document.body.style.overflow = "hidden";
    }
    function close() {
      drawer.classList.remove("open");
      document.body.style.overflow = "";
    }
    openBtn.addEventListener("click", open);
    if (closeBtn) closeBtn.addEventListener("click", close);
    if (backdrop) backdrop.addEventListener("click", close);
    drawer.querySelectorAll("a").forEach(function (a) {
      a.addEventListener("click", close);
    });
  }

  /* ---------------------------------------------------------------------
   * Admin sidebar toggle (mobile)
   * ------------------------------------------------------------------- */
  function initAdminSidebar() {
    var sidebar = document.getElementById("admin-sidebar");
    var overlay = document.getElementById("admin-overlay");
    var openBtn = document.getElementById("admin-sidebar-open");
    if (!sidebar || !openBtn) return;

    function open() {
      sidebar.classList.add("open");
      if (overlay) overlay.classList.add("open");
    }
    function close() {
      sidebar.classList.remove("open");
      if (overlay) overlay.classList.remove("open");
    }
    openBtn.addEventListener("click", open);
    if (overlay) overlay.addEventListener("click", close);
  }

  /* ---------------------------------------------------------------------
   * Countdown timers — data-countdown-expires="ISO8601"
   * ------------------------------------------------------------------- */
  function initCountdowns() {
    var nodes = document.querySelectorAll("[data-countdown-expires]");
    if (!nodes.length) return;

    nodes.forEach(function (node) {
      var expires = new Date(node.getAttribute("data-countdown-expires")).getTime();
      var minEl = node.querySelector("[data-cd-min]");
      var secEl = node.querySelector("[data-cd-sec]");

      function tick() {
        var diff = expires - Date.now();
        if (diff <= 0) {
          if (minEl) minEl.textContent = "00";
          if (secEl) secEl.textContent = "00";
          node.classList.add("expired");
          node.dispatchEvent(new CustomEvent("countdown:expired", { bubbles: true }));
          window.clearInterval(timer);
          return;
        }
        var totalSec = Math.floor(diff / 1000);
        var m = Math.floor(totalSec / 60);
        var s = totalSec % 60;
        if (minEl) minEl.textContent = String(m).padStart(2, "0");
        if (secEl) secEl.textContent = String(s).padStart(2, "0");
      }

      tick();
      var timer = window.setInterval(tick, 1000);
    });
  }

  /* ---------------------------------------------------------------------
   * Copy to clipboard
   * ------------------------------------------------------------------- */
  function initCopyButtons() {
    document.querySelectorAll("[data-copy]").forEach(function (btn) {
      btn.addEventListener("click", function () {
        var value = btn.getAttribute("data-copy");
        var targetSelector = btn.getAttribute("data-copy-target");
        if (targetSelector) {
          var target = document.querySelector(targetSelector);
          if (target) value = target.textContent.trim();
        }
        if (!value) return;
        navigator.clipboard
          .writeText(value)
          .then(function () {
            toast("Đã sao chép: " + value, "success", 2200);
          })
          .catch(function () {
            toast("Không thể sao chép, vui lòng thử lại.", "error");
          });
      });
    });
  }

  /* ---------------------------------------------------------------------
   * Cart AJAX helpers
   * ------------------------------------------------------------------- */
  function updateCartBadges(count) {
    document.querySelectorAll("[data-cart-count]").forEach(function (el) {
      el.textContent = count;
      el.style.display = count > 0 ? "" : "none";
    });
  }
  KTB.updateCartBadges = updateCartBadges;

  function addToCart(productId, quantity, btn) {
    quantity = quantity || 1;
    if (btn) {
      btn.disabled = true;
      btn.dataset.originalText = btn.textContent;
      btn.textContent = "Đang thêm...";
    }
    return jsonFetch("/cart?handler=Add", {
      body: JSON.stringify({ productId: productId, quantity: quantity })
    })
      .then(function (data) {
        updateCartBadges(data.itemCount);
        toast("Đã thêm vào giỏ hàng.", "success");
        return data;
      })
      .catch(function () {
        toast("Không thể thêm sản phẩm vào giỏ hàng.", "error");
      })
      .finally(function () {
        if (btn) {
          btn.disabled = false;
          btn.textContent = btn.dataset.originalText || "Thêm vào giỏ";
        }
      });
  }
  KTB.addToCart = addToCart;

  function initQuickAddButtons() {
    document.querySelectorAll("[data-add-to-cart]").forEach(function (btn) {
      btn.addEventListener("click", function (e) {
        e.preventDefault();
        var productId = btn.getAttribute("data-add-to-cart");
        var qtyInput = document.querySelector(btn.getAttribute("data-qty-input") || "");
        var qty = qtyInput ? parseInt(qtyInput.value, 10) || 1 : 1;
        addToCart(productId, qty, btn);
      });
    });
  }

  /* ---------------------------------------------------------------------
   * Quantity steppers (Cart page, product details)
   * ------------------------------------------------------------------- */
  function initQtyStepper() {
    document.querySelectorAll("[data-qty-stepper]").forEach(function (wrap) {
      var input = wrap.querySelector("input");
      var dec = wrap.querySelector("[data-qty-dec]");
      var inc = wrap.querySelector("[data-qty-inc]");
      if (!input) return;
      var min = parseInt(input.getAttribute("min") || "1", 10);
      var max = parseInt(input.getAttribute("max") || "99", 10);

      function setVal(v) {
        v = Math.max(min, Math.min(max, v));
        input.value = v;
        input.dispatchEvent(new Event("change", { bubbles: true }));
      }
      if (dec) dec.addEventListener("click", function () {
        setVal((parseInt(input.value, 10) || min) - 1);
      });
      if (inc) inc.addEventListener("click", function () {
        setVal((parseInt(input.value, 10) || min) + 1);
      });
    });
  }

  /* ---------------------------------------------------------------------
   * Confirm dialogs for destructive actions
   * ------------------------------------------------------------------- */
  function initConfirmActions() {
    document.querySelectorAll("[data-confirm]").forEach(function (el) {
      el.addEventListener("submit", function (e) {
        var msg = el.getAttribute("data-confirm");
        if (!window.confirm(msg)) {
          e.preventDefault();
        }
      });
      el.addEventListener("click", function (e) {
        if (el.tagName === "FORM") return;
        var msg = el.getAttribute("data-confirm");
        if (!window.confirm(msg)) {
          e.preventDefault();
        }
      });
    });
  }

  /* ---------------------------------------------------------------------
   * Auto-fade skeleton loaders once images/content settle
   * ------------------------------------------------------------------- */
  function initSkeletons() {
    document.querySelectorAll("[data-skeleton-wrap]").forEach(function (wrap) {
      var skeleton = wrap.querySelector(".skeleton");
      var content = wrap.querySelector("[data-skeleton-content]");
      if (!skeleton || !content) return;
      window.setTimeout(function () {
        skeleton.style.display = "none";
        content.style.display = "";
      }, 260);
    });
  }

  /* ---------------------------------------------------------------------
   * Header scroll shadow
   * ------------------------------------------------------------------- */
  function initHeaderScroll() {
    var header = document.querySelector(".site-header");
    if (!header) return;
    window.addEventListener("scroll", function () {
      if (window.scrollY > 12) header.style.boxShadow = "0 12px 30px -20px rgba(0,0,0,0.9)";
      else header.style.boxShadow = "none";
    });
  }

  /* ---------------------------------------------------------------------
   * Modal helper — [data-modal-open="#id"] / [data-modal-close]
   * ------------------------------------------------------------------- */
  function initModals() {
    document.querySelectorAll("[data-modal-open]").forEach(function (btn) {
      btn.addEventListener("click", function () {
        var target = document.querySelector(btn.getAttribute("data-modal-open"));
        if (target) target.classList.add("open");
      });
    });
    document.querySelectorAll("[data-modal-close]").forEach(function (btn) {
      btn.addEventListener("click", function () {
        var backdrop = btn.closest(".modal-backdrop");
        if (backdrop) backdrop.classList.remove("open");
      });
    });
  }

  /* ---------------------------------------------------------------------
   * Init
   * ------------------------------------------------------------------- */
  function init() {
    initFlashMessages();
    initMobileNav();
    initAdminSidebar();
    initCountdowns();
    initCopyButtons();
    initQuickAddButtons();
    initQtyStepper();
    initConfirmActions();
    initSkeletons();
    initHeaderScroll();
    initModals();
  }

  window.KTB = KTB;
  if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", init);
  } else {
    init();
  }
})(window, document);
