async function loadAllergensInto(selector) {
  const root = document.querySelector(selector);
  if (!root) return;
  try {
    const res = await fetch('/api/allergens');
    if (!res.ok) {
      root.innerHTML = "<p>Unable to load allergens.</p>";
      return;
    }
    const items = await res.json();
    root.innerHTML = "";
    items.forEach(a => {
      const div = document.createElement('div');
      div.className = 'form-check';
      div.innerHTML = `<input class="form-check-input allergen-filter" type="checkbox" value="${a.id}" id="alg_${a.id}">
                       <label class="form-check-label" for="alg_${a.id}">${a.name}</label>`;
      root.appendChild(div);
    });
  } catch (err) {
    console.error(err);
    root.innerHTML = "<p>Error loading allergens.</p>";
  }
}
