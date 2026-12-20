// @ClaudeCode: touch here - car registration form: field toggles and image previews
(function () {
    'use strict';

    const allowedTypes = ['image/jpeg', 'image/png'];

    // Show/hide dependent groups (imported -> importer, trade-in -> amount)
    document.querySelectorAll('[data-toggle-target]').forEach(function (checkbox) {
        const target = document.querySelector(checkbox.dataset.toggleTarget);
        if (!target) {
            return;
        }

        const sync = function () {
            target.classList.toggle('d-none', !checkbox.checked);
        };

        checkbox.addEventListener('change', sync);
        sync();
    });

    // Image inputs: validate count, type and size, then show thumbnails
    document.querySelectorAll('.image-input').forEach(function (input) {
        const container = input.closest('.image-section');
        const preview = container.querySelector('.image-preview');
        const error = container.querySelector('.image-error');
        const maxFiles = parseInt(input.dataset.maxFiles, 10);
        const maxBytes = parseInt(input.dataset.maxBytes, 10);

        input.addEventListener('change', function () {
            const files = Array.from(input.files);
            preview.innerHTML = '';
            error.textContent = '';

            let message = '';
            if (files.length > maxFiles) {
                message = 'Máximo ' + maxFiles + ' imágenes en esta sección.';
            } else if (files.some(function (file) { return !allowedTypes.includes(file.type); })) {
                message = 'Solo se permiten imágenes JPG o PNG.';
            } else if (files.some(function (file) { return file.size > maxBytes; })) {
                message = 'Cada imagen debe pesar 5 MB o menos.';
            }

            if (message) {
                error.textContent = message;
                input.value = '';
                return;
            }

            files.forEach(function (file) {
                const img = document.createElement('img');
                img.alt = file.name;
                img.src = URL.createObjectURL(file);
                img.onload = function () { URL.revokeObjectURL(img.src); };
                preview.appendChild(img);
            });
        });
    });
})();
