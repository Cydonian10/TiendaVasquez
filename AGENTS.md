# Formularios

- En formularios nuevos o modificados, utiliza los componentes y clases vigentes de DaisyUI 5. Para campos con etiqueta, usa `fieldset` y `fieldset-legend`, y aplica `input`, `select` o `textarea` según corresponda.
- Asocia cada control con una etiqueta accesible mediante `label` y `for`/`id` o `asp-for`. Mantén accesibles las indicaciones y los mensajes de validación.
- Evita `form-control`, `input-bordered`, `select-bordered` y `textarea-bordered`. Usa anchos adaptables y aplica las mismas pautas a los campos generados por JavaScript.
- Al añadir clases a vistas o JavaScript, asegúrate de que Tailwind las incluya y reconstruye el CSS con `npm run css:build`.
