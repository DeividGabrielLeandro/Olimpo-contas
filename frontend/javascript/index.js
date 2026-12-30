const password = document.getElementById("password");
const confirmPassword = document.getElementById("confirm-password");

const btn_createAccount = document.getElementById("btn.create-account");
btn_createAccount.addEventListener("click", async () => {
  if (password !== confirmPassword) {
    const form_error = document.getElementById("form-error");
    form_error.textContent = "As senhas são diferentes";
    return false;
  } else if (password === confirmPassword) {
    const name = document.getElementById("name").value;
    const email = document.getElementById("email").value;
    creataAccont(email, name, password);
  }
});

async function creataAccont(email, name, password) {
  const user = {
    email: email,
    name: name,
    password: password,
  };
  const jsonString = JSON.stringify(user, "null", 2);

  const response = await fetch(API_URL + "/api/user/register", {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: jsonString,
  });

  if (response.status === 200) {
  }
}
