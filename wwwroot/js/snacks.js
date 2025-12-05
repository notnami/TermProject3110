async function loadAllergenFilters(containerSelector) {
    const container = document.querySelector(containerSelector);
    container.innerHTML = "<em>Loading allergens...</em>";

    const res = await fetch("/api/allergens");
    const data = await res.json();

    container.innerHTML = "";

    data.forEach(allergen => {
        const id = `allergen-${allergen.id}`;
        container.innerHTML += `
            <div class="form-check">
                <input class="form-check-input allergen-filter" type="checkbox" id="${id}" value="${allergen.id}">
                <label class="form-check-label" for="${id}">
                    ${allergen.name}
                </label>
            </div>
        `;
    });
}

// Clear all allergen checkboxes
function clearAllergenFilters(containerSelector) {
    document.querySelectorAll(`${containerSelector} .allergen-filter`)
        .forEach(cb => cb.checked = false);
}

// Get an array of allergen IDs that are checked
function getSelectedAllergenIds() {
    return Array.from(document.querySelectorAll(".allergen-filter:checked"))
        .map(cb => parseInt(cb.value));
}

// Main function to load snacks
async function refreshSnackList() {
    const search = document.getElementById("snack-search").value;
    const excluded = getSelectedAllergenIds();

    let url = `/api/snacks?q=${encodeURIComponent(search)}`;

    // Add allergen filter values
    excluded.forEach(id => {
        url += `&excludeAllergens=${id}`;
    });

    const res = await fetch(url);
    const snacks = await res.json();

    const list = document.getElementById("snack-list");
    list.innerHTML = "";

    if (!snacks.length) {
        list.innerHTML = `<p><em>No snacks found.</em></p>`;
        return;
    }

    snacks.forEach(snack => {
        list.innerHTML += `
            <div class="card p-3 mb-2 bg-light">
                <div class="row">
                    <div class="col-md-2">
                        <img src="${snack.imageUrl ?? ''}" class="img-fluid rounded" alt="Snack image">
                    </div>
                    <div class="col-md-7">
                        <h5>${snack.name}</h5>
                        <div>
                            ${snack.allergens?.map(a => `<span class="badge bg-danger me-1">${a.name}</span>`).join("")}
                        </div>
                    </div>
                    <div class="col-md-3 text-end">
                        <a href="/Snacks/Details/${snack.id}" class="btn btn-sm btn-primary">Details</a>
                        <a href="/Snacks/Edit/${snack.id}" class="btn btn-sm btn-warning">Edit</a>
                        <a href="/Snacks/Delete/${snack.id}" class="btn btn-sm btn-danger">Delete</a>
                    </div>
                </div>
            </div>
        `;
    });
}
