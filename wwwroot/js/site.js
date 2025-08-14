// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Scroll to top functionality
$(document).ready(function () {
    // Get the button
    let scrollToTopBtn = $("#scrollToTopBtn");

    // When the user scrolls down 20px from the top of the document, show the button
    $(window).scroll(function () {
        if ($(this).scrollTop() > 20) {
            scrollToTopBtn.fadeIn();
        } else {
            scrollToTopBtn.fadeOut();
        }
    });

    // When the user clicks on the button, scroll to the top of the document
    scrollToTopBtn.click(function () {
        $("html, body").animate({ scrollTop: 0 }, 300);
    });
});

// Initialize Swiper Sliders
function initializeSwiper() {
    // Product Sliders (for homepage)
    document.querySelectorAll('.product-slider-container').forEach(container => {
        const slider = container.querySelector('.product-slider');
        if (slider) {
            new Swiper(slider, {
                loop: false,
                slidesPerView: 1,
                spaceBetween: 10,
                navigation: {
                    nextEl: slider.querySelector('.swiper-button-next'),
                    prevEl: slider.querySelector('.swiper-button-prev'),
                },
                pagination: {
                    el: slider.querySelector('.swiper-pagination'),
                    clickable: true,
                },
                breakpoints: {
                    576: {
                        slidesPerView: 2,
                        spaceBetween: 20
                    },
                    768: {
                        slidesPerView: 3,
                        spaceBetween: 20
                    },
                    1200: {
                        slidesPerView: 4,
                        spaceBetween: 30
                    }
                }
            });
        }
    });

    // Category Bar Slider
    const categoryBar = document.querySelector('.category-bar-slider');
    if (categoryBar) {
        new Swiper(categoryBar, {
            slidesPerView: 'auto',
            spaceBetween: 10,
            navigation: {
                nextEl: '.swiper-button-next',
                prevEl: '.swiper-button-prev',
            },
        });
    }
}

// Initial call
initializeSwiper();
