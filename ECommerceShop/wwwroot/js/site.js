// Image de secours si une photo produit est introuvable
document.addEventListener('error', function (e) {
    var img = e.target;
    if (img.tagName === 'IMG' && img.hasAttribute('data-fallback') && !img.dataset.failed) {
        img.dataset.failed = '1';
        img.src = '/images/placeholder.svg';
    }
}, true);

// Met à jour le panier automatiquement quand on change la quantité
document.addEventListener('change', function (e) {
    if (e.target.matches('input[data-autosubmit]')) {
        e.target.form.submit();
    }
});