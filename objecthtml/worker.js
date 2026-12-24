//עובד חדש
function sendRequestnewWorker() {
  //שליפת השם לשליחה
  let identity = document.querySelector("#identity").value;
  let name = document.querySelector("#name").value;
  let lastname = document.querySelector("#lastname").value;
  let phone = document.querySelector("#pphone").value;
  let Address = document.querySelector("#Aaddress").value;
  let City = document.querySelector("#ccity").value;
  let password = document.querySelector("#password").value;
  let gmail = document.querySelector("#ggmail").value;
  let role = document.querySelector("#role").value;
  //יצירת קריאה חדשה
  let req = new XMLHttpRequest();
  //פתיחת קריאה חדשה - סוג וכתובת
  req.open('get', 'https://localhost:44321/api/worker/GetAddNewWorker/' + identity + '/' + name + '/' + lastname + '/' + phone + '/' + Address + '/' + City + '/' + password + '/' + gmail + '/' + role, true);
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
    if (req.response != 0 && req.response != 2 && req.response != 3)
      alert("hello to " + name + " " + lastname + " אנא התחבר לדף עובד ")
    //הדפסת התשובה על המסך
    window.location.href = "manager.html"
  }
}
//קבלת טבלת כל העובדים
function GetAllWorker() {
  document.getElementById('odiv12').innerHTML = "";
  let req = new XMLHttpRequest()
  req.open('get', 'https://localhost:44321/api/worker/GetAllWorker/', true)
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
    d1.innerHTML = "Role"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "Hour"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "Bonus"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "Salary"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "SalaryOfHour"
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
      d1.innerHTML = users[i].PersonId
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].Role
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].Hour
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].Bonus
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].Salary
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].SalaryOfHour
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
    document.getElementById('odiv12').appendChild(table)
  }

}

