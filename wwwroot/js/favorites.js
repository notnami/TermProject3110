// File: wwwroot/js/favorites.js
// Purpose: handles favorites add/remove/list via AJAX.

async function saveFavorite(snackId) {
  try {
    const res = await fetch(`/api/favorites/${snackId}`, {
      method: 'POST',
      credentials: 'same-origin',
      headers: { 'Content-Type': 'application/json' }
    });

    if (res.status === 401) {
      // Prompt to login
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

async function loadFavoritesInto(selector) {
  const container = document.querySelector(selector);
  if (!container) return;
  try {
    const res = await fetch('/api/favorites', { credentials: 'same-origin' });
    if (res.status === 401) {
      container.innerHTML = "<p>Please log in to view favorites.</p>";
      return;
    }
    if (!res.ok) {
      container.innerHTML = "<p>No favorites found.</p>";
      return;
    }
    const items = await res.json();
    if (items.length === 0) {
      container.innerHTML = "<p>No favorites yet.</p>";
      return;
    }
    const ul = document.createElement('ul');
    ul.className = "list-unstyled";
    items.forEach(i => {
      const li = document.createElement('li');
      li.innerHTML = `<img src="${i.imageUrl || '/images/placeholder.png'}" alt="${i.name}" style="height:28px; width:28px; object-fit:cover; margin-right:8px;"> ${i.name}`;
      ul.appendChild(li);
    });
    container.innerHTML = "";
    container.appendChild(ul);
  } catch (err) {
    console.error("Unable to load favorites", err);
    container.innerHTML = "<p>Error loading favorites.</p>";
  }
}
