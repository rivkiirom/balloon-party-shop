//לקוח חדש
function sendRequestnewcustomer() {
  //שליפת השם לשליחה
  let name = document.querySelector("#name").value;

  let password = document.querySelector("#password").value;
  let lastname = document.querySelector("#lastname").value;
  let identity = document.querySelector("#identity").value;
  let Address = document.querySelector("#Aaddress").value;
  let City = document.querySelector("#ccity").value;
  let birthDate = document.querySelector("#bbirthDate").value;

  let b = birthDate.substring(0, 4)
  let da = new Date()
  if (b >= da.getFullYear()) {
    alert("השנה לא הגיונית")
  }
  else {
    let phone = document.querySelector("#pphone").value;
    let gmail = document.querySelector("#ggmail").value;
    //יצירת קריאה חדשה
    let req = new XMLHttpRequest();
    //פתיחת קריאה חדשה - סוג וכתובת                                                                                                                        
    req.open('get', 'https://localhost:44321/api/Customer/GetAddNewUser/' + identity + '/' + name + '/' + lastname + '/' + phone + '/' + Address + '/' + City + '/' + password + '/' + gmail + '/' + birthDate, true);
    //שליחת הבקשה
    req.send();
    //req.responseText קבלת התשובה למשתנה
    req.onload = function () {
      if (req.response == 2)
        alert("ייתכן שמספר הזיהוי כבר קיים הראה שגיאה")
      //הדפסת התשובה על המסך
      if (req.response == 0)
        alert("הלקוח לא הצטרף")
      if (req.response == 3)
        alert("הסיסמה כבר קיימת")
      if (req.response != 0 && req.response != 2 && req.response != 3) {
        alert("hello to " + name + " " + lastname)
      }
      window.location.href = "index.html"
    }
  }
  return false;
}
//קבלת לקוחות בתוך טבלה
function GetAllCustomer() {
  document.getElementById('odiv11').innerHTML = "";
  let req = new XMLHttpRequest()
  req.open('get', 'https://localhost:44321/api/Customer/GetAllUsers/', true)
  req.send()
  req.onload = function () {

    users = JSON.parse(req.response);
    console.log(users);
    if (users[0] == null) {
      alert("אין נתונים כרגע");
      return;
    }
    let table = document.createElement('table')
    table.setAttribute('class', 'table table-dark table-bordered table-hover')

    //שורת כותרת
    let r = document.createElement('tr');
    //עמודות כותרת
    let d1 = document.createElement('th');
    d1.innerHTML = "ת.ז."
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "ClubNumber"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "Credits"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "BirthDate"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "FirstName"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "LastName"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "Gmail"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "Phone"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "Address"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "City"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "Password"
    r.appendChild(d1)

    // הוספת שורת כותרת
    table.appendChild(r)

    //שורות תוכן
    for (let i = 0; i < users.length; i++) {
      let r = document.createElement('tr');
      //עמודות תוכן

      let d1 = document.createElement('td');
      d1.innerHTML = users[i].PersonID
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].ClubNumber
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].Credits
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].BirthDate
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].FirstName
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].LastName;
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].Gmail;
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].Phone;
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].Address;
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].City;
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].Password;
      r.appendChild(d1)
      // הוספת שורות תוכן
      table.appendChild(r)
    }
    document.getElementById('odiv11').appendChild(table)
  }

}
//לעדכון לקוח
function UpdateCustomer() {
  let id = localStorage.getItem('id');
  if (id == null) {
    alert("אנא התחבר ולאחר מכן נסה שוב לעדכן פרטים")
    window.location.href = "index.html"
  }
  let req = new XMLHttpRequest();
  req.open('get', 'https://localhost:44321/api/Customer/GetCustomer/' + id, true)
  req.send();
  req.onload = function () {
    if (id != null) {
      if (req.responseText != "null") {
        users = JSON.parse(req.response);
        document.querySelector("#n").value = users.FirstName;
        document.querySelector("#pa").value = users.Password;
        document.querySelector("#l").value = users.LastName;
        document.querySelector("#a").value = users.Address;
        document.querySelector("#c").value = users.City;
        //document.querySelector("#b").value = users.BirthDate.substring(0,10);
        document.querySelector("#pp").value = users.Phone;
        document.querySelector("#g").value = users.Gmail;
      }
      else {
        alert("אינך התחברת כלקוח אנא נסה שוב!")
        window.location.href = "index.html"
      }
    }
  }
  return false;
}
//תקינות קלט
function temp2(gmail, phone, City, Address, identity, lastname, password, name) {

  if (
    name === "" ||
    lastname === "" ||
    gmail === "" ||
    identity === "" ||
    phone === "" ||
    Address === "" ||
    City === "" ||
    password === ""
  ) {
    alert("Please fill in all the fields");
    return false;
  }

  if (!/^[0-9]{10}$/.test(phone)) {
    alert("Phone number should only contain numbers (0-9) and up to 10 digits");
    return false;
  }

  if (password.length > 9) {
    alert("Password should not exceed 9 characters");
    return false;
  }
  if (identity.length > 9) {
    alert("Password should not exceed 9 characters");
    return false;
  }
  return true;
}
//עדכון פרטי הלקוח
function sendUpdatecustomer() {
  //שליפת השם לשליחה
  let name = document.querySelector("#n").value;
  let password = document.querySelector("#pa").value;
  let lastname = document.querySelector("#l").value;
  let identity = localStorage.getItem('id')
  let Address = document.querySelector("#a").value;
  let City = document.querySelector("#c").value;
  let birthDate = "02-09-2000";
  let phone = document.querySelector("#pp").value;
  let gmail = document.querySelector("#g").value;
  if (temp2(gmail, phone, City, Address, identity, lastname, password, name)) {
    //יצירת קריאה ח  
    let req = new XMLHttpRequest();
    //פתיחת קריאה חדשה - סוג וכתובת                                                                                                                                                     
    req.open('get', 'https://localhost:44321/api/Customer/GetUpdateCustomer/' + identity + '/' + name + '/' + lastname + '/' + phone + '/' + Address + '/' + City + '/' + password + '/' + gmail + '/' + birthDate, true);
    //שליחת הבקשה
    req.send();
    //req.responseText קבלת התשובה למשתנה
    req.onload = function () {
      if (req.response == 1)
        //הדפסת התשובה על המסך 
        alert("פרטיך עודכנו בהצלחה!")
      else
        alert("פרטיך לא עודכנו אנא נסה שוב!")
      window.location.href = "index.html"

    }
    return false;
  }
}
//הסרת לקוח
function GetDelateCustomer1() {
  let id = document.querySelector("#idcc").value;
  //  if(id==null)
  //  alert("אנא התחבר ולאחר מכן נסה שוב!")
  //יצירת קריאה ח  
  let req = new XMLHttpRequest();
  //פתיחת קריאה חדשה - סוג וכתובת                                                                                                                                                 
  req.open('get', 'https://localhost:44321/api/Customer/GetDelateCustomer/' + id, true);
  //שליחת הבקשה
  req.send();
  //req.responseText קבלת התשובה למשתנה
  req.onload = function () {
    if (req.response == 0)
      alert("הלקוח לא הוסר קיימת שגיאה")
    //הדפסת התשובה על המסך 
    else
      alert("הלקוח הוסר בהצלחה");
    window.location.href = "manager.html"

  }
  return false;
}
//הכנסת זיכוי ללקוח
function GetPromotional() {
  //שליפת השם לשליחה
  let id = localStorage.getItem("id");
  //יצירת קריאה חדשה
  let req = new XMLHttpRequest();
  //פתיחת קריאה חדשה - סוג וכתובת
  req.open('get', 'https://localhost:44321/api/Customer/GetPromotional/' + id, true);
  //שליחת הבקשה
  req.send();
  //req.responseText קבלת התשובה למשתנה
  req.onload = function () {
    //הדפסת התשובה על המסך
    alert("Thank you for shopping with us!");
  }
}
//סל הקניות
function Ordersc() {
  let id = localStorage.getItem('id')
  if (id == null) {
    alert("אנא התחבר ולאחר מכן נסה שוב!")
    window.location.href = "index.html"
    return false;
  }
  let req = new XMLHttpRequest()
  req.open('get', 'https://localhost:44321/api/Customer/GetOrdersc/' + id, true)
  req.send()
  req.onload = function () {
    if (req.response == null)
      alert("ללקוח אין הזמנות!!");
    order = JSON.parse(req.response);
    GetAllOrderOfCustomer(order);
  }
  return false;
}