//מציג על המסך כפתור לרשימת קניות
function OrderList() {
  window.location.href = "worker1.html"
}
//קבלת טבלת תפקיד ומשכורת לעובד
function GetSalaryOfWorker() {

  let req = new XMLHttpRequest()
  let workerid = localStorage.getItem("id");
  req.open('get', ' https://localhost:44321/api/worker/GetSalaryWorker/' + workerid, true)
  req.send()
  req.onload = function () {

    let str = req.responseText.substring(1, req.responseText.length - 1);
    let arr = str.split(' ');
    if (arr[1] == "theirDelivery") {
      OrderList()
    }
    // users = JSON.parse(req.response);
    // console.log(users);

    let table = document.createElement('table')
    table.setAttribute('class', 'table table-dark table-bordered table-hover')

    //שורת כותרת
    let r = document.createElement('tr');
    //עמודות כותרת
    let d1 = document.createElement('th');
    d1.innerHTML = "תפקיד"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "משכורת"
    r.appendChild(d1)

    // הוספת שורת כותרת
    table.appendChild(r)

    //שורות תוכן
    for (let i = 0; i < arr.length - 1; i++) {
      let r = document.createElement('tr');
      //עמודות תוכן

      let d1 = document.createElement('td');
      d1.innerHTML = arr[1]
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = arr[0]
      r.appendChild(d1)

      // הוספת שורות תוכן
      table.appendChild(r)
    }
    document.getElementById('salaryOfWorker').appendChild(table)
  }
}
//פונקצית עזר למשכורת של עובד
function GetSalaryOfORKER() {
  window.location.href = "salary.html"
}
//קבלת כל ההזמנות
function GetAllOrder() {
  let req = new XMLHttpRequest()
  req.open('get', 'https://localhost:44321/api/Order/GetAllOrder/', true)
  req.send()
  req.onload = function () {

    users = JSON.parse(req.response);
    console.log(users);

    let table = document.createElement('table')
    table.setAttribute('class', 'table table-dark table-bordered table-hover')

    //שורת כותרת
    let r = document.createElement('tr');
    //עמודות כותרת
    for (let key in users[0]) {
      let d1 = document.createElement('th');
      d1.innerHTML = key

      r.appendChild(d1)
    }
    // הוספת שורת כותרת
    table.appendChild(r)

    //שורות תוכן
    for (let i = 0; i < users.length; i++) {
      let r = document.createElement('tr');
      //עמודות תוכן
      for (let key in users[i]) {
        let d1 = document.createElement('td');
        if (key == "IsSent") {
          let checkbox = document.createElement("INPUT");
          // checkbox.setAttribute(Id,"c"+i);
          checkbox.type = "checkbox";
          checkbox.addEventListener('click', () => {
            udateSent(users[i].ID)
          })
          checkbox.checked = users[i][key];
          r.appendChild(checkbox);
        }
        else {
          d1.innerHTML = users[i][key];
          r.appendChild(d1)
        }


      }

      // הוספת שורות תוכן
      table.appendChild(r)
    }
    document.getElementById('diva').appendChild(table)
  }
}
//מעדכנת בC# שההזמנה נשלחה
function udateSent(id) {
  let req = new XMLHttpRequest()
  req.open('get', 'https://localhost:44321/api/Order/GetUpdateSent/' + id, true)
  req.send()
  req.onload = function () {
    window.location.href = "salary.html";
  }
}
//הכנסת שעות העובד 
function GetSalary() {
  //שליפת השם לשליחה
  let id = localStorage.getItem("id");
  let hour = document.querySelector("#hour").value;

  //יצירת קריאה חדשה

  let req = new XMLHttpRequest();
  //פתיחת קריאה חדשה - סוג וכתובת
  req.open('get', 'https://localhost:44321/api/worker/GetEnterSalaryOfWorker/' + id + '/' + hour, true);
  //שליחת הבקשה
  req.send();
  //req.responseText קבלת התשובה למשתנה
  req.onload = function () {
    //הדפסת התשובה על המסך
    window.location.href = "worker.html"
  }
}
//לעדכון עובד
function GetWorker() {
  let id = localStorage.getItem('id');
  let req = new XMLHttpRequest();
  req.open('get', 'https://localhost:44321/api/worker/GetWorker/' + id, true)

  req.send();
  req.onload = function () {
    users = JSON.parse(req.response);
    document.querySelector("#ne").value = users.FirstName;
    document.querySelector("#pd").value = users.Password;
    document.querySelector("#le").value = users.LastName;
    document.querySelector("#As").value = users.Address;
    document.querySelector("#cuy").value = users.City;
    document.querySelector("#pe").value = users.Phone;
    document.querySelector("#gl").value = users.Gmail;
    document.querySelector("#re").value = users.Role;
  }
  return false;
}
function tempWorker(name, password, lastname, identity, Address, City, phone, gmail, role) {
  if (
    name === "" ||
    password === "" ||
    lastname === "" ||
    identity === "" ||
    Address === "" ||
    City === "" ||
    phone === "" ||
    gmail === "" ||
    role === ""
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

//עדכון פרטי העובד
function UpdateWorker() {
  //שליפת השם לשליחה
  let name = document.querySelector("#ne").value;
  let password = document.querySelector("#pd").value;
  let lastname = document.querySelector("#le").value;
  let identity = localStorage.getItem('id')
  let Address = document.querySelector("#As").value;
  let City = document.querySelector("#cuy").value;
  let phone = document.querySelector("#pe").value;
  let gmail = document.querySelector("#gl").value;
  let role = document.querySelector("#re").value;
  if (tempWorker(name, password, lastname, identity, Address, City, phone, gmail, role)) {
    //יצירת קריאה ח  
    let req = new XMLHttpRequest();
    //פתיחת קריאה חדשה - סוג וכתובת                                                                                                                                                 
    req.open('get', 'https://localhost:44321/api/worker/GetUpdateWorker/' + identity + '/' + name + '/' + lastname + '/' + phone + '/' + Address + '/' + City + '/' + password + '/' + gmail + '/' + role, true);
    //שליחת הבקשה
    req.send();
    //req.responseText קבלת התשובה למשתנה
    req.onload = function () {
      if (req.response == 1)
        //הדפסת התשובה על המסך 
        alert("פרטיך עודכנו בהצלחה!")
      else
        alert("פרטיך לא עודכנו אנא נסה שוב!")
      window.location.href = "worker.html"

    }
    return false;
  }
}
//הסרת עובד
function GetDelateWorker() {
  let id = document.querySelector("#idd").value;

  //יצירת קריאה ח  
  let req = new XMLHttpRequest();
  //פתיחת קריאה חדשה - סוג וכתובת                                                                                                                                                 
  req.open('get', 'https://localhost:44321/api/worker/GetDelateWorker/' + id, true);
  //שליחת הבקשה
  req.send();
  //req.responseText קבלת התשובה למשתנה
  req.onload = function () {
    if (req.response == 0)
      alert("העובד לא הוסר קיימת שגיאה")
    //הדפסת התשובה על המסך 
    else
      alert("העובד הוסר בהצלחה");
    window.location.href = "manager.html"

    //הדפסת התשובה על המסך 
    window.location.href = "manager.html"
  }
  return false;
}
//פונקציית עזר
function flag() {
  return false
}