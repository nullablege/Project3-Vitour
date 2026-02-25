;(function ($) {
    "use strict";

    function normalizeCulture(value) {
        if (!value) {
            return "";
        }

        return value.toString().trim().toLowerCase().split("-")[0];
    }

    function getReturnUrl() {
        return window.location.pathname + window.location.search + window.location.hash;
    }

    function bindCultureSwitcher() {
        $(document).on("click", "[data-culture-container] .nice-select .option:not(.disabled)", function () {
            var $option = $(this);
            var $container = $option.closest("[data-culture-container]");
            var $dropdown = $option.closest(".nice-select");

            var selectedCulture = normalizeCulture($option.data("culture") || $option.data("value"));
            if (!selectedCulture) {
                return;
            }

            var activeCulture = normalizeCulture($dropdown.attr("data-active-culture"));
            if (activeCulture === selectedCulture) {
                return;
            }

            $dropdown.attr("data-active-culture", selectedCulture);

            var setUrl = $container.attr("data-culture-set-url") || "/Culture/Set";
            var separator = setUrl.indexOf("?") >= 0 ? "&" : "?";
            var targetUrl = setUrl +
                separator +
                "culture=" + encodeURIComponent(selectedCulture) +
                "&returnUrl=" + encodeURIComponent(getReturnUrl());

            window.location.href = targetUrl;
        });
    }

    $(bindCultureSwitcher);
})(jQuery);
