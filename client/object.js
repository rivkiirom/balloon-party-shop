
// מצגת אוטומטית - שנה תמונה כל 3 שניות
var myIndex = 0;
carousel();

function carousel() {
  var i;
  var x = document.getElementsByClassName("mySlides");
  for (i = 0; i < x.length; i++) {
    x[i].style.display = "none";
  }
  myIndex++;
  if (myIndex > x.length) { myIndex = 1 }
  x[myIndex - 1].style.display = "block";
  setTimeout(carousel, 3000);
}
var i = 0;
var txt = 'Lorem ipsum typing effect!'; /* הטקסט */
var speed = 50; /* מהירות/משך ההשפעה באלפיות שניות */

var i = 0;
var txt = 'Lorem ipsum typing effect!'; /* הטקסט */
var speed = 50; /*מהירות/משך ההשפעה באלפיות שניות*/

function typeWriter() {

  if (i < txt.length) {
    document.getElementById("demo").innerHTML += txt.charAt(i);
    i++;
    setTimeout(typeWriter, speed);
  }
}
// קבל את הכפתור:
let mybutton = document.getElementById("myBtn");

// כאשר המשתמש גולל למטה 20 פיקסלים מהחלק העליון של המסמך, הצג את הלחצן
window.onscroll = function () { scrollFunction() };
function scrollFunction() {
  if (document.body.scrollTop > 20 || document.documentElement.scrollTop > 20) {
    mybutton.style.display = "block";
  } else {
    mybutton.style.display = "none";
  }
}
// כאשר המשתמש לוחץ על הכפתור, גלול לראש המסמך
function topFunction() {
  document.body.scrollTop = 0; // For Safari
  document.documentElement.scrollTop = 0; // For Chrome, Firefox, IE and Opera
}
  //קבל את המודל
  var modal = document.getElementById('id01');
  var modal = document.getElementById('id02');
  // כאשר המשתמש לוחץ במקום כלשהו מחוץ למודאל, סגור אותו
  window.onclick = function(event) {
      if (event.target == modal) {
          modal.style.display = "none";
      }
  }