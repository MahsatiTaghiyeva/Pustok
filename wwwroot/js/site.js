(function ($) {
    if (!$ || !$.fn || !$.fn.slick) return;

    function refreshVisibleSliders(container) {
        $(container).find('.sb-slick-slider.slick-initialized').each(function () {
            $(this).slick('setPosition');
        });
    }

    $(function () {
        // The Pustok script initializes tab carousels while inactive panes have zero width.
        // Recalculate the carousel after Bootstrap makes the pane visible.
        $(document).on('shown.bs.tab', '.sb-custom-tab [data-bs-toggle="tab"]', function (event) {
            var target = event.target.getAttribute('data-bs-target') || event.target.getAttribute('href');
            if (!target || target.charAt(0) !== '#') return;
            var pane = document.querySelector(target);
            if (pane) window.requestAnimationFrame(function () { refreshVisibleSliders(pane); });
        });

        window.requestAnimationFrame(function () { refreshVisibleSliders(document); });
    });
})(window.jQuery);
