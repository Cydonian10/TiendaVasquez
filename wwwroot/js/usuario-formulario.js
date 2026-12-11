(() => {
  const form = document.getElementById('usuario-form');
  const { mensaje, enfocar } = window.ValidacionFormulario;
  const controles = [...form.querySelectorAll('[data-val="true"]')];
  let intentado = false;
  form.noValidate = true;

  function validar(control) {
    const valor = control.value, limpio = valor.trim(), reglas = control.dataset;
    let error = '';
    if (reglas.valRequired && !limpio) error = reglas.valRequired;
    else if (valor && reglas.valLengthMax && valor.length > Number(reglas.valLengthMax)) error = reglas.valLength;
    else if (valor && reglas.valRegexPattern && !(new RegExp(reglas.valRegexPattern)).test(valor)) error = reglas.valRegex;
    else if (valor && control.type === 'email' && control.validity.typeMismatch) error = reglas.valEmail;
    else if (control.type === 'date' && control.validity.badInput) error = 'Selecciona una fecha de nacimiento válida.';
    return mensaje(control, error || '');
  }
  form.addEventListener('submit', e => {
    intentado = true;
    let primero = null;
    controles.forEach(control => { const invalido = validar(control); if (!primero && invalido) primero = invalido; });
    if (primero) { e.preventDefault(); enfocar(primero); }
  });
  const actualizar = e => {
    if (!controles.includes(e.target)) return;
    if (intentado) validar(e.target);
    else if (e.target.getAttribute('aria-invalid') === 'true') mensaje(e.target, '');
  };
  form.addEventListener('input', actualizar);
  form.addEventListener('change', actualizar);
  enfocar(controles.find(control => control.getAttribute('aria-invalid') === 'true'));
})();
