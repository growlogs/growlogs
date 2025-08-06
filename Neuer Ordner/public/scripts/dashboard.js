// 🔐 Token aus LocalStorage holen
const token = localStorage.getItem("token");

// 🧠 Zustand für Vorschau und Lösch-Flow
let strainToDeleteId = null;
let isDeleting = false;

//
// ──────────────────────────────────────────────────────
//   🔹 TAB Navigation
// ──────────────────────────────────────────────────────
//

function showTab(id) {
  document.querySelectorAll(".tabContent").forEach(tab =>
    tab.classList.remove("activeTab")
  );
  document.getElementById(id).classList.add("activeTab");
}

//
// ──────────────────────────────────────────────────────
//   🔹 Modalsteuerung
// ──────────────────────────────────────────────────────
//

function openStrainModal() {
  document.getElementById("strainModal").style.display = "block";
}

function closeStrainModal() {
  document.getElementById("strainModal").style.display = "none";
}

function closeConfirmDeleteModal() {
  document.getElementById("confirmDeleteModal").style.display = "none";
  strainToDeleteId = null;
}

//
// ──────────────────────────────────────────────────────
//   🔹 Vorschau-Generator
// ──────────────────────────────────────────────────────
//

function updateStrainPreview() {
  const name = document.getElementById("modal-name").value;
  const flowering = document.getElementById("modal-flowering").value;
  const indica = document.getElementById("modal-indica").value;
  const sativa = document.getElementById("modal-sativa").value;
  const thc = document.getElementById("modal-thc").value;
  const cbd = document.getElementById("modal-cbd").value;
  const floweringIndoor = document.getElementById("modal-floweringIndoor")?.value || "";
  const effects = document.getElementById("modal-effects").value.split(",").map(e => e.trim()).filter(e => e);
  const flavors = document.getElementById("modal-flavors").value.split(",").map(f => f.trim()).filter(f => f);
  const notes = document.getElementById("modal-notes").value;

  document.getElementById("strainPreview").innerHTML = `
    <div class="strain glass-preview">
      <div class="strain-header"><strong>${name || "Neuer Strain"}</strong></div>
      <div class="details show">
        <div><em>Blütezeit:</em> ${flowering || "?"} Tage</div>
        <div><em>Indica/Sativa:</em> ${indica || "?"}/${sativa || "?"}</div>
        <div><em>THC:</em> ${thc || "?"} – <em>CBD:</em> ${cbd || "?"}</div>
        ${floweringIndoor ? `<div><em>Blüte Indoor:</em> ${floweringIndoor}</div>` : ""}
        ${effects.length ? `<div><em>Wirkung:</em> ${effects.join(", ")}</div>` : ""}
        ${flavors.length ? `<div><em>Geschmack:</em> ${flavors.join(", ")}</div>` : ""}
        <div><em>Notizen:</em> ${notes || "–"}</div>
        <div class="strain-footer">
          <button id="preview-save-btn">✅ Speichern</button>
        </div>
      </div>
    </div>
  `;

  // 🔄 Button bindet sich dynamisch
  const previewButton = document.querySelector("#preview-save-btn");
  if (previewButton) {
    previewButton.addEventListener("click", submitStrain);
  }
}

//
// ──────────────────────────────────────────────────────
//   🔹 Speichern einer Sorte
// ──────────────────────────────────────────────────────
//

function submitStrain() {
  const strain = {
    name: document.getElementById("modal-name").value,
    indicaRatio: document.getElementById("modal-indica").value,
    sativaRatio: document.getElementById("modal-sativa").value,
    thc: document.getElementById("modal-thc").value,
    cbd: document.getElementById("modal-cbd").value,
    floweringTimeDays: parseInt(document.getElementById("modal-flowering").value),
    flavors: document.getElementById("modal-flavors").value.split(",").map(f => f.trim()),
    effects: document.getElementById("modal-effects").value.split(",").map(e => e.trim()),
    notes: document.getElementById("modal-notes").value
  };

  fetch("/strains", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      "Authorization": `Bearer ${token}`
    },
    body: JSON.stringify(strain)
  })
  .then(response => {
    if (!response.ok) throw new Error("Fehler beim Einfügen");
    return response.json();
  })
  .then(() => {
    document.getElementById("modal-status").textContent = "✅ Sorte erfolgreich gespeichert!";
    closeStrainModal();
    loadStrains();
  })
  .catch(err => {
    document.getElementById("modal-status").textContent = "⚠️ Fehler: " + err.message;
  });
}

