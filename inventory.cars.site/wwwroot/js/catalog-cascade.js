// @ClaudeCode: touch here - cascading dropdowns (make -> model -> version)
// Usage: <select data-cascade-from="#ParentId" data-cascade-url="/CatalogLookup/Models?makeId=">
(function () {
    'use strict';

    document.querySelectorAll('select[data-cascade-from]').forEach(function (child) {
        const parent = document.querySelector(child.dataset.cascadeFrom);
        if (!parent) {
            return;
        }

        const placeholder = child.querySelector('option[value=""]');

        const reset = function () {
            child.innerHTML = '';
            if (placeholder) {
                child.appendChild(placeholder.cloneNode(true));
            }
        };

        parent.addEventListener('change', async function () {
            reset();
            child.disabled = !parent.value;

            if (parent.value) {
                try {
                    const response = await fetch(child.dataset.cascadeUrl + encodeURIComponent(parent.value), {
                        headers: { 'Accept': 'application/json' }
                    });
                    const items = response.ok ? await response.json() : [];
                    items.forEach(function (item) {
                        child.appendChild(new Option(item.name, item.id));
                    });
                } catch (error) {
                    console.error('Could not load options', error);
                }
            }

            // Let the next level (e.g. versions) reset too
            child.dispatchEvent(new Event('change'));
        });

        child.disabled = !parent.value;
    });
})();
