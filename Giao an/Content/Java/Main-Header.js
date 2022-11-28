var Header = document.getElementById("Header-Part");
var Menu = document.getElementById("Menu-bar");

window.onscroll = function () {
    if (window.pageYOffset >= Menu.offsetTop) {
        Header.classList.add("sticky");
    }
    else {
        Header.classList.remove("sticky")
    }
}