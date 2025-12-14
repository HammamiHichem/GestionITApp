// Fichier : wwwroot/service-worker.js

// ➡️ Le Service Worker DOIT avoir les fonctions de LECTURE/SUPPRESSION d'IndexedDB

const DB_NAME = "GestionITDB";
const DB_VERSION = 1;
const STORE_NAME = "pendingIncidents";
let dbInstance;

function openDB() {
  // ... (Collez ici la fonction openDB complète depuis le script ci-dessus) ...
  return new Promise((resolve, reject) => {
    if (dbInstance) {
      resolve(dbInstance);
      return;
    }

    const request = indexedDB.open(DB_NAME, DB_VERSION);

    request.onerror = (event) => {
      console.error("IndexedDB Erreur:", event.target.errorCode);
      reject(new Error("IndexedDB non disponible."));
    };

    request.onsuccess = (event) => {
      dbInstance = event.target.result;
      resolve(dbInstance);
    };

    request.onupgradeneeded = (event) => {
      const db = event.target.result;
      if (!db.objectStoreNames.contains(STORE_NAME)) {
        const store = db.createObjectStore(STORE_NAME, { keyPath: "LocalId" });
        store.createIndex("StatusIndex", "Status", { unique: false });
      }
    };
  });
}

const db = {
  // 1. Récupère toutes les tâches où le statut est 'pending'
  getAllPendingTasks: async function () {
    const db = await openDB();
    return new Promise((resolve, reject) => {
      const transaction = db.transaction([STORE_NAME], "readonly");
      const index = transaction.objectStore(STORE_NAME).index("StatusIndex");

      const request = index.getAll("pending");
      request.onsuccess = () => resolve(request.result);
      request.onerror = () => reject(request.error);
    });
  },

  // 2. Supprime les tâches qui ont été synchronisées avec succès
  markTaskAsSynced: async function (localIds) {
    const db = await openDB();
    const transaction = db.transaction([STORE_NAME], "readwrite");
    const store = transaction.objectStore(STORE_NAME);

    const promises = localIds.map((localId) => {
      return new Promise((resolve, reject) => {
        const request = store.delete(localId);
        request.onsuccess = () => resolve();
        request.onerror = () => reject(request.error);
      });
    });

    return Promise.all(promises);
  },
};

const CACHE_NAME = "gestionit-cache-v1";
const urlsToCache = [
  "/",
  "/Home/Index",
  "/css/site.css",
  "/js/site.js",
  "/Incidents/Create", // Cacher la page de création
];

// Gestion de la Mise en Cache des Assets Statiques
self.addEventListener("install", (event) => {
  // ... (Le code install est le même) ...
});

// Stratégie "Cache First, then Network" pour les pages et assets
self.addEventListener("fetch", (event) => {
  // ... (Le code fetch est le même) ...
});

// ----------------------
// GESTION DE LA SYNCHRONISATION HORS LIGNE (utilise db.getAllPendingTasks)
// ----------------------
self.addEventListener("sync", (event) => {
  if (event.tag === "sync-tasks") {
    console.log(
      "[Service Worker] Tentative de synchronisation des tâches en attente."
    );
    event.waitUntil(synchronizeTasks());
  }
});

function synchronizeTasks() {
  return db.getAllPendingTasks().then((pendingTasks) => {
    // ... (Le code de synchronisation est le même) ...
    if (pendingTasks.length === 0) {
      console.log("[Service Worker] Aucune tâche en attente.");
      return;
    }

    return fetch("/api/sync/tasks", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(pendingTasks),
    })
      .then((response) => {
        if (response.ok) {
          return response.json();
        } else {
          throw new Error(`Erreur du serveur: ${response.status}`);
        }
      })
      .then((data) => {
        console.log("[Service Worker] Synchronisation réussie.", data);
        // Si la sauvegarde BDD réussit, on supprime les tâches locales
        return db.markTaskAsSynced(pendingTasks.map((t) => t.LocalId));
      })
      .catch((error) => {
        console.error("[Service Worker] Échec de la synchronisation.", error);
        throw error;
      });
  });
}
