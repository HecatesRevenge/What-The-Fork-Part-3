const myResSiteBase = document.getElementById("siteBase").value;
const myResNotice = document.getElementById("myResNotice");
const myResNoticeText = document.getElementById("myResNoticeText");
const myResNoticeLink = document.getElementById("myResNoticeLink");
const myResConnection = new signalR.HubConnectionBuilder()
    .withUrl(myResSiteBase + "restaurantHub")
    .withAutomaticReconnect()
    .build();

function showMyResNotice(text, reservationID) {
    myResNoticeText.textContent = text;
    myResNotice.classList.remove("live-hidden");

    if (reservationID > 0) {
        myResNoticeLink.href = myResSiteBase + "Reservation/ReservationChat/" + reservationID;
        myResNoticeLink.classList.remove("live-hidden");
    } else {
        myResNoticeLink.classList.add("live-hidden");
    }
}

function formatMyResDate(dateText) {
    return new Date(dateText).toLocaleString([], {
        weekday: "short", month: "short", day: "numeric", year: "numeric", hour: "numeric", minute: "2-digit"
    });
}

myResConnection.on("ReservationUpdate", function (reservation, status) {
    if (status === "New") {
        return;
    }

    const row = document.querySelector('tr[data-reservation-id="' + reservation.reservationID + '"]');
    let restaurantName = "The restaurant";
    if (row !== null) {
        restaurantName = row.cells[0].textContent;
    }

    let action = status.toLowerCase();
    if (status === "Deleted") {
        action = "cancelled";
    }

    showMyResNotice(restaurantName + " " + action + " your reservation for " +
        formatMyResDate(reservation.reservationDate) + ".", 0);

    if (row === null) {
        return;
    }

    row.classList.add("row-updated");
    if (status === "Deleted") {
        row.classList.add("row-deleted");
        row.cells[3].textContent = "Cancelled";
    } else if (status === "Confirmed") {
        row.cells[3].textContent = "Confirmed";
        row.cells[3].className = "status-confirmed";
    } else if (status === "Changed") {
        row.cells[1].textContent = formatMyResDate(reservation.reservationDate);
        row.cells[2].textContent = reservation.partySize;
    }
});

myResConnection.on("MessageNotice", function (reservationID, senderName, when) {
    showMyResNotice("New message from " + senderName + " about your reservation on " + when + ".", reservationID);
});

async function joinMyReservations() {
    const form = new FormData();
    form.append("connectionId", myResConnection.connectionId);
    await fetch(myResSiteBase + "Reservation/JoinMyReservations", { method: "POST", body: form });
}

myResConnection.onreconnected(joinMyReservations);
myResConnection.start().then(joinMyReservations).catch(function () {
    console.log("Live reservation updates are off. Refresh the page to see changes.");
});
