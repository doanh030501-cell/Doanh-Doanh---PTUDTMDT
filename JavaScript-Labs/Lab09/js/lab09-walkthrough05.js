window.addEventListener("load", function() {
    var divs = document.querySelectorAll(".movingDiv");
    for (var i = 0; i < divs.length; i++) {
        divs[i].addEventListener("mouseover", function() {
            alert("triggered by " + this.id);
        });
    }
});
