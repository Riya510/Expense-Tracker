(function () {
    var key = "expensoo-theme";
    var saved = localStorage.getItem(key) || "light";
    document.documentElement.setAttribute("data-theme", saved);

    document.addEventListener("click", function (event) {
        var toggle = event.target.closest("[data-theme-toggle]");
        if (toggle) {
            var next = document.documentElement.getAttribute("data-theme") === "dark" ? "light" : "dark";
            document.documentElement.setAttribute("data-theme", next);
            localStorage.setItem(key, next);
            toggle.textContent = next === "dark" ? "\u2600" : "\u263E";
            toggle.title = next === "dark" ? "Switch to light theme" : "Switch to dark theme";
        }

        var menu = event.target.closest("[data-menu-toggle]");
        if (menu) {
            var sidebar = document.getElementById("sidebar");
            var backdrop = document.getElementById("sidebarBackdrop");
            if (sidebar) {
                var isOpen = sidebar.classList.toggle("open");
                if (backdrop) backdrop.classList.toggle("open", isOpen);
            }
        }

        var closeBtn = event.target.closest("[data-menu-close], #sidebarBackdrop");
        if (closeBtn) {
            var sb = document.getElementById("sidebar");
            var bd = document.getElementById("sidebarBackdrop");
            if (sb) sb.classList.remove("open");
            if (bd) bd.classList.remove("open");
        }
    });

    document.addEventListener("keydown", function (event) {
        if (event.key === "Escape") {
            var sb = document.getElementById("sidebar");
            var bd = document.getElementById("sidebarBackdrop");
            if (sb) sb.classList.remove("open");
            if (bd) bd.classList.remove("open");
        }
    });

    document.addEventListener("DOMContentLoaded", function () {
        var toggle = document.querySelector("[data-theme-toggle]");
        if (toggle) {
            var isDark = document.documentElement.getAttribute("data-theme") === "dark";
            toggle.textContent = isDark ? "\u2600" : "\u263E";
            toggle.title = isDark ? "Switch to light theme" : "Switch to dark theme";
        }

        var tables = document.querySelectorAll("table.data");
        tables.forEach(function (tbl) {
            if (!tbl.parentElement || (!tbl.parentElement.classList.contains("table-wrap") && !tbl.parentElement.classList.contains("table-responsive"))) {
                var wrap = document.createElement("div");
                wrap.className = "table-wrap";
                tbl.parentNode.insertBefore(wrap, tbl);
                wrap.appendChild(tbl);
            }
        });

        renderCharts();
    });

    window.confirmDelete = function () {
        return confirm("Delete this record? Totals and balance will be recalculated.");
    };

    function getControl(id) {
        return document.getElementById(id) ||
               document.querySelector("[id$='_" + id + "']") ||
               document.querySelector("[name$='$" + id + "']") ||
               document.querySelector("[name='" + id + "']");
    }

    window.validateExpenseForm = function () {
        var amount = getControl("txtAmount");
        var category = getControl("ddlCategory");
        var date = getControl("txtDate");
        var pay = getControl("ddlPayment");
        var merchant = getControl("txtMerchant");
        var box = document.getElementById("clientError");
        var message = "";

        [amount, category, date, pay, merchant].forEach(function (el) {
            if (el) el.classList.remove("is-invalid");
        });

        var value = amount ? parseFloat(amount.value) : NaN;
        if (!amount || amount.value.trim() === "" || isNaN(value) || value <= 0) {
            message = "Amount must be a number greater than zero.";
            if (amount) amount.classList.add("is-invalid");
        } else if (!category || !category.value) {
            message = "Select an expense category.";
            category.classList.add("is-invalid");
        } else if (!date || !date.value || isNaN(Date.parse(date.value))) {
            message = "Enter a valid expense date.";
            date.classList.add("is-invalid");
        } else if (!pay || !pay.value) {
            message = "Select a payment method.";
            pay.classList.add("is-invalid");
        } else if (merchant && merchant.value.trim() === "") {
            message = "Merchant name is required.";
            merchant.classList.add("is-invalid");
        }

        if (message) {
            if (box) {
                box.hidden = false;
                box.textContent = message + " Correct the highlighted field and submit again.";
            }
            return false;
        }
        if (box) box.hidden = true;
        return true;
    };

    function renderCharts() {
        var charts = window.expensooCharts || window.EXPENSOO_CHARTS;
        if (typeof Chart === "undefined" || !charts) return;
        Chart.defaults.font.family = "Outfit, Segoe UI, sans-serif";
        Chart.defaults.color = getComputedStyle(document.documentElement).getPropertyValue("--muted") || "#5d7178";

        charts.forEach(function (item) {
            var canvas = document.getElementById(item.id);
            if (!canvas) return;
            new Chart(canvas, {
                type: item.type,
                data: item.data,
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: { legend: { position: "bottom" } },
                    scales: item.type === "doughnut" ? {} : { y: { beginAtZero: true } }
                }
            });
        });
    }
})();
