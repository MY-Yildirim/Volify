function togglePassword(inputId, btn) {
    const input = document.getElementById(inputId);
    const icon = btn.querySelector("i");

    if (input.type === "password") {
        input.type = "text";
        icon.classList.remove("bi-eye");
        icon.classList.add("bi-eye-slash");
    } else {
        input.type = "password";
        icon.classList.remove("bi-eye-slash");
        icon.classList.add("bi-eye");
    }
}

function loginUser() {
    alert("Giriş sistemi daha sonra SQL Server ile bağlanacak.");
}

function registerUser() {

    const user = document.getElementById("regUser").value.trim();

    const pass = document.getElementById("regPass").value;

    const passAgain = document.getElementById("regPassAgain").value;


    if (user === "" || pass === "" || passAgain === "") {

        alert("Lütfen tüm alanları doldurun.");

        return;
    }


    if (pass !== passAgain) {

        alert("Şifreler uyuşmuyor.");

        return;
    }


    alert("Kayıt başarılı!\n\nGerçek kayıt sistemi SQL Server ile eklenecek.");

    window.location.href = "/Account/Login";
}

let demoPlaying = false;

function togglePlay() {
    const btn = document.getElementById("playBtn");

    if (!demoPlaying) {
        demoPlaying = true;
        btn.textContent = "⏸";
        document.getElementById("playerTitle").textContent = "Demo Şarkı";
        document.getElementById("playerArtist").textContent = "Volify";
    } else {
        demoPlaying = false;
        btn.textContent = "▶";
    }
}

function nextSong() {
    document.getElementById("playerTitle").textContent = "Sonraki Demo";
    document.getElementById("playerArtist").textContent = "Volify";
}

function prevSong() {
    document.getElementById("playerTitle").textContent = "Önceki Demo";
    document.getElementById("playerArtist").textContent = "Volify";
}

function selectSong(title, artist) {
    document.getElementById("playerTitle").textContent = title;
    document.getElementById("playerArtist").textContent = artist;
}

function selectSongFromButton(button) {
    const title = button.getAttribute("data-title");
    const artist = button.getAttribute("data-artist");

    document.getElementById("playerTitle").textContent = title;
    document.getElementById("playerArtist").textContent = artist;
}

function selectSongFromButton(button) {
    const title = button.getAttribute("data-title");
    const artist = button.getAttribute("data-artist");

    document.getElementById("playerTitle").textContent = title;
    document.getElementById("playerArtist").textContent = artist;
}

window.selectSongFromButton = function (button) {
    const title = button.dataset.title;
    const artist = button.dataset.artist;

    document.getElementById("playerTitle").innerText = title;
    document.getElementById("playerArtist").innerText = artist;
};

let selectedWidget = null;
let isPlaying = false;

window.selectSongFromButton = function (button) {
    const title = button.dataset.title;
    const artist = button.dataset.artist;

    document.getElementById("playerTitle").innerText = title;
    document.getElementById("playerArtist").innerText = artist;

    const card = button.closest(".song-card");
    const iframe = card.querySelector(".sc-widget");

    if (iframe && window.SC) {
        selectedWidget = SC.Widget(iframe);
        isPlaying = false;
        document.getElementById("playBtn").innerText = "▶";
    }
};

window.togglePlay = function () {
    if (!selectedWidget) {
        alert("Önce bir şarkı seç.");
        return;
    }

    if (isPlaying) {
        selectedWidget.pause();
        document.getElementById("playBtn").innerText = "▶";
        isPlaying = false;
    } else {
        selectedWidget.play();
        document.getElementById("playBtn").innerText = "⏸";
        isPlaying = true;
    }
};

window.prevSong = function () {
    alert("Önceki şarkı özelliği bu sürümde pasif.");
};

window.nextSong = function () {
    alert("Sonraki şarkı özelliği bu sürümde pasif.");
};

document.addEventListener("DOMContentLoaded", function () {
    const volumeInput = document.querySelector(".player-volume input");

    if (volumeInput) {
        volumeInput.addEventListener("input", function () {
            if (selectedWidget) {
                selectedWidget.setVolume(parseInt(this.value));
            }
        });
    }
});