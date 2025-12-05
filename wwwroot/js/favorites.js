// SAVE A FAVORITE
async function saveFavorite(snackId) {
    try {
        const res = await fetch(`/api/favorites/${snackId}`, {
            method: "POST",
            credentials: "same-origin",
            headers: { "Content-Type": "application/json" }
        });

        if (res.status === 401) {
            if (confirm("Please log in to save favorites. Go to login page?")) {
                window.location.href = "/Identity/Account/Login";
            }
            return;
        }

        if (res.status === 409) {
            alert("Already saved.");
            return;
        }

        if (!res.ok) throw new Error("Failed to save");

        alert("Saved to favorites.");
        loadFavoritesInto("#home-favorites");

    } catch (err) {
        console.error("Unable to save favorite:", err);
        alert("Error saving favorite. Check console for details.");
    }
}

// LOAD FAVORITES INTO A SELECTOR
async function loadFavoritesInto(selector) {
    const container = document.querySelector(selector);
    if (!container) return;

    try {
        const res = await fetch("/api/favorites", {
            credentials: "same-origin",
            headers: { "Accept": "application/json" }
        });

        if (res.status === 401) {
            container.innerHTML = "Please log in to see favorites.";
            return;
        }

        if (!res.ok) {
            container.innerHTML = "Error loading favorites.";
            return;
        }

        const items = await res.json();

        if (!items.length) {
            container.innerHTML = "No favorites yet.";
            return;
        }

        // Render in a clean list format
        container.innerHTML = items.map(f =>
            `<div class="mb-2 d-flex align-items-center">
                <img src="${f.imageUrl || '/images/placeholder.png'}"
                     alt="${f.name}"
                     style="width:40px;height:40px;object-fit:cover"
                     class="me-2">
                <span>${f.name}</span>
            </div>`
        ).join("");

    } catch (err) {
        console.error("Unable to load favorites:", err);
        container.innerHTML = "Error loading favorites.";
    }
}


