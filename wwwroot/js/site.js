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