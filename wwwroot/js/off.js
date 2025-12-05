//  client UI functions for OpenFoodFacts integration.

async function searchOFF(query) {
  if (!query) return;
  const res = await fetch(`/api/openfoodfacts/search?q=${encodeURIComponent(query)}`);
  if (!res.ok) {
    console.error("OFF search failed", res.status);
    alert("OpenFoodFacts search failed.");
    return;
  }
  const items = await res.json();
  renderOffResults(items);
}

function renderOffResults(items) {
  const root = document.getElementById("off-results");
  if (!root) return;
  root.innerHTML = "";
  if (!items || items.length === 0) {
    root.innerHTML = "<p>No results from OFF</p>";
    return;
  }
  items.forEach(p => {
    const div = document.createElement("div");
    div.className = "card mb-2";
    div.innerHTML = `
      <div class="card-body d-flex">
        <img src="${p.imageUrl || '/images/placeholder.png'}" alt="${escapeHtml(p.name)}" style="height:80px; width:80px; object-fit:cover; margin-right:12px;">
        <div>
          <h5>${escapeHtml(p.name)}</h5>
          <p>Allergens: ${(p.allergens || []).join(", ") || "None"}</p>
          <p><small>${escapeHtml(p.ingredients_text || '')}</small></p>
          <div>
            <a target="_blank" href="${p.product_url || '#'}" class="btn btn-sm btn-outline-secondary">OFF page</a>
            <button class="btn btn-sm btn-success" onclick="importOffProduct('${p.code}')">Import to DB</button>
          </div>
        </div>
      </div>`;
    root.appendChild(div);
  });
}

async function importOffProduct(code) {
  if (!confirm("Import this product into the local database?")) return;
  try {
    const res = await fetch(`/api/openfoodfacts/import/${encodeURIComponent(code)}`, {
      method: 'POST',
      credentials: 'same-origin',
      headers: { 'Content-Type': 'application/json' }
    });
    if (res.status === 401) {
      if (confirm("You must be logged in to import. Go to login?")) window.location.href = "/Identity/Account/Login";
      return;
    }
    if (!res.ok) {
      const txt = await res.text();
      alert("Import failed: " + res.status + " - " + txt);
      return;
    }
    alert("Product imported successfully.");
    // optionally reload snack list
    performSearch("", []);
  } catch (err) {
    console.error(err);
    alert("Import failed (see console).");
  }
}

function escapeHtml(text) {
  if (!text) return "";
  return text.replace(/[&<>"']/g, (m) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#039;' }[m]));
}