//
// ──────────────────────────────────────────────────────
//   🔹 Sorten laden & filtern
// ──────────────────────────────────────────────────────
//

function loadStrains() {
  fetch("/strains")
    .then(res => res.json())
    .then(data => {
      document.getElementById("strains").innerHTML = data.map(s => `
        <div class="strain">
          <div class="strain-header" onclick="toggleDetails('${s.id}')">
            <strong>${s.name}</strong>
            <svg class="icon toggle-arrow" id="arrow-${s.id}">
              <use href="#icon-toggle-down"></use>
            </svg>
          </div>
          <div id="details-${s.id}" class="details">
            <div><em>Blütezeit:</em> ${s.floweringTimeDays} Tage</div>
            <div><em>Indica/Sativa:</em> ${s.indicaRatio}/${s.sativaRatio}</div>
            <div><em>THC:</em> ${s.thc} – <em>CBD:</em> ${s.cbd}</div>
            ${s.effects?.length ? `<div><em>Wirkung:</em> ${s.effects.join(", ")}</div>` : ""}
            ${s.flavors?.length ? `<div><em>Geschmack:</em> ${s.flavors.join(", ")}</div>` : ""}
            <div><em>Notizen:</em> ${s.notes}</div>
            <div class="strain-footer">
              <button onclick="editStrain('${s.id}')">✏️ Bearbeiten</button>
              <button onclick="prepareStrainDelete('${s.id}')">🗑️ Löschen</button>
            </div>
          </div>
        </div>
      `).join("");
    });
}

function filterStrains() {
  const search = document.getElementById("strainSearch").value.toLowerCase();
  document.querySelectorAll(".strain").forEach(el => {
    const text = el.textContent.toLowerCase();
    el.style.display = text.includes(search) ? "block" : "none";
  });
}

function toggleDetails(id) {
  const el = document.getElementById(`details-${id}`);
  const arrow = document.getElementById(`arrow-${id}`);
  const show = el.classList.toggle("show");
  arrow.innerHTML = show
    ? '<use href="#icon-toggle-up"></use>'
    : '<use href="#icon-toggle-down"></use>';
}

//
// ──────────────────────────────────────────────────────
//   🔹 Löschablauf mit Overlay
// ──────────────────────────────────────────────────────
//

function prepareStrainDelete(id) {
  if (isDeleting) return;

  const strainEl = document.querySelector(`#details-${id}`)?.parentElement;
  const name = strainEl?.querySelector("strong")?.textContent || "diese Sorte";

  strainToDeleteId = id;
  document.getElementById("confirmDeleteText").textContent = `Möchtest du "${name}" wirklich löschen?`;
  document.getElementById("confirmDeleteModal").style.display = "block";
}

function confirmStrainDelete() {
  if (!strainToDeleteId || isDeleting) return;
  isDeleting = true;

  fetch(`/strains/${strainToDeleteId}`, {
    method: "DELETE",
    headers: { "Authorization": `Bearer ${token}` }
  })
  .then(res => {
    if (!res.ok) throw new Error("Fehler beim Löschen");
    closeConfirmDeleteModal();
    loadStrains();
  })
  .catch(err => alert("⚠️ Fehler: " + err.message))
  .finally(() => {
    isDeleting = false;
  });
}

//
// ──────────────────────────────────────────────────────
//   🔹 Benutzerverwaltung
// ──────────────────────────────────────────────────────
//

