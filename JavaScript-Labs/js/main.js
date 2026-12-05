const message = document.querySelector("#message");
const actionButton = document.querySelector("#action-button");

actionButton.addEventListener("click", () => {
  message.textContent = "Bạn vừa chạy JavaScript thành công!";
});
