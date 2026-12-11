// Los formularios con data-confirm-* comparten el mismo diálogo de confirmación.
(() => {
    const modal = document.getElementById('confirmacion-modal');
    if (!(modal instanceof HTMLDialogElement) || typeof modal.showModal !== 'function') return;
    const titulo = document.getElementById('confirmacion-titulo');
    const mensaje = document.getElementById('confirmacion-mensaje');
    const aceptar = document.getElementById('confirmacion-aceptar');
    const cancelar = document.getElementById('confirmacion-cancelar');
    const icono = document.getElementById('confirmacion-icono');
    let pendiente = null;
    let autorizado = null;
    modal.dataset.confirmacionLista = 'true';
    document.addEventListener('submit', (event) => {
        const form = event.target;
        if (!(form instanceof HTMLFormElement) || !form.hasAttribute('data-confirm-title')) return;
        if (autorizado === form) { autorizado = null; return; }
        event.preventDefault();
        if (modal.open) return;
        pendiente = { form, submitter: event.submitter };
        titulo.textContent = form.dataset.confirmTitle || 'Confirmar acción';
        mensaje.textContent = form.dataset.confirmMessage || '¿Deseas continuar?';
        aceptar.textContent = form.dataset.confirmButton || 'Confirmar';
        const peligro = form.dataset.confirmDanger === 'true';
        aceptar.className = peligro ? 'btn border-0 bg-red-700 text-white hover:bg-red-800' : 'btn border-0 bg-indigo-600 text-white hover:bg-indigo-700';
        icono.className = peligro ? 'grid size-12 shrink-0 place-items-center rounded-xl bg-red-100 text-red-700' : 'grid size-12 shrink-0 place-items-center rounded-xl bg-amber-100 text-amber-700';
        modal.showModal();
    });
    cancelar.addEventListener('click', () => modal.close());
    modal.addEventListener('close', () => { pendiente = null; });
    aceptar.addEventListener('click', () => {
        if (!pendiente) return;
        const { form, submitter } = pendiente;
        pendiente = null;
        modal.close();
        autorizado = form;
        if (submitter && submitter.form === form && !submitter.disabled) form.requestSubmit(submitter);
        else form.requestSubmit();
        autorizado = null;
    });
})();
