(() => {
  function mensaje(control, texto) {
    const ayuda = document.getElementById(control.id + '-error');
    if (!ayuda) return null;
    ayuda.textContent = texto;
    ayuda.classList.toggle('hidden', !texto);
    const referencias = new Set((control.getAttribute('aria-describedby') || '').split(/\s+/).filter(Boolean));
    if (texto) {
      control.setAttribute('aria-invalid', 'true');
      referencias.add(ayuda.id);
    } else {
      control.removeAttribute('aria-invalid');
      referencias.delete(ayuda.id);
    }
    if (referencias.size) control.setAttribute('aria-describedby', [...referencias].join(' '));
    else control.removeAttribute('aria-describedby');
    return texto ? control : null;
  }
  function enfocar(control, mostrarPanel) {
    if (!control) return;
    mostrarPanel?.(control);
    control.focus();
  }
  window.ValidacionFormulario = { mensaje, enfocar };
})();