async function loadUsers() {
  const loader = document.getElementById("user-loader");
  loader.style.display = "block";

  const res = await fetch("/users", {
    headers: { "Authorization": `Bearer ${token}` }
  });
  const data = await res.json();

  loader.style.display = "none";
  document.getElementById("users").innerHTML = `
    <input type="text" id="userSearch" placeholder="🔍 Benutzer suchen..." oninput="filterUsers()" />
    ${data.map(u => `
      <div class="strain user">
        👤 <strong>${u.username}</strong> – Rolle: ${u.role}<br>
        Status: ${u.isBanned ? "🚫 Gesperrt" : "✅ Aktiv"}<br>
        <button onclick="toggleBan('${u.id}', ${u.isBanned})">
          ${u.isBanned ? "✔️ Entsperren" : "🚫 Sperren"}
        </button>
      </div>
    `).join("")}
  `;
}

async function toggleBan(id, isBanned) {
  const res = await fetch(`/users/${id}/ban`, {
    method: "PUT",
    headers: { "Authorization": `Bearer ${token}` }
  });
  if (res.ok) {
    loadUsers();
  } else {
    alert("❌ Benutzeraktualisierung fehlgeschlagen");
  }
}

function filterUsers() {
  const search = document.getElementById("userSearch").value.toLowerCase();
  document.querySelectorAll(".user").forEach(item => {
    const text = item.textContent.toLowerCase();
    item.style.display = text.includes(search) ? "block" : "none";
  });
}

//
// ──────────────────────────────────────────────────────
//   🔹 Bearbeiten einer Sorte
// ──────────────────────────────────────────────────────
//

async function editStrain(id) {
  const name = prompt("Neuer Name:");
  const flowering = prompt("Neue Blütezeit:");
  const notes = prompt("Neue Notizen:");

  const floweringTimeDays = parseInt(flowering);

  const res = await fetch(`/strains/${id}`, {
    method: "PUT",
    headers: {
      "Content-Type": "application/json",
      "Authorization": `Bearer ${token}`
    },
    body: JSON.stringify({ name, floweringTimeDays, notes })
  });

  if (res.ok) loadStrains();
  else alert("❌ Bearbeiten fehlgeschlagen");
}

//
// ──────────────────────────────────────────────────────
//   🔹 Logout
// ──────────────────────────────────────────────────────
//

function logout() {
  localStorage.removeItem("token");
  location.href = "login.html";
}

//
// ──────────────────────────────────────────────────────
//   🔹 Automatische Berechnung Indica/Sativa
// ──────────────────────────────────────────────────────
//

document.getElementById("modal-indica").addEventListener("input", () => {
  const indica = parseInt(document.getElementById("modal-indica").value);
  const sativaField = document.getElementById("modal-sativa");

  sativaField.value = (!isNaN(indica) && indica >= 0 && indica <= 100)
    ? (100 - indica).toString()
    : "";
});

document.getElementById("modal-sativa").addEventListener("input", () => {
  const sativa = parseInt(document.getElementById("modal-sativa").value);
  const indicaField = document.getElementById("modal-indica");

  indicaField.value = (!isNaN(sativa) && sativa >= 0 && sativa <= 100)
    ? (100 - sativa).toString()
    : "";
});

//
// ──────────────────────────────────────────────────────
//   🔹 Vorschau-Listener für Inputs
// ──────────────────────────────────────────────────────
//

[
  "modal-name", "modal-flowering", "modal-indica", "modal-sativa",
  "modal-thc", "modal-cbd", "modal-floweringIndoor",
  "modal-effects", "modal-flavors", "modal-notes"
].forEach(id => {
  const el = document.getElementById(id);
  if (el) el.addEventListener("input", updateStrainPreview);
});

//
// ──────────────────────────────────────────────────────
//   🔹 Initialer Aufruf beim Seitenstart
// ──────────────────────────────────────────────────────
//

window.addEventListener("DOMContentLoaded", () => {
  loadStrains();
  loadUsers();

  const confirmDeleteBtn = document.getElementById("confirmDeleteYes");
  if (confirmDeleteBtn) {
    confirmDeleteBtn.addEventListener("click", confirmStrainDelete);
  }
});
