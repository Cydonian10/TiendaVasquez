(() => {
    document.querySelectorAll('[data-foto-listado]').forEach(foto => {
        const ocultarImagenDañada = () => { foto.hidden = true; };
        foto.addEventListener('error', ocultarImagenDañada);
        if (foto.complete && !foto.naturalWidth) ocultarImagenDañada();
    });

    const modal = document.getElementById('confirmacion-modal');
    if (!(modal instanceof HTMLDialogElement) || typeof modal.showModal !== 'function') return;
    document.querySelectorAll('[data-eliminar-producto]').forEach(enlace => {
        enlace.addEventListener('click', event => {
            if (event.button !== 0 || event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;
            if (modal.dataset.confirmacionLista !== 'true') return;
            const formulario = enlace.nextElementSibling;
            if (!(formulario instanceof HTMLFormElement)) return;
            event.preventDefault();
            formulario.requestSubmit();
        });
    });
})();
