window.nookletCategoryCarousel = {
    scroll: function (element, direction) {
        if (!element) {
            return;
        }

        const scrollAmount = Math.min(
            element.clientWidth * 0.75,
            500
        );

        element.scrollBy({
            left: direction * scrollAmount,
            behavior: "smooth"
        });
    }
};