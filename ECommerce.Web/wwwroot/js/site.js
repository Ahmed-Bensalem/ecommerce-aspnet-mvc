// Product page gallery: clicking a thumbnail swaps the big image.
document.querySelectorAll('.gallery-thumb').forEach(thumb => {
    thumb.addEventListener('click', () => {
        document.getElementById('gallery-main').src = thumb.src;
        document.querySelectorAll('.gallery-thumb').forEach(t => t.classList.remove('active'));
        thumb.classList.add('active');
    });
});

document.querySelectorAll('form[data-confirm]').forEach(form => {
    form.addEventListener('submit', e => {
        if (!confirm(form.dataset.confirm)) e.preventDefault();
    });
});

// Quantity inputs in the cart submit on change, no need for an "update" button.
document.querySelectorAll('.qty-autosubmit').forEach(input => {
    input.addEventListener('change', () => input.form.submit());
});
