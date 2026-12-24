//קבלת טבלת כל עיצובי הבלונים
function GetAllBalloon_designer() {
  let req = new XMLHttpRequest()
  req.open('get', API_URL + '/order/GetAllBalloon_designer/', true)
  req.send()
  req.onload = function () {

    users = JSON.parse(req.response);
    console.log(users);

    let table = document.createElement('table')
    table.setAttribute('class', 'table table-dark table-bordered table-hover')

    //שורת כותרת
    let r = document.createElement('tr');
    //עמודות כותרת
    let d1 = document.createElement('th');
    d1.innerHTML = "idמוצר"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "שם"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "גודל"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "מחיר"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "סוג האירוע"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "תאור"
    r.appendChild(d1)
    // הוספת שורת כותרת
    table.appendChild(r)

    //שורות תוכן
    for (let i = 0; i < users.length; i++) {
      let r = document.createElement('tr');
      //עמודות תוכן

      let d1 = document.createElement('td');
      d1.innerHTML = users[i].ProductID
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].ProductName
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].Size
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].Price
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].EventType
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].Description
      r.appendChild(d1)
      // הוספת שורות תוכן
      table.appendChild(r)
    }
    document.getElementById('odiv').appendChild(table)
  }
}
//לעדכון קבלת טבלת כל הבלונים
function GetAllBalloond() {
  let req = new XMLHttpRequest()
  let id = localStorage.getItem('productid');
  req.open('get', API_URL + '/order/GetAllBalloond/' + id, true)
  req.send()
  req.onload = function () {

    users = JSON.parse(req.response);
    console.log(users);

    let table = document.createElement('table')
    table.setAttribute('class', 'table table-dark table-bordered table-hover')

    //שורת כותרת
    let r = document.createElement('tr');
    //עמודות כותרת
    let d1 = document.createElement('th');
    d1.innerHTML = "idמוצר"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "idבלון"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "שם"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "גודל"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "מחיר"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "צבע"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "כמות הזמנה"
    r.appendChild(d1)
    // הוספת שורת כותרת
    table.appendChild(r)

    //שורות תוכן
    for (let i = 0; i < users.length; i++) {
      let r = document.createElement('tr');
      //עמודות תוכן

      let d1 = document.createElement('td');
      d1.innerHTML = users[i].ProductID
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].BalloonId
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].ProductName
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].Size
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].Price
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.style.backgroundColor = users[i].Color;
      r.appendChild(d1)

      d1 = document.createElement('INPUT');
      d1.setAttribute('INPUT', Text);
      d1.value = users[i].Amount;
      r.appendChild(d1)
      // הוספת שורות תוכן
      table.appendChild(r)
    }
    document.getElementById('odiv5').appendChild(table)
  }
  return false;
}
//קבלת טבלת כל הבלונים
function GetAllBalloon() {
  let req = new XMLHttpRequest()
  let id = localStorage.getItem('productid');
  req.open('get', API_URL + '/order/GetAllBalloon/', true)
  req.send()
  req.onload = function () {

    users = JSON.parse(req.response);
    console.log(users);

    let table = document.createElement('table')
    table.setAttribute('class', 'table table-dark table-bordered table-hover')

    //שורת כותרת
    let r = document.createElement('tr');
    //עמודות כותרת
    let d1 = document.createElement('th');
    d1.innerHTML = "idמוצר"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "idבלון"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "שם"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "גודל"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "מחיר"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "צבע"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "כמות הזמנה"
    r.appendChild(d1)
    // הוספת שורת כותרת
    table.appendChild(r)

    //שורות תוכן
    for (let i = 0; i < users.length; i++) {
      let r = document.createElement('tr');
      //עמודות תוכן

      let d1 = document.createElement('td');
      d1.innerHTML = users[i].ProductID
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].BalloonId
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].ProductName
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].Size
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].Price
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.style.backgroundColor = users[i].Color;
      r.appendChild(d1)

      d1 = document.createElement('INPUT');
      d1.setAttribute('INPUT', Text);
      d1.value = users[i].Amount;
      r.appendChild(d1)
      // הוספת שורות תוכן
      table.appendChild(r)
    }
    document.getElementById('odiv5').appendChild(table)
  }
  return false;
}
//בדיקה שהתאריך לא עבר
function validateDate() {
  var inputDate = document.getElementById("dateTime").value;
  var currentDate = new Date();

  if (new Date(inputDate) < currentDate) {
    alert("אנא בחר תאריך שאינו עבר");
    document.getElementById("dateTime").value = "";
  }
}
//הזמנת מוצר
function sendRequestorder() {
  let amount = document.querySelector("#amount").value;
  let productid = document.querySelector("#productid").value;
  let customerID = localStorage.getItem("id")
  let city = document.querySelector("#city").value;
  let addres = document.querySelector("#addres").value;
  let dateTime = document.querySelector("#dateTime").value;
  if (customerID == null)
    alert("לא הייתה התחברות  לאתר אנא התחבר ולאחר מכן נסה שוב להזמין מוצר זה!")
  //יצירת קריאה חדשה
  let req = new XMLHttpRequest();
  //פתיחת קריאה חדשה - סוג וכתובת
  req.open('post', API_URL + '/Order/AddOrder', true);
  req.setRequestHeader('Content-Type', 'application/json');
  //שליחת הבקשה
  req.send(JSON.stringify({
    Amount: amount,
    ProductID: productid,
    CustomerID: customerID,
    City: city,
    Address: addres,
    DateTime: dateTime
  }));
  //req.responseText קבלת התשובה למשתנה
  req.onload = function () {
    //הדפסת התשובה על המסך
    if (req.responseText == "0")
      alert("ההזמנה לא בוצעה אין מספיק במלאי!")
    if (req.response != 0 && customerID != null) {
      GetPromotional();
      alert("ההזמנה בוצעה בהצלחה !")
    }
    window.location.href = "index.html"
  }
}
//מוצר חדש בלון עיצוב אפשרות רק למנהל
function newBalloonDesigners() {
  let allCount = "";
  let allBalloonId = "";
  var x = document.getElementById('odiv5');
  for (let i = 1; i < x.children[0].childElementCount; i++) {
    var y = parseInt(x.children[0].children[i].children[6].value);
    if (y > 0) {
      allCount += y + ",";
      allBalloonId += x.children[0].children[i].children[1].childNodes[0].nodeValue + ",";
    }
  }
  let balloonID = allBalloonId;
  let amount = allCount;
  let size = document.getElementById("size").value;
  let price = document.getElementById("price").value;
  let productName = document.getElementById("productName").value;
  let Description = document.getElementById("Description").value;
  let EventType = document.getElementById("EventType").value;
  //יצירת קריאה חדשה
  let req = new XMLHttpRequest();
  //פתיחת קריאה חדשה - סוג וכתובת
  req.open('post', API_URL + '/Order/AddNewBalloonDesigner', true);
  req.setRequestHeader('Content-Type', 'application/json');
  //שליחת הבקשה
  req.send(JSON.stringify({
    BalloonID: balloonID,
    Amount: amount,
    Size: size,
    Price: price,
    ProductName: productName,
    Description: Description,
    EventType: EventType
  }));
  //req.responseText קבלת התשובה למשתנה
  req.onload = function () {
    //הדפסת התשובה על המסך
    alert("המוצר נוסף בהצלחה");
    window.location.href = "manager.html"
  }
}
//מוצר חדש בלון אפשרות רק למנהל
function newBalloon() {
  //שליפת השם לשליחה
  let size = document.querySelector("#ssize").value;
  let price = document.querySelector("#pprice").value;
  let productName = document.querySelector("#prctName").value;

  let color1 = document.querySelector("#Color").value;
  let r = parseInt(color1.substr(1, 2), 16)
  let g = parseInt(color1.substr(3, 2), 16)
  let b = parseInt(color1.substr(5, 2), 16)
  let Color = (`rgb(${r},${g},${b})`);

  let UnitsInStock = document.querySelector("#UnitsInStock").value;
  //יצירת קריאה חדשה
  let req = new XMLHttpRequest();

  //פתיחת קריאה חדשה - סוג וכתובת   
  req.open('post', API_URL + '/Order/AddNewBalloon', true);
  req.setRequestHeader('Content-Type', 'application/json');
  //שליחת הבקשה
  req.send(JSON.stringify({
    Price: price,
    Size: size,
    ProductName: productName,
    Color: Color,
    UnitsInStock: UnitsInStock
  }));
  //req.responseText קבלת התשובה למשתנה
  req.onload = function () {
    //הדפסת התשובה על המסך
    alert("The product has been successfully added!")
    window.location.href = "manager.html"
  }
  return false;
}
//קבלת כל המוצרים
function Subproduct() {
  let req = new XMLHttpRequest()
  req.open('get', API_URL + '/Order/GetAllProducts/', true)
  req.send()
  req.onload = function () {

    users = JSON.parse(req.response);
    console.log(users);

    let table = document.createElement('table')
    table.setAttribute('class', 'table table-dark table-bordered table-hover')

    //שורת כותרת
    let r = document.createElement('tr');
    //עמודות כותרת
    let d1 = document.createElement('th');
    d1.innerHTML = "הסרה"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "productId"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "Size"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "Price"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "ProductTypeID"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "ProductName"
    r.appendChild(d1)

    table.appendChild(r)

    //שורות תוכן
    for (let i = 0; i < users.length; i++) {
      let r = document.createElement('tr');
      //עמודות תוכן
      let checkbox = document.createElement("INPUT");
      checkbox.type = "checkbox";
      checkbox.addEventListener('click', () => {
        SubBalloon(users[i].ID)
      })
      checkbox.checked = users[i]["הסרה"];
      r.appendChild(checkbox);

      d1 = document.createElement('td');
      d1.innerHTML = users[i].ID
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].Size
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].Price
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].ProductTypeID
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].ProductName
      r.appendChild(d1)

      table.appendChild(r)
    }
    document.getElementById('a').appendChild(table)
  }
}
//קבלת טבלת כל הבלונים להזמנה
function GetBalloon() {
  let req = new XMLHttpRequest()
  req.open('get', API_URL + '/order/GetAllBalloon/', true)
  req.send()
  req.onload = function () {

    users = JSON.parse(req.response);
    console.log(users);

    let table = document.createElement('table')
    table.setAttribute('class', 'table table-dark table-bordered table-hover')

    //שורת כותרת
    let r = document.createElement('tr');
    //עמודות כותרת
    let d1 = document.createElement('th');
    d1.innerHTML = "idמוצר"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "idבלון"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "שם"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "גודל"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "מחיר"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "צבע"
    r.appendChild(d1)

    // הוספת שורת כותרת
    table.appendChild(r)

    //שורות תוכן
    for (let i = 0; i < users.length; i++) {
      let r = document.createElement('tr');
      //עמודות תוכן

      let d1 = document.createElement('td');
      d1.innerHTML = users[i].ProductID
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].BalloonId
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].ProductName
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].Size
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = users[i].Price
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.style.backgroundColor = users[i].Color;
      r.appendChild(d1)

      // הוספת שורות תוכן
      table.appendChild(r)
    }
    document.getElementById('odiv').appendChild(table)
  }
}
//לעדכון בלון
function Get_Balloon() {
  let id = document.querySelector("#ii").value;
  localStorage.setItem('product', id);
  let req = new XMLHttpRequest();
  req.open('get', API_URL + '/Order/GetBalloon/' + id, true)
  req.send();
  req.onload = function () {
    product = JSON.parse(req.response);
    document.querySelector("#Co").value = product.Color;
    document.querySelector("#Uk").value = product.UnitsInStock;
    document.querySelector("#si").value = product.Size;
    document.querySelector("#pr").value = product.Price;
    document.querySelector("#pName").value = product.ProductName;
  }
  return false;
}
//עדכון פרטי הבלון
function UpdateBalloon() {
  let id = localStorage.getItem('product');
  let size = document.querySelector("#si").value;
  let price = document.querySelector("#pr").value;
  let productName = document.querySelector("#pName").value;
  let Color = document.querySelector("#Co").value;
  let UnitsInStock = document.querySelector("#Uk").value;
  //יצירת קריאה חדשה
  let req = new XMLHttpRequest();
  //פתיחת קריאה חדשה - סוג וכתובת   
  req.open('post', API_URL + '/Order/UpdateBalloon', true);
  req.setRequestHeader('Content-Type', 'application/json');
  //שליחת הבקשה
  req.send(JSON.stringify({
    Id: id,
    Price: price,
    Size: size,
    ProductName: productName,
    Color: Color,
    UnitsInStock: UnitsInStock
  }));
  //req.responseText קבלת התשובה למשתנה
  req.onload = function () {
    //הדפסת התשובה על המסך
    alert("The product has been successfully")
    window.location.href = "manager.html"
  }
  return false;
}
//לעדכון עיצוב בלונים
function GetBalloonDesigner() {
  let id = document.querySelector("#ik").value;
  localStorage.setItem('productid', id);
  let req = new XMLHttpRequest();
  GetAllBalloond();
  req.open('get', API_URL + '/Order/GetBalloonDesigner/' + id, true)
  req.send();
  req.onload = function () {
    product = JSON.parse(req.response);
    document.querySelector("#ev").value = product.EventType;
    document.querySelector("#de").value = product.Description;
    document.querySelector("#siz").value = product.Size;
    document.querySelector("#pri").value = product.Price;
    document.querySelector("#prName").value = product.ProductName;

  }
  return false;
}
//עדכון פרטי עיצוב בלונים
function UpdateBalloonDesigner() {
  let allCount = "";
  let allBalloonId = "";
  var x = document.getElementById('odiv5');
  for (let i = 1; i < x.children[0].childElementCount; i++) {
    var y = parseInt(x.children[0].children[i].children[6].value);
    if (y > 0) {
      allCount += y + ",";
      allBalloonId += x.children[0].children[i].children[1].childNodes[0].nodeValue + ",";
    }
  }
  let balloonID = allBalloonId;
  let amount = allCount;
  if (balloonID == "") {
    balloonID = "0";
    amount = "0";
  }
  let id = localStorage.getItem('productid');
  let size = document.querySelector("#siz").value;
  let price = document.querySelector("#pri").value;
  let productName = document.querySelector("#prName").value;
  let EventType = document.querySelector("#ev").value;
  let Description = document.querySelector("#de").value;
  //יצירת קריאה חדשה
  let req = new XMLHttpRequest();
  //פתיחת קריאה חדשה - סוג וכתובת   
  req.open('post', API_URL + '/Order/UpdateBalloonDesigner', true);
  req.setRequestHeader('Content-Type', 'application/json');
  //שליחת הבקשה
  req.send(JSON.stringify({
    BalloonID: balloonID,
    Amount: amount,
    Id: id,
    Price: price,
    Size: size,
    ProductName: productName,
    EventType: EventType,
    Description: Description
  }));
  //req.responseText קבלת התשובה למשתנה
  req.onload = function () {
    //הדפסת התשובה על המסך
    alert("The product has been successfully!");
    window.location.href = "manager.html";
  }
  return false;
}
//הסרת מוצר אפשרות רק למנהל
function SubBalloon(id) {
  //יצירת קריאה חדשה
  let req = new XMLHttpRequest();
  //פתיחת קריאה חדשה - סוג וכתובת
  req.open('delete', API_URL + '/Order/RemoveBalloon/' + id, true);
  //שליחת הבקשה
  req.send();
  //req.responseText קבלת התשובה למשתנה
  req.onload = function () {
    if (req.responseText == "-1")
      alert("אי אפשר להסיר מוצר זה, קיימות הזמנות במאגר!")
    if (req.responseText == "-2")
      alert("אי אפשר להסיר מוצר זה, קיים מוצר זה בשימוש !")
    if (req.response == 1)
      alert("המוצר הוסר בהצלחה!");
    document.getElementById('a').innerHTML = ""
    Subproduct();
    window.location.href = "manager.html"
    //הדפסת התשובה על המסך
  }
  return false;
}
//קבלת טבלת בלונים כולל כמות במלאי
function GettableBalloon() {
  document.getElementById('bal').innerHTML = "";

  let req = new XMLHttpRequest()
  req.open('get', API_URL + '/Order/GettableBalloon', true)
  req.send()
  req.onload = function () {

    balloon = JSON.parse(req.response);

    let table = document.createElement('table')
    table.setAttribute('class', 'table table-dark table-bordered table-hover')

    //שורת כותרת
    //שורת כותרת
    let r = document.createElement('tr');
    //עמודות כותרת
    let d1 = document.createElement('th');
    d1.innerHTML = "idמוצר"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "idבלון"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "שם"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "גודל"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "מחיר"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "צבע"
    r.appendChild(d1)

    d1 = document.createElement('th');
    d1.innerHTML = "כמות במלאי"
    r.appendChild(d1)
    // הוספת שורת כותרת
    table.appendChild(r)

    //שורות תוכן
    for (let i = 0; i < balloon.length; i++) {
      let r = document.createElement('tr');
      //עמודות תוכן

      let d1 = document.createElement('td');
      d1.innerHTML = balloon[i].ProductID
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = balloon[i].BalloonId
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = balloon[i].ProductName
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = balloon[i].Size
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.innerHTML = balloon[i].Price
      r.appendChild(d1)

      d1 = document.createElement('td');
      d1.style.backgroundColor = balloon[i].Color
      r.appendChild(d1)
      if (balloon[i].UnitsInStock < 100) {
        d1 = document.createElement('td');
        d1.innerHTML = " אזל מהמלאי הכמת קטנה מ100"
        r.appendChild(d1)
      }
      else {
        d1 = document.createElement('td');
        d1.innerHTML = balloon[i].UnitsInStock
        r.appendChild(d1)
      }

      // הוספת שורות תוכן
      table.appendChild(r)
    }
    document.getElementById('bal').appendChild(table)
  }
  return false;
}