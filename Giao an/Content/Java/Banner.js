let turn = 0;
var time;
showBanner(turn);



function showBanner(input) {
    let i;
    let slide = document.getElementsByClassName("Banner");
    let dot = document.getElementsByClassName("dot");

    console.log(turn);

    if (turn < 0) {
        turn = slide.length-1;
    }

    if (turn >= slide.length) {
        turn = 0;
    }


    for (i = 0; i < slide.length; i++) {
        slide[i].style.display = "none";
    }


    for (i = 0; i < dot.length; i++) {
        dot[i].className = dot[i].className.replace("active", "");
    }

    turn++;
    slide[turn - 1].style.display = "block";
    dot[turn - 1].className += " active";

    time = setTimeout(showBanner, 2000);
}
function PlusBanner(input) {
    window.clearTimeout(time);
    showBanner(turn += input - 1);
}

function CurrentBanner(input) {
    window.clearTimeout(time);
    showBanner(turn = input - 1);
}

