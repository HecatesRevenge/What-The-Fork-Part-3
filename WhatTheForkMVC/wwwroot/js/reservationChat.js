const resChatSiteBase = document.getElementById("siteBase").value;
const resChatID = document.getElementById("reservationChatID").value;
const resChatUserID = document.getElementById("reservationChatUserID").value;
const resChatMessages = document.getElementById("reservationMessages");
const resChatInput = document.getElementById("reservationChatInput");
const resChatSend = document.getElementById("reservationChatSend");
const resChatError = document.getElementById("reservationChatError");
const resChatStatus = document.getElementById("chatStatus");
const resChatConnection = new signalR.HubConnectionBuilder()
    .withUrl(resChatSiteBase + "restaurantHub")
    .withAutomaticReconnect()
    .build();

function addResChatBubble(senderUserID, senderName, text, sentDate) {
    const noMessages = document.getElementById("noMessages");
    if (noMessages !== null) {
        noMessages.remove();
    }

    const bubble = document.createElement("div");
    if (String(senderUserID) === resChatUserID) {
        bubble.className = "chat-bubble user";
    } else {
        bubble.className = "chat-bubble assistant";
    }

    const sender = document.createElement("span");
    sender.className = "message-sender";
    sender.textContent = senderName + ", " + sentDate;

    const message = document.createElement("span");
    message.className = "message-text";
    message.textContent = text;

    bubble.appendChild(sender);
    bubble.appendChild(message);
    resChatMessages.appendChild(bubble);
    resChatMessages.scrollTop = resChatMessages.scrollHeight;
}

function showResChatError(text) {
    resChatError.textContent = text;
    resChatError.classList.remove("live-hidden");
}

resChatConnection.on("ReservationMessage", function (reservationID, senderUserID, senderName, text, sentDate) {
    if (String(reservationID) !== resChatID) {
        return;
    }
    addResChatBubble(senderUserID, senderName, text, sentDate);
});

resChatConnection.on("ReservationUpdate", function (reservation, status) {
    if (String(reservation.reservationID) !== resChatID) {
        return;
    }
    resChatStatus.textContent = status;
});

async function sendResChatMessage() {
    const text = resChatInput.value.trim();
    if (text === "") {
        return;
    }

    resChatSend.disabled = true;
    resChatError.classList.add("live-hidden");

    const form = new FormData();
    form.append("reservationID", resChatID);
    form.append("message", text);
    form.append("connectionId", resChatConnection.connectionId || "");

    try {
        const response = await fetch(resChatSiteBase + "Reservation/SendReservationMessage", { method: "POST", body: form });
        const data = await response.json();
        if (data.sent) {
            addResChatBubble(resChatUserID, data.senderName, text, data.sentDate);
            resChatInput.value = "";
        } else {
            showResChatError(data.error);
        }
    } catch {
        showResChatError("Your message couldn't be sent right now. Please try again.");
    }

    resChatSend.disabled = false;
    resChatInput.focus();
}

resChatSend.addEventListener("click", sendResChatMessage);
resChatInput.addEventListener("keydown", function (e) {
    if (e.key === "Enter") {
        sendResChatMessage();
    }
});

async function joinReservationChat() {
    const form = new FormData();
    form.append("reservationID", resChatID);
    form.append("connectionId", resChatConnection.connectionId);
    await fetch(resChatSiteBase + "Reservation/JoinReservationChat", { method: "POST", body: form });
}

resChatConnection.onreconnected(joinReservationChat);
resChatConnection.start().then(joinReservationChat).catch(function () {
    console.log("Live messages are off. Refresh the page to see new messages.");
});

resChatMessages.scrollTop = resChatMessages.scrollHeight;
