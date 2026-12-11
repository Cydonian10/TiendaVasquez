(() => {
  const inicializados = new WeakSet();
  let siguienteId = 0;
  function buscador(input) {
    if (inicializados.has(input) || !input.list) return;
    inicializados.add(input);
    const opciones = [...input.list.options].map(option => option.value);
    const wrapper = document.createElement('div');
    wrapper.className = 'relative';
    input.before(wrapper); wrapper.append(input);
    const lista = document.createElement('ul'), estado = document.createElement('p');
    do { lista.id = `buscador-opciones-${++siguienteId}`; } while (document.getElementById(lista.id));
    lista.setAttribute('role', 'listbox');
    lista.className = 'absolute z-20 mt-1 max-h-48 w-full overflow-y-auto rounded-lg border border-slate-200 bg-white p-1 shadow-lg';
    lista.hidden = true;
    estado.className = 'absolute z-20 mt-1 w-full rounded-lg border border-slate-200 bg-white p-3 text-sm text-slate-500 shadow-lg';
    estado.setAttribute('role', 'status'); estado.hidden = true;
    wrapper.append(lista, estado);
    input.removeAttribute('list');
    input.setAttribute('role', 'combobox'); input.setAttribute('aria-autocomplete', 'list');
    input.setAttribute('aria-controls', lista.id); input.setAttribute('aria-expanded', 'false');
    let activos = [], indice = -1;
    const cerrar = () => {
      lista.hidden = true; estado.hidden = true; indice = -1;
      input.setAttribute('aria-expanded', 'false'); input.removeAttribute('aria-activedescendant');
    };
    const marcar = () => {
      [...lista.children].forEach((item, i) => {
        item.setAttribute('aria-selected', String(i === indice));
        item.classList.toggle('bg-indigo-100', i === indice);
      });
      if (indice < 0) input.removeAttribute('aria-activedescendant');
      else { input.setAttribute('aria-activedescendant', lista.children[indice].id); lista.children[indice].scrollIntoView({ block: 'nearest' }); }
    };
    const elegir = valor => { input.value = valor; input.dispatchEvent(new Event('change', { bubbles: true })); cerrar(); input.focus(); };
    const actualizar = () => {
      const consulta = input.value.trim().toLocaleLowerCase();
      activos = opciones.filter(valor => valor.toLocaleLowerCase().includes(consulta));
      indice = -1; input.removeAttribute('aria-activedescendant'); lista.replaceChildren();
      activos.forEach((valor, i) => {
        const item = document.createElement('li'); item.id = `${lista.id}-${i}`;
        item.setAttribute('role', 'option'); item.setAttribute('aria-selected', 'false');
        item.className = 'cursor-pointer rounded-md px-3 py-2 text-sm hover:bg-indigo-50';
        item.textContent = valor;
        item.addEventListener('pointerdown', e => e.preventDefault());
        item.addEventListener('click', () => elegir(valor)); lista.append(item);
      });
      lista.hidden = !activos.length; estado.hidden = !!activos.length;
      estado.textContent = consulta ? 'Sin coincidencias. Puedes escribir un valor nuevo.' : 'No hay opciones. Puedes escribir un valor nuevo.';
      input.setAttribute('aria-expanded', String(!!activos.length));
    };
    input.addEventListener('focus', actualizar);
    input.addEventListener('input', actualizar);
    input.addEventListener('blur', cerrar);
    input.addEventListener('keydown', e => {
      if (e.key === 'Escape') { cerrar(); return; }
      if (e.key === 'ArrowDown' || e.key === 'ArrowUp') {
        e.preventDefault();
        if (lista.hidden) actualizar();
        if (activos.length) { indice = e.key === 'ArrowDown' ? Math.min(indice + 1, activos.length - 1) : (indice < 0 ? activos.length - 1 : Math.max(indice - 1, 0)); marcar(); }
      } else if (e.key === 'Enter' && !lista.hidden && indice >= 0) { e.preventDefault(); elegir(activos[indice]); }
    });
  }
  window.inicializarBuscadores = (raiz = document) => {
    if (raiz.matches?.('input[data-buscador]')) buscador(raiz);
    raiz.querySelectorAll('input[data-buscador]').forEach(buscador);
  };
  window.inicializarBuscadores();
})();
