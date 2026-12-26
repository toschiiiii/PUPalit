// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// Stop a form from being sent twice (double click)
document.addEventListener('submit', function (event) {
    const form = event.target;
    if (event.defaultPrevented) {
        return;
    }
    if (form.dataset.submitted) {
        event.preventDefault();
        return;
    }
    form.dataset.submitted = 'true';
    setTimeout(() => form.querySelectorAll('[type="submit"]').forEach(button => button.disabled = true), 0);
});

// Turn the buttons back on when the user presses Back
window.addEventListener('pageshow', function () {
    document.querySelectorAll('form[data-submitted]').forEach(form => {
        delete form.dataset.submitted;
        form.querySelectorAll('[type="submit"]').forEach(button => button.disabled = false);
    });
});

// Adds a show/hide eye button to every password field
document.addEventListener('DOMContentLoaded', function () {
    const eye = '<svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" fill="currentColor" viewBox="0 0 16 16">' +
        '<path d="M16 8s-3-5.5-8-5.5S0 8 0 8s3 5.5 8 5.5S16 8 16 8M1.173 8a13 13 0 0 1 1.66-2.043C4.12 4.668 5.88 3.5 8 3.5s3.879 1.168 5.168 2.457A13 13 0 0 1 14.828 8q-.086.13-.195.288c-.335.48-.83 1.12-1.465 1.755C11.879 11.332 10.119 12.5 8 12.5s-3.879-1.168-5.168-2.457A13 13 0 0 1 1.172 8z"/>' +
        '<path d="M8 5.5a2.5 2.5 0 1 0 0 5 2.5 2.5 0 0 0 0-5M4.5 8a3.5 3.5 0 1 1 7 0 3.5 3.5 0 0 1-7 0"/></svg>';

    const eyeOff = '<svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" fill="currentColor" viewBox="0 0 16 16">' +
        '<path d="M13.359 11.238C15.06 9.72 16 8 16 8s-3-5.5-8-5.5a7 7 0 0 0-2.79.588l.77.771A6 6 0 0 1 8 3.5c2.12 0 3.879 1.168 5.168 2.457A13 13 0 0 1 14.828 8q-.086.13-.195.288c-.335.48-.83 1.12-1.465 1.755q-.247.248-.517.486z"/>' +
        '<path d="M11.297 9.176a3.5 3.5 0 0 0-4.474-4.474l.823.823a2.5 2.5 0 0 1 2.829 2.829zm-2.943 1.299.822.822a3.5 3.5 0 0 1-4.474-4.474l.823.823a2.5 2.5 0 0 0 2.829 2.829"/>' +
        '<path d="M3.35 5.47q-.27.24-.518.487A13 13 0 0 0 1.172 8l.195.288c.335.48.83 1.12 1.465 1.755C4.121 11.332 5.881 12.5 8 12.5c.716 0 1.39-.133 2.02-.36l.77.772A7 7 0 0 1 8 13.5C3 13.5 0 8 0 8s.939-1.721 2.641-3.238l.708.709zm10.296 8.884-12-12 .708-.708 12 12z"/></svg>';

    document.querySelectorAll('input[type="password"]').forEach(function (input) {
        const group = document.createElement('div');
        group.className = 'input-group password-group';
        input.parentNode.insertBefore(group, input);
        group.appendChild(input);

        const button = document.createElement('button');
        button.type = 'button';
        button.className = 'btn btn-outline-secondary';
        button.setAttribute('aria-label', 'Show password');
        button.innerHTML = eye;

        button.addEventListener('click', function () {
            const show = input.type === 'password';
            input.type = show ? 'text' : 'password';
            button.innerHTML = show ? eyeOff : eye;
            button.setAttribute('aria-label', show ? 'Hide password' : 'Show password');
        });

        group.appendChild(button);
    });

    function setDropdownText(select, shorten) {
        for (const option of select.options) {
            if (!option.value) continue;
            option.value = option.value;
            const cut = shorten && option.selected && option.value.length > 25;
            option.text = cut ? option.value.slice(0, 25) + '...' : option.value;
        }
    }

    function shortenDropdowns() {
        document.querySelectorAll('#College, #Course').forEach(select => setDropdownText(select, true));
    }

    function showFullText(event) {
        const select = event.target.closest('#College, #Course');
        if (select && event.target === select) setDropdownText(select, false);
    }

    document.addEventListener('pointerdown', showFullText);
    document.addEventListener('keydown', showFullText);
    document.addEventListener('change', shortenDropdowns);
    document.addEventListener('focusout', event => {
        const select = event.target.closest('#College, #Course');
        if (select && !select.contains(event.relatedTarget)) setDropdownText(select, true);
    });
    window.addEventListener('load', shortenDropdowns);
});