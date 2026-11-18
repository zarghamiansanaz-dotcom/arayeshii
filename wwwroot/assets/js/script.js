var $window = $(window);
var $root = $('html, body');

$(document).ready(function () {

    "use strict";
    //slideTog();
    //owlCarousel();
});

$window.on("load", (function () {

    "use strict";
    checkPosition();
}));

function checkPosition() {

    "use strict";
    if (window.matchMedia('(max-width: 767px)').matches) {
        $('.main-menu .container ul').css('display', 'none');
    } else {
        $('.main-menu .container ul').css('display', 'block');
    }
}

/*function slideTog() {
    $('.main-menu .container > span').on("click", function () {
        $('.main-menu .container ul').slideToggle();
    });
    $('.main-menu .container > ul > li').on("click", function () {
        $(this).find('ul').slideToggle();
    });
}*/


/*function owlCarousel() {
    $("#slider-one").owlCarousel({
        slideSpeed: 300,
        paginationSpeed: 400,
        singleItem: true,
        items: 1,
        autoplay: 500,
        center: true,
        autoplayHoverPause: true,
        loop: true,
        navText: [
            "<i class='fa fa-caret-left'></i>",
            "<i class='fa fa-caret-right'></i>"
        ]
    });

    var owl = $("#slider-one");
    $(".next").on("click", function () {
        owl.trigger('owl.next');
    });
    $(".prev").on("click", function () {
        owl.trigger('owl.prev');
    });
}*/