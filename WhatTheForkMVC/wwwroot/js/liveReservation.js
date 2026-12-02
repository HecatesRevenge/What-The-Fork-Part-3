const liveSiteBase = document.getElementById("siteBase").value;
const liveNotice = document.getElementById("liveNotice");
const liveNoticeText = document.getElementById("liveNoticeText");
const liveConnection = new signalR.HubConnectionBuilder()
    .withUrl(liveSiteBase + "restaurantHub")
    .withAutomaticReconnect()
    .build();

function showNotice(text) {
    liveNoticeText.textContent = text;
    liveNotice.classList.remove("live-hidden");
}

function formatDate(dateText) {
    return new Date(dateText).toLocaleString([], {
        weekday: "short", month: "short", day: "numeric", hour: "numeric", minute: "2-digit"
    });
}

liveConnection.on("ReservationUpdate", function (reservation, status) {
    const when = formatDate(reservation.reservationDate);

    if (status === "New") {
        showNotice("New reservation from " + reservation.contactName + " for " + when + ", party of " + reservation.partySize + ".");
        return;
    }

    showNotice(reservation.contactName + "'s reservation for " + when + " was " + status.toLowerCase() + ".");

    const row = document.querySelector('tr[data-reservation-id="' + reservation.reservationID + '"]');
    if (row === null) {
        return;
    }

    row.classList.add("row-updated");
    if (status === "Deleted") {
        row.classList.add("row-deleted");
    } else if (status === "Confirmed") {
        row.cells[6].textContent = "Confirmed";
        row.cells[6].className = "status-confirmed";
    }
});

liveConnection.on("MessageNotice", function (reservationID, senderName, when) {
    showNotice("New message from " + senderName + " about the reservation on " + when + ". Click Message on their row to reply.");
});

async function joinLiveUpdates() {
    const form = new FormData();
    form.append("connectionId", liveConnection.connectionId);
    await fetch(liveSiteBase + "Reservation/JoinLiveUpdates", { method: "POST", body: form });
}

liveConnection.onreconnected(joinLiveUpdates);
liveConnection.start().then(joinLiveUpdates).catch(function () {
    console.log("Live updates are off. Refresh the page to see new reservations.");
});