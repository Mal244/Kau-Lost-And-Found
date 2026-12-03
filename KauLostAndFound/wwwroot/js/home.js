function addItem() {
  var fields = ["Name", "Location", "DateFound"];
  var missing = fields.some(function (id) {
    return !document.getElementById(id).value.trim();
  });
  document.getElementById("addMsg").textContent = missing
    ? "Please fill in the item name, location and date."
    : "";
  return !missing;
}

function showGreeting() {
  var hour = new Date().getHours();
  var greeting = document.getElementById("greeting");

  if (hour < 12) {
    greeting.textContent = "Good morning";
  } else if (hour < 18) {
    greeting.textContent = "Good afternoon";
  } else {
    greeting.textContent = "Good evening";
  }
}

function changeLogo() {
  var logo = document.getElementById("logo");

  if (!logo) return;
  if (logo.getAttribute("src") == "/images/logo.png") {
    logo.src = "/images/logo2.png";
  } else {
    logo.src = "/images/logo.png";
  }
}

if (document.getElementById("greeting")) showGreeting();