function Getstring(id) {
  let req = new XMLHttpRequest()
  req.open('get', 'https://localhost:44321/api/Customer/GetproductID/' + id, true)
  req.send()
  req.onload = function () {
    return req.responseText
  }
}
//קבלת פרטי הזמנה בתוך טבלה
function GetAllOrderOfCustomer() {
  let id = localStorage.getItem('id')
  let req = new XMLHttpRequest()
  req.open('get', 'https://localhost:44321/api/Customer/GetOrdersDetailc/' + id, true)
  req.send()
  req.onload = function () {
    if (req.response == null)
      alert("ללקוח אין הזמנות!!");
    order = JSON.parse(req.response);
    if (order[0] == null) {
      alert("אין נתונים כרגע");
      return;
    }
    let table = document.createElement('table')
    table.setAttribute('class', 'table table-dark table-bordered table-hover')

    //שורת כותרת
    let r = document.createElement('tr');
    //עמודות כותרת
    let d1 = document.createElement('th');
    d1.innerHTML = "Datetime"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "Description"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "Color"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "City"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "Address"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "Amount"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "ProductName"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "ProductID"
    r.appendChild(d1)

    // הוספת שורת כותרת
    table.appendChild(r)

    //שורות תוכן
    for (let i = 0; i < order.length; i++) {
      let r = document.createElement('tr');
      //עמודות תוכן

      let d1 = document.createElement('td');
      d1.innerHTML = order[i].Datetime
      r.appendChild(d1)
      if (order[i].Description != null) {
        d1 = document.createElement('td');
        d1.innerHTML = order[i].Description
        r.appendChild(d1)
      }
      else {
        d1 = document.createElement('td');
        d1.innerHTML = "-----"
        r.appendChild(d1)
      }

      if (order[i].Color != null) {
        d1 = document.createElement('td');
        d1.style.backgroundColor = order[i].Color
        r.appendChild(d1)
      }
      else {
        d1 = document.createElement('td');
        d1.innerHTML = "-----"
        r.appendChild(d1)
      }
      d1 = document.createElement('td');
      d1.innerHTML = order[i].City
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = order[i].Address
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = order[i].Amount
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = order[i].ProductName
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = order[i].ProductID
      r.appendChild(d1)

      r.appendChild(d1)
      // הוספת שורות תוכן
      table.appendChild(r)

    }
    document.getElementById('c').appendChild(table)
  }
}
//קבלת תאור או שם

