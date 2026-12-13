(() => {
  const $ = id => document.getElementById(id), form = $('producto-form');
  const catalogo = JSON.parse($('catalogo-atributos').textContent), valores = JSON.parse($('catalogo-valores').textContent);
  const tabs = [$('tab-datos'), $('tab-variantes')];
  let filas = [], varianteSimpleId = null, generado = false, siguienteCampo = 0, intentado = false;
  const escape = s => String(s ?? '').replace(/[&<>"']/g, c => ({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
  const normalizar = s => s.trim().toLocaleLowerCase();
  const archivosVariantes = new WeakMap();
  const MiB = 1024 * 1024;
  let imagenProducto, imagenBase;
  function mostrarImagen(elemento, ruta) {
    if (!ruta) return;
    let url;
    try { url = new URL(ruta.replace(/^~(?=\/)/, ''), location.origin); }
    catch { return; }
    if (!['https:', 'http:'].includes(url.protocol)) return;
    elemento.src = url.href;
    elemento.hidden = false;
  }
  function actualizarImagenBase() {
    $('imagen-variante-simple-campo').hidden = Boolean($('atributos').children.length);
  }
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
  const { mensaje: error, enfocar: enfocarCampo } = window.ValidacionFormulario;
  function enfocar(control) {
    enfocarCampo(control, campo => {
      const panel = campo.closest('[role="tabpanel"]');
      if (panel) activarTab(panel.id === 'panel-datos' ? 0 : 1);
    });
  }
  function unidad(id = '', factor = '') {
    const row = document.createElement('div'); row.className = 'flex flex-wrap items-end gap-3 rounded-lg bg-white p-4';
    const c = siguienteCampo++;
    row.innerHTML = `<fieldset class="fieldset min-w-40 flex-1"><legend class="fieldset-legend"><label for="unidad-${c}">Unidad</label></legend><select id="unidad-${c}" class="select validator select-sm unidad w-full" required>${$('principal').innerHTML}</select><p id="unidad-${c}-error" class="validator-hint hidden"></p></fieldset><fieldset class="fieldset min-w-32 flex-1"><legend class="fieldset-legend"><label for="factor-${c}">Factor</label></legend><input id="factor-${c}" class="input validator input-sm factor w-full" type="number" min="0.0001" step="0.0001" required value="${escape(factor)}" /><p id="factor-${c}-error" class="validator-hint hidden"></p></fieldset><button type="button" class="btn btn-ghost btn-sm quitar text-slate-500"><svg class="size-4" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><use href="#catalogo-eliminar" /></svg> Quitar</button>`;
    row.querySelector('select').value = id; row.querySelector('.quitar').onclick = () => { row.remove(); if (intentado) validar(); }; $('unidades').append(row);
  }
  function atributo(nombre = '', texto = '') {
    const row = document.createElement('div'); row.className = 'rounded-xl bg-slate-50 p-4';
    const c = siguienteCampo++;
    row.innerHTML = `<div class="flex flex-wrap gap-2 items-end"><fieldset class="fieldset min-w-40 flex-1"><legend class="fieldset-legend"><label for="atributo-${c}">Atributo</label></legend><input id="atributo-${c}" class="input validator input-sm atributo w-full" data-buscador list="atributos-lista" maxlength="150" placeholder="Ej. Color" value="${escape(nombre)}" /><p id="atributo-${c}-error" class="validator-hint hidden"></p></fieldset><fieldset class="fieldset min-w-40 flex-1"><legend class="fieldset-legend"><label for="valores-${c}">Valores separados por coma</label></legend><input id="valores-${c}" class="input validator input-sm w-full valores" placeholder="Ej. Rojo, Azul" value="${escape(texto)}" /><p id="valores-${c}-error" class="validator-hint hidden"></p></fieldset><button type="button" class="btn btn-ghost btn-sm quitar text-slate-500"><svg class="size-4" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><use href="#catalogo-eliminar" /></svg> Quitar</button></div><p class="sugerencias text-xs text-slate-500 mt-1"></p>`;
    const actualizar = () => { const a = catalogo.find(x => normalizar(x.Nombre) === normalizar(row.querySelector('.atributo').value)); row.querySelector('.sugerencias').textContent = a ? 'Valores existentes: ' + valores.filter(x => x.AtributoId === a.Id).map(x => x.Valor).join(', ') : ''; };
    row.querySelector('.atributo').addEventListener('input', actualizar);
    row.querySelectorAll('input').forEach(input => input.addEventListener('input', invalidar));
    row.querySelector('.quitar').onclick = () => { row.remove(); actualizarImagenBase(); invalidar(); if (intentado) validar(); };
    $('atributos').append(row); actualizarImagenBase(); window.inicializarBuscadores?.(row); actualizar();
  }
  function invalidar() { if (generado) { generado = false; $('aviso').textContent = 'Los atributos cambiaron. Genera nuevamente las variantes antes de guardar.'; } }
  function mostrar() {
    const container = $('variantes'); container.replaceChildren();
    filas.forEach((f, i) => {
      const row = document.createElement('div'); row.className = 'rounded-xl bg-slate-50 p-4';
      const c = siguienteCampo++;
      row.innerHTML = `<p class="font-medium">${f.atributos.map(a => `${escape(a.nombre)}: ${escape(a.valor)}`).join(' · ')}</p><div class="flex flex-wrap gap-2 items-end mt-2"><fieldset class="fieldset min-w-32 flex-1"><legend class="fieldset-legend"><label for="precio-variante-${c}">Precio de venta (S/)</label></legend><input id="precio-variante-${c}" type="number" min="0" step="0.01" class="input validator input-sm precio w-full" value="${escape(f.precio)}" /><p id="precio-variante-${c}-error" class="validator-hint hidden"></p></fieldset><fieldset class="fieldset min-w-32 flex-1">
        <legend class="fieldset-legend"><label for="compra-variante-${c}">Precio de compra (S/)</label></legend>
        <input id="compra-variante-${c}" type="number" min="0" step="0.01" class="input validator input-sm precioCompra w-full"
          aria-describedby="compra-variante-${c}-error" value="${escape(f.precioCompra)}" />
        <p id="compra-variante-${c}-error" class="validator-hint hidden"></p>
      </fieldset><fieldset class="fieldset min-w-32 flex-1"><legend class="fieldset-legend"><label for="stock-variante-${c}">Stock</label></legend><input id="stock-variante-${c}" type="number" min="0" step="0.0001" class="input validator input-sm stock w-full" value="${escape(f.stock)}" /><p id="stock-variante-${c}-error" class="validator-hint hidden"></p></fieldset><button type="button" class="btn btn-ghost btn-sm"><svg class="size-4" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><use href="#catalogo-eliminar" /></svg> Quitar</button></div>`;
      row.insertAdjacentHTML('beforeend', `<fieldset class="fieldset min-w-0 mt-2">
        <legend class="fieldset-legend"><label for="imagen-variante-${c}">Imagen de la variante</label></legend>
        <img hidden alt="Imagen actual de la variante" class="size-20 rounded object-cover" />
        <input id="imagen-variante-${c}" type="file" class="file-input file-input-sm imagen w-full"
          accept="image/jpeg,image/png,image/webp" aria-describedby="imagen-variante-${c}-ayuda" />
        <p id="imagen-variante-${c}-ayuda" class="text-sm text-slate-600">Opcional. JPG, PNG o WebP. Hasta 5 MB.</p>
        <p id="imagen-variante-${c}-error" class="validator-hint hidden"></p>
      </fieldset>`);
      mostrarImagen(row.querySelector('img'), f.imagenUrl);
      const selector = row.querySelector('.imagen');
      const seleccionado = archivosVariantes.get(f);
      if (seleccionado) {
        const archivos = new DataTransfer();
        archivos.items.add(seleccionado);
        selector.files = archivos.files;
      }
      selector.onchange = () => {
        if (selector.files.length) archivosVariantes.set(f, selector.files[0]);
        else archivosVariantes.delete(f);
      };
      row.querySelector('.precio').oninput = e => f.precio = e.target.value; row.querySelector('.stock').oninput = e => f.stock = e.target.value;
      row.querySelector('.precioCompra').oninput = e => f.precioCompra = e.target.value;
      row.querySelector('button').onclick = () => { if (f.id && !confirm('¿Eliminar esta variante y sus datos?')) return; filas.splice(i, 1); mostrar(); if (intentado) validar(); }; container.append(row);
    });
  }
  function numero(control, decimales, obligatorio = false) {
    const valor = control.value;
    return (obligatorio && !valor) || control.validity.badInput || (valor && (!Number.isFinite(Number(valor)) || Number(valor) < (obligatorio ? 0.0001 : 0) || control.validity.stepMismatch))
      ? `Ingresa ${obligatorio ? 'un factor mayor que cero' : 'un valor no negativo'} con hasta ${decimales} decimales.` : '';
  }
  function validarImagen(control, archivo = control.files[0]) {
    if (!archivo) return '';
    if (!archivo.size || archivo.size > 5 * MiB) return 'Selecciona una imagen válida de hasta 5 MB.';
    if (archivo.type && !['image/jpeg', 'image/png', 'image/webp'].includes(archivo.type))
      return 'Selecciona una imagen JPG, PNG o WebP.';
    return '';
  }
  function imagenesElegidas() {
    return $('atributos').children.length
      ? filas.map(f => archivosVariantes.get(f))
      : [$('imagen-variante-simple').files[0]];
  }
  function validar(soloVariantes = false) {
    let primero = null;
    const marcar = (control, mensaje) => { const invalido = error(control, mensaje); if (!primero && invalido) primero = invalido; };
    if (!soloVariantes) {
      marcar($('nombre'), !$('nombre').value.trim() ? 'Ingresa el nombre del producto.' : !/[a-z0-9]/i.test($('nombre').value.normalize('NFD').replace(/[\u0300-\u036f]/g, '')) ? 'El nombre debe contener letras o números para generar el SKU.' : $('nombre').validity.tooLong ? 'El nombre debe tener como máximo 150 caracteres.' : '');
      marcar($('marca'), !$('marca').value.trim() ? 'Ingresa la marca.' : $('marca').validity.tooLong ? 'La marca debe tener como máximo 150 caracteres.' : '');
      marcar($('categoria'), $('categoria').validity.tooLong ? 'La categoría debe tener como máximo 150 caracteres.' : '');
      marcar($('principal'), $('principal').value ? '' : 'Selecciona una unidad principal.');
      marcar($('precio'), numero($('precio'), 2)); marcar($('precioCompra'), numero($('precioCompra'), 2)); marcar($('stock'), numero($('stock'), 4));
      marcar($('stockMinimo'), numero($('stockMinimo'), 4));
      const totalImagenes = [$('imagen').files[0], ...imagenesElegidas()]
        .reduce((total, archivo) => total + (archivo?.size || 0), 0);
      marcar($('imagen'), validarImagen($('imagen')) ||
        (totalImagenes > 24 * MiB ? 'Las imágenes no deben superar 24 MB en total por guardado.' : ''));
      if (!$('atributos').children.length) marcar($('imagen-variante-simple'), validarImagen($('imagen-variante-simple')));
      const vistas = new Set($('principal').value ? [$('principal').value] : []);
      [...$('unidades').children].forEach(row => {
        const select = row.querySelector('.unidad'), factor = row.querySelector('.factor');
        marcar(select, !select.value ? 'Selecciona una unidad.' : vistas.has(select.value) ? 'Selecciona una unidad diferente.' : '');
        if (select.value) vistas.add(select.value);
        marcar(factor, numero(factor, 4, true));
      });
    }
    const nombres = new Set(), grupos = [];
    [...$('atributos').children].forEach(row => {
      const nombre = row.querySelector('.atributo'), campoValores = row.querySelector('.valores');
      const lista = campoValores.value.split(',').map(x => x.trim()).filter(Boolean), clave = normalizar(nombre.value);
      marcar(nombre, !clave ? 'Ingresa el nombre del atributo.' : nombres.has(clave) ? 'Este atributo ya está agregado.' : nombre.value.length > 150 ? 'El atributo debe tener como máximo 150 caracteres.' : '');
      if (clave) nombres.add(clave);
      marcar(campoValores, !lista.length ? 'Ingresa al menos un valor.' : new Set(lista.map(normalizar)).size !== lista.length ? 'Los valores no deben repetirse.' : lista.some(x => x.length > 150) ? 'Cada valor debe tener como máximo 150 caracteres.' : '');
      grupos.push({ nombre: nombre.value.trim(), valores: lista });
    });
    if (!soloVariantes) [...$('variantes').children].forEach(row => { marcar(row.querySelector('.precio'), numero(row.querySelector('.precio'), 2)); marcar(row.querySelector('.precioCompra'), numero(row.querySelector('.precioCompra'), 2)); marcar(row.querySelector('.stock'), numero(row.querySelector('.stock'), 4));
      marcar(row.querySelector('.imagen'), validarImagen(row.querySelector('.imagen')));
    });
    if (grupos.length && grupos.reduce((n, g) => n * g.valores.length, 1) > 200) { $('aviso').textContent = 'Se permiten hasta 200 combinaciones.'; primero ||= $('generar'); }
    else if (grupos.length > 20) { $('aviso').textContent = 'Se permiten hasta 20 atributos por variante.'; primero ||= $('generar'); }
    else if (!soloVariantes && grupos.length && (!generado || !filas.length)) { $('aviso').textContent = 'Genera al menos una variante actualizada antes de guardar.'; primero ||= $('generar'); }
    else $('aviso').textContent = '';
    return { primero, grupos };
  }
  $('agregar-unidad').onclick = () => unidad();
  $('agregar-atributo').onclick = () => { atributo(); invalidar(); };
  $('generar').onclick = () => {
    intentado = true;
    const { primero, grupos } = validar(true);
    if (primero) { enfocar(primero); return; }
    if (!grupos.length) { $('aviso').textContent = 'Agrega al menos un atributo para generar variantes.'; $('agregar-atributo').focus(); return; }
    let combinaciones = [[]]; grupos.forEach(g => combinaciones = combinaciones.flatMap(c => g.valores.map(v => [...c, { nombre: g.nombre, valor: v }])));
    const clave = atributos => JSON.stringify(atributos.map(a => [normalizar(a.nombre), normalizar(a.valor)]).sort((a, b) => a[0].localeCompare(b[0]) || a[1].localeCompare(b[1])));
    const anteriores = new Map(filas.map(f => [clave(f.atributos), f]));
    const nuevas = new Set(combinaciones.map(clave));
    if ((filas.some(f => f.id && !nuevas.has(clave(f.atributos))) || varianteSimpleId) && !confirm('Se eliminarán variantes existentes y sus datos. ¿Continuar?')) return;
    filas = combinaciones.map(atributos => anteriores.get(clave(atributos)) || ({ atributos, precio: $('precio').value, precioCompra: $('precioCompra').value, stock: $('stock').value })); varianteSimpleId = null; imagenBase = null; $('imagen-variante-simple').value = ''; $('imagen-variante-simple-actual').hidden = true; generado = true; $('aviso').textContent = ''; mostrar();
  };
  form.addEventListener('input', e => { if (intentado && e.target.matches('input, select, textarea')) validar(); else if (e.target.getAttribute('aria-invalid') === 'true') error(e.target, ''); });
  form.addEventListener('change', e => { if (intentado && e.target.matches('input, select')) validar(); else if (e.target.getAttribute('aria-invalid') === 'true') error(e.target, ''); });
  form.onsubmit = e => {
    intentado = true; const { primero } = validar();
    if (primero) { e.preventDefault(); enfocar(primero); return; }
    if (!$('atributos').children.length && filas.some(f => f.id) && !confirm('Se eliminarán las variantes existentes y sus datos. ¿Continuar?')) { e.preventDefault(); return; }
    const variantes = $('atributos').children.length ? filas : [{ id: varianteSimpleId, imagenUrl: imagenBase, atributos: [], precio: $('precio').value, precioCompra: $('precioCompra').value, stock: $('stock').value }];
    $('datos').value = JSON.stringify({ imagenUrl: imagenProducto, nombre: $('nombre').value, marca: $('marca').value, categoria: $('categoria').value, descripcion: $('descripcion').value, unidadPrincipal: $('principal').value, stockMinimo: $('stockMinimo').value === '' ? null : Number($('stockMinimo').value), unidades: [...$('unidades').children].map(r => ({ id: r.querySelector('.unidad').value, factor: Number(r.querySelector('.factor').value) })), variantes: variantes.map(v => ({ ...v, precio: Number(v.precio || 0), precioCompra: v.precioCompra == null || v.precioCompra === '' ? null : Number(v.precioCompra), stock: Number(v.stock || 0) })), estadoFormulario: { atributos: [...$('atributos').children].map(r => ({ nombre: r.querySelector('.atributo').value, texto: r.querySelector('.valores').value })), precio: $('precio').value, precioCompra: $('precioCompra').value, stock: $('stock').value, generado } });
  };
  form.addEventListener('formdata', e => {
    imagenesElegidas().forEach((archivo, i) => {
      if (archivo) e.formData.append(`variantes.${i}.imagen`, archivo);
    });
  });
  if ($('datos').value) {
    try {
      const d = JSON.parse($('datos').value); for (const k of ['nombre','marca','categoria','descripcion']) $(k).value = d[k] || '';
      imagenProducto = d.imagenUrl;
      mostrarImagen($('imagen-actual'), imagenProducto);
      if (!d.variantes?.[0]?.atributos?.length) {
        imagenBase = d.variantes?.[0]?.imagenUrl;
        mostrarImagen($('imagen-variante-simple-actual'), imagenBase);
      }
      $('stockMinimo').value = d.stockMinimo ?? '';
      $('principal').value = d.unidadPrincipal || ''; (d.unidades || []).forEach(u => unidad(u.id, u.factor)); filas = d.variantes || [];
      if (d.estadoFormulario) { const estado = d.estadoFormulario; (estado.atributos || []).forEach(a => atributo(a.nombre, a.texto)); $('precio').value = estado.precio ?? ''; $('precioCompra').value = estado.precioCompra ?? ''; $('stock').value = estado.stock ?? ''; generado = estado.generado; if (estado.atributos.length) mostrar(); else { varianteSimpleId = filas[0]?.id || null; filas = []; } }
      else { const grupos = new Map(); filas.forEach(v => (v.atributos || []).forEach(a => { if (!grupos.has(a.nombre)) grupos.set(a.nombre, new Set()); grupos.get(a.nombre).add(a.valor); })); grupos.forEach((v,k) => atributo(k, [...v].join(', '))); if (grupos.size) { generado = true; mostrar(); } else if (filas.length) { $('precio').value = filas[0].precio; $('precioCompra').value = filas[0].precioCompra ?? ''; $('stock').value = filas[0].stock; varianteSimpleId = filas[0].id || null; filas = []; } }
    } catch (_) { $('aviso').textContent = 'No se pudieron recuperar los datos ingresados.'; }
  }
  const servidor = JSON.parse($('error-campo').textContent);
  if (servidor.campo) {
    const partes = servidor.campo.split('.'); let control = null;
    if (partes[0] === 'unidades') control = $('unidades').children[Number(partes[1])]?.querySelector(partes[2] === 'id' ? '.unidad' : '.factor');
    else if (partes[0] === 'atributos') control = $('atributos').children[Number(partes[1])]?.querySelector(partes[2] === 'nombre' ? '.atributo' : '.valores');
    else if (partes[0] === 'variantes') control = $('atributos').children.length ? $('variantes').children[Number(partes[1])]?.querySelector('.' + partes[2]) : $(partes[2] === 'imagen' ? 'imagen-variante-simple' : partes[2]);
    else control = $(servidor.campo);
    if (control) { error(control, servidor.mensaje); enfocar(control); }
    else $('aviso').textContent = servidor.mensaje;
  }
})();
