// IndexedDB côté client
const db = {
  async addTask(task) {
    const database = await openDB();
    const tx = database.transaction("tasks", "readwrite");
    const store = tx.objectStore("tasks");
    store.add(task);
    return tx.complete;
  },
  async getAllPendingTasks() {
    const database = await openDB();
    const tx = database.transaction("tasks", "readonly");
    const store = tx.objectStore("tasks");
    return store.getAll();
  },
  async markTaskAsSynced(ids) {
    const database = await openDB();
    const tx = database.transaction("tasks", "readwrite");
    const store = tx.objectStore("tasks");
    ids.forEach((id) => store.delete(id));
    return tx.complete;
  },
};

function openDB() {
  return new Promise((resolve, reject) => {
    const request = indexedDB.open("GestionITDB", 1);
    request.onupgradeneeded = (e) => {
      const db = e.target.result;
      if (!db.objectStoreNames.contains("tasks")) {
        db.createObjectStore("tasks", {
          keyPath: "LocalId",
          autoIncrement: true,
        });
      }
    };
    request.onsuccess = (e) => resolve(e.target.result);
    request.onerror = (e) => reject(e.target.error);
  });
}

// Enregistrement sync automatique
async function registerSync() {
  if ("serviceWorker" in navigator && "SyncManager" in window) {
    const registration = await navigator.serviceWorker.ready;
    try {
      await registration.sync.register("sync-tasks");
      console.log("[Client] Sync enregistrée");
    } catch (err) {
      console.error("[Client] Sync impossible :", err);
    }
  }
}

// Fonction pour envoyer tâche au serveur immédiatement
async function sendTaskToServer(task) {
  try {
    const res = await fetch("/api/sync/tasks", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify([task]),
    });
    if (!res.ok) throw new Error(`Erreur serveur ${res.status}`);
    console.log("[Client] Tâche envoyée au serveur:", task);
    return true;
  } catch {
    await db.addTask(task);
    console.log("[Client] Tâche stockée localement pour sync future");
    registerSync();
    return false;
  }
}
