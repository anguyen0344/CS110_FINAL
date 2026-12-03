const pickupButton = document.getElementById("pickup-button");
const missionStatus = document.getElementById("mission-status");

pickupButton.addEventListener("click", () => {
  missionStatus.textContent = "Power Cell: Collected";
});