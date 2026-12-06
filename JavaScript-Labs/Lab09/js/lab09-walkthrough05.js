window.addEventListener("load", function() {
    var divs = document.querySelectorAll(".movingDiv");
    for (i = 0; i < divs.length; i++) {
        divs[i].addEventListener("mouseover", function(e) {
            alert("triggered by " + e.target.id);
        });
    }
});
