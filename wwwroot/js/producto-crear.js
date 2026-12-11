(() => {
  const $ = id => document.getElementById(id), form = $('producto-form');
  const catalogo = JSON.parse($('catalogo-atributos').textContent), valores = JSON.parse($('catalogo-valores').textContent);
  let filas = [], generado = false, siguienteCampo = 0;
  const tabs = [$('tab-datos'), $('tab-variantes')];
  function activarTab(index, focus = false) {
    tabs.forEach((tab, i) => {
      const activo = i === index;
      tab.setAttribute('aria-selected', String(activo)); tab.tabIndex = activo ? 0 : -1;
      tab.classList.toggle('border-indigo-600', activo); tab.classList.toggle('text-indigo-700', activo);
      tab.classList.toggle('border-transparent', !activo); tab.classList.toggle('text-slate-500', !activo);
      $(tab.getAttribute('aria-controls')).hidden = !activo;
    });
    $('siguiente').hidden = index === 1;
    if (focus) tabs[index].focus();
  }
  tabs.forEach((tab, i) => {
    tab.addEventListener('click', () => activarTab(i));
    tab.addEventListener('keydown', e => {
      if (['ArrowLeft', 'ArrowRight', 'Home', 'End'].includes(e.key)) {
        e.preventDefault(); activarTab(e.key === 'Home' ? 0 : e.key === 'End' ? 1 : 1 - i, true);
      }
    });
  });
  $('siguiente').addEventListener('click', () => activarTab(1, true));
  form.addEventListener('invalid', e => { const panel = e.target.closest('[role="tabpanel"]'); if (panel) activarTab(panel.id === 'panel-datos' ? 0 : 1); }, true);

  const escape = s => String(s ?? '').replace(/[&<>"']/g, c => ({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
  function unidad(id = '', factor = '') {
    const row = document.createElement('div'); row.className = 'flex flex-wrap items-end gap-3 rounded-lg bg-white p-4';
    const campo = siguienteCampo++;
    row.innerHTML = `<fieldset class="fieldset min-w-40 flex-1"><legend class="fieldset-legend"><label for="unidad-${campo}">Unidad</label></legend><select id="unidad-${campo}" class="select select-sm unidad w-full" required>${$('principal').innerHTML}</select></fieldset><fieldset class="fieldset min-w-32 flex-1"><legend class="fieldset-legend"><label for="factor-${campo}">Factor</label></legend><input id="factor-${campo}" class="input input-sm factor w-full" type="number" min="0.0001" step="0.0001" required value="${escape(factor)}" /></fieldset><button type="button" class="btn btn-ghost btn-sm quitar text-slate-500">Quitar</button>`;
    row.querySelector('select').value = id; row.querySelector('.quitar').onclick = () => row.remove(); $('unidades').append(row);
  }
  function atributo(nombre = '', texto = '') {
    const row = document.createElement('div'); row.className = 'rounded-xl bg-slate-50 p-4';
    const campo = siguienteCampo++;
    row.innerHTML = `<div class="flex flex-wrap gap-2 items-end"><fieldset class="fieldset min-w-40 flex-1"><legend class="fieldset-legend"><label for="atributo-${campo}">Atributo</label></legend><input id="atributo-${campo}" class="input input-sm atributo w-full" data-buscador list="atributos-lista" maxlength="150" placeholder="Ej. Color" value="${escape(nombre)}" /></fieldset><fieldset class="fieldset min-w-40 flex-1"><legend class="fieldset-legend"><label for="valores-${campo}">Valores separados por coma</label></legend><input id="valores-${campo}" class="input input-sm w-full valores" placeholder="Ej. Rojo, Azul" value="${escape(texto)}" /></fieldset><button type="button" class="btn btn-ghost btn-sm quitar text-slate-500">Quitar</button></div><p class="sugerencias text-xs text-slate-500 mt-1"></p>`;
    const actualizar = () => { const a = catalogo.find(x => x.Nombre.toLocaleLowerCase() === row.querySelector('.atributo').value.trim().toLocaleLowerCase()); row.querySelector('.sugerencias').textContent = a ? 'Valores existentes: ' + valores.filter(x => x.AtributoId === a.Id).map(x => x.Valor).join(', ') : ''; };
    row.querySelector('.atributo').oninput = actualizar; row.querySelector('.atributo').addEventListener('change', () => { actualizar(); invalidar(); }); row.querySelector('.quitar').onclick = () => { row.remove(); invalidar(); }; row.querySelector('.valores').oninput = invalidar; row.querySelector('.atributo').addEventListener('input', invalidar); $('atributos').append(row); window.inicializarBuscadores?.(row); actualizar();
  }
  function invalidar() { if (generado) { generado = false; $('aviso').textContent = 'Los atributos cambiaron. Genera nuevamente las variantes antes de guardar.'; } }
  function mostrar() {
    const container = $('variantes'); container.replaceChildren();
    filas.forEach((f, i) => {
      const row = document.createElement('div'); row.className = 'rounded-xl bg-slate-50 p-4';
      const campo = siguienteCampo++;
      row.innerHTML = `<p class="font-medium">${f.atributos.map(a => `${escape(a.nombre)}: ${escape(a.valor)}`).join(' · ')}</p><div class="flex flex-wrap gap-2 items-end mt-2"><fieldset class="fieldset min-w-32 flex-1"><legend class="fieldset-legend"><label for="precio-variante-${campo}">Precio (S/)</label></legend><input id="precio-variante-${campo}" type="number" min="0" step="0.01" class="input input-sm precio w-full" value="${escape(f.precio)}" /></fieldset><fieldset class="fieldset min-w-32 flex-1"><legend class="fieldset-legend"><label for="stock-variante-${campo}">Stock</label></legend><input id="stock-variante-${campo}" type="number" min="0" step="0.0001" class="input input-sm stock w-full" value="${escape(f.stock)}" /></fieldset><button type="button" class="btn btn-ghost btn-sm">Quitar</button></div>`;
      row.querySelector('.precio').oninput = e => f.precio = e.target.value; row.querySelector('.stock').oninput = e => f.stock = e.target.value;
      row.querySelector('button').onclick = () => { filas.splice(i, 1); mostrar(); }; container.append(row);
    });
  }
  $('agregar-unidad').onclick = () => unidad();
  $('agregar-atributo').onclick = () => { atributo(); invalidar(); };
  $('generar').onclick = () => {
    const grupos = [...$('atributos').children].map(row => ({ nombre: row.querySelector('.atributo').value.trim(), valores: row.querySelector('.valores').value.split(',').map(x => x.trim()).filter(Boolean) }));
    if (!grupos.length || grupos.some(g => !g.nombre || !g.valores.length || new Set(g.valores.map(x => x.toLocaleLowerCase())).size !== g.valores.length) || new Set(grupos.map(g => g.nombre.toLocaleLowerCase())).size !== grupos.length) { $('aviso').textContent = 'Ingresa atributos distintos y al menos un valor diferente para cada uno.'; return; }
    if (grupos.reduce((n, g) => n * g.valores.length, 1) > 200) { $('aviso').textContent = 'Se permiten hasta 200 combinaciones.'; return; }
    if (filas.length && !confirm('Se reemplazarán las variantes actuales y sus cambios. ¿Continuar?')) return;
    let combinaciones = [[]]; grupos.forEach(g => combinaciones = combinaciones.flatMap(c => g.valores.map(v => [...c, { nombre: g.nombre, valor: v }])));
    filas = combinaciones.map(atributos => ({ atributos, precio: $('precio').value, stock: $('stock').value })); generado = true; $('aviso').textContent = ''; mostrar();
  };
  form.onsubmit = e => {
    if ($('atributos').children.length && (!generado || !filas.length)) { e.preventDefault(); activarTab(1); $('aviso').textContent = 'Genera al menos una variante antes de guardar.'; return; }
    const variantes = $('atributos').children.length ? filas : [{ atributos: [], precio: $('precio').value, stock: $('stock').value }];
    $('datos').value = JSON.stringify({ nombre: $('nombre').value, marca: $('marca').value, categoria: $('categoria').value, descripcion: $('descripcion').value, unidadPrincipal: $('principal').value, unidades: [...$('unidades').children].map(r => ({ id: r.querySelector('.unidad').value, factor: Number(r.querySelector('.factor').value) })), variantes: variantes.map(v => ({ ...v, precio: Number(v.precio || 0), stock: Number(v.stock || 0) })) });
  };
  if ($('datos').value) {
    try { const d = JSON.parse($('datos').value); for (const k of ['nombre','marca','categoria','descripcion']) $(k).value = d[k] || ''; $('principal').value = d.unidadPrincipal || ''; (d.unidades || []).forEach(u => unidad(u.id, u.factor)); filas = d.variantes || []; const grupos = new Map(); filas.forEach(v => (v.atributos || []).forEach(a => { if (!grupos.has(a.nombre)) grupos.set(a.nombre, new Set()); grupos.get(a.nombre).add(a.valor); })); grupos.forEach((v,k) => atributo(k, [...v].join(', '))); if (grupos.size) { generado = true; mostrar(); } else if (filas.length) { $('precio').value = filas[0].precio; $('stock').value = filas[0].stock; filas = []; } } catch (_) { $('aviso').textContent = 'No se pudieron recuperar los datos ingresados.'; }
  }
})();
