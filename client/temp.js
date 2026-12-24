//LocalStorage ניקוי 
function cleanLocalStorage() {
  localStorage.clear();
}
//כניסת משתמש
function sendRequest() {
  //שליפת השם לשליחה
  let name = document.querySelector("#name").value;
  let password = document.querySelector("#password").value;
  let lastname = document.querySelector("#lastname").value;
  if (temp(lastname, password, name)) {
    //יצירת קריאה חדשה

    let req = new XMLHttpRequest();
    //פתיחת קריאה חדשה - סוג וכתובת
    //הסיסמה נשלחת בגוף הבקשה (POST) ולא בכתובת
    req.open('post', 'https://localhost:44321/api/worker/Login', true);
    req.setRequestHeader('Content-Type', 'application/json');
    //שליחת הבקשה
    req.send(JSON.stringify({ Password: password, FirstName: name, LastName: lastname }));
    //req.responseText קבלת התשובה למשתנה
    req.onload = function () {
      //הדפסת התשובה על המסך
      let str = req.responseText.substring(1, req.responseText.length - 1);
      let arr = str.split(' ');
      if (arr[1] == "1") {
        localStorage.setItem("id", "" + arr[0])
        alert("hello to " + name + " " + lastname);
        window.location.href = "worker.html"

      }
      else
        if (arr[1] == "2") {
          localStorage.setItem("id", "" + arr[0])
          alert("hello to " + name + " " + lastname);
          window.location.href = "index.html"
        }
        else
          if (arr[1] == "3") {
            localStorage.setItem("id", "" + arr[0])
            window.location.href = "manager.html"
          }
          else {
            alert("המשתמש לא קיים במאגר!")
            window.location.href = "index.html"
          }
    }
  }
}
function temp() {
  var fullName = document.getElementById("name").value;
  var lastName = document.getElementById("lastname").value;
  var password = document.getElementById("password").value;

  if (fullName === "" || lastName === "" || password === "") {
    alert("Please fill in all the fields");
    return false;
  } else {
    return true;
  }
}
//פונקציית עזר
function flag() {
  return false
}
function Customer() {
  this.Id = ''
  this.Firstname = ''
  this.Lastname = ''
  this.phone = ''
  this.password = ''
  this.gmail = ''
  this.City = ''
  this.Address = ''
  this.Club_number = ''
  this.credits
  this.birthDate
}