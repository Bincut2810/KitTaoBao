/*!
 * KitTaoBao — admin.js
 * Vanilla JS helpers scoped to the admin console: kanban drag/drop, tabs,
 * image preview, settings toggles. Depends on site.js (KTB namespace) for
 * toast/jsonFetch helpers.
 */
(function (window, document) {
  "use strict";

  var KTB = window.KTB || {};

  /* ---------------------------------------------------------------------
   * Tabs — [data-tabs] wraps [data-tab-btn="key"] and [data-tab-panel="key"]
   * ------------------------------------------------------------------- */
  function initTabs() {
    document.querySelectorAll("[data-tabs]").forEach(function (wrap) {
      var btns = wrap.querySelectorAll("[data-tab-btn]");
      var panels = wrap.querySelectorAll("[data-tab-panel]");

      function activate(key) {
        btns.forEach(function (b) {
          b.classList.toggle("active", b.getAttribute("data-tab-btn") === key);
        });
        panels.forEach(function (p) {
          p.classList.toggle("active", p.getAttribute("data-tab-panel") === key);
        });
      }

      btns.forEach(function (b) {
        b.addEventListener("click", function () {
          activate(b.getAttribute("data-tab-btn"));
        });
      });

      if (btns.length) activate(btns[0].getAttribute("data-tab-btn"));
    });
  }

  /* ---------------------------------------------------------------------
   * Image preview for file inputs — [data-image-preview] input with
   * [data-preview-target] pointing to a container to render <img> previews.
   * ------------------------------------------------------------------- */
  function initImagePreview() {
    document.querySelectorAll("[data-image-preview]").forEach(function (input) {
      input.addEventListener("change", function () {
        var targetSelector = input.getAttribute("data-preview-target");
        var target = targetSelector ? document.querySelector(targetSelector) : null;
        if (!target) return;
        target.innerHTML = "";
        Array.prototype.forEach.call(input.files || [], function (file) {
          var reader = new FileReader();
          reader.onload = function (e) {
            var item = document.createElement("div");
            item.className = "image-preview-item";
            var img = document.createElement("img");
            img.src = e.target.result;
            item.appendChild(img);
            target.appendChild(item);
          };
          reader.readAsDataURL(file);
        });
      });
    });
  }

  /* ---------------------------------------------------------------------
   * Kanban drag & drop — cards with draggable=true + data-order-id,
   * columns with [data-kanban-status]. Posts to data-kanban-endpoint.
   * ------------------------------------------------------------------- */
  function initKanban() {
    var board = document.querySelector("[data-kanban-board]");
    if (!board) return;
    var endpoint = board.getAttribute("data-kanban-endpoint");

    var dragged = null;

    board.querySelectorAll(".kanban-card").forEach(function (card) {
      card.addEventListener("dragstart", function () {
        dragged = card;
        card.classList.add("dragging");
      });
      card.addEventListener("dragend", function () {
        card.classList.remove("dragging");
        dragged = null;
      });
    });

    board.querySelectorAll(".kanban-col-body").forEach(function (col) {
      col.addEventListener("dragover", function (e) {
        e.preventDefault();
        col.classList.add("drag-over");
      });
      col.addEventListener("dragleave", function () {
        col.classList.remove("drag-over");
      });
      col.addEventListener("drop", function (e) {
        e.preventDefault();
        col.classList.remove("drag-over");
        if (!dragged) return;

        var orderId = dragged.getAttribute("data-order-id");
        var fromStatus = dragged.getAttribute("data-status");
        var toStatus = col.getAttribute("data-kanban-status");
        if (fromStatus === toStatus) return;

        var placeholder = dragged;
        col.appendChild(placeholder);

        KTB.jsonFetch(endpoint, {
          body: JSON.stringify({ orderId: orderId, newStatus: toStatus })
        })
          .then(function () {
            placeholder.setAttribute("data-status", toStatus);
            KTB.toast("Đã cập nhật trạng thái đơn hàng.", "success");
          })
          .catch(function (err) {
            KTB.toast((err && err.message) || "Không thể chuyển trạng thái đơn hàng.", "error");
            window.location.reload();
          });
      });
    });
  }

  /* ---------------------------------------------------------------------
   * Auto-submit filter selects on admin list pages
   * ------------------------------------------------------------------- */
  function initAutoSubmitFilters() {
    document.querySelectorAll("[data-autosubmit]").forEach(function (el) {
      el.addEventListener("change", function () {
        el.form && el.form.submit();
      });
    });
  }

  function init() {
    initTabs();
    initImagePreview();
    initKanban();
    initAutoSubmitFilters();
  }

  window.KTB = KTB;
  if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", init);
  } else {
    init();
  }
})(window, document);
