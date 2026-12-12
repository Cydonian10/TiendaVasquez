# Formularios

- En formularios nuevos o modificados, utiliza los componentes y clases vigentes de DaisyUI 5. Para campos con etiqueta, usa `fieldset` y `fieldset-legend`, y aplica `input`, `select` o `textarea` según corresponda.
- Asocia cada control con una etiqueta accesible mediante `label` y `for`/`id` o `asp-for`. Mantén accesibles las indicaciones y los mensajes de validación.
- Evita `form-control`, `input-bordered`, `select-bordered` y `textarea-bordered`. Usa anchos adaptables y aplica las mismas pautas a los campos generados por JavaScript.
- Al añadir clases a vistas o JavaScript, asegúrate de que Tailwind las incluya y reconstruye el CSS con `npm run css:build`.

# Arquitectura

- Los controladores reciben modelos de `Presentation/Models`, manejan HTTP y llaman a casos de uso. Las vistas Razor reciben modelos de presentación con los datos que necesitan.
- Los mappers manuales de `Presentation/Mappers` convierten modelos de formulario a DTOs de entrada y DTOs de salida a modelos de vista. Los mappers de `Domain/Mappers` convierten entidades o datos de lectura a DTOs, incluidas las proyecciones reutilizadas por los repositorios.
- Define los contratos de entrada y salida en `Domain/DTOs`. Los casos de uso validan y coordinan operaciones mediante las interfaces de `Domain/Repository`.
- Implementa consultas, transacciones y traducción de errores de persistencia en `Infrastructure`. Los controladores trabajan con resultados de los casos de uso. Registra las implementaciones en `Program.cs` y usa `ICasoDeUso` para el registro de casos de uso.

# Productos

- Sigue el [flujo de productos](specs/03-flujo-productos.md) al cambiar el listado, los formularios o el guardado.
- Conserva los SKU de las variantes existentes, la unidad principal con factor 1 y la unicidad de combinaciones de atributos. Guarda el producto y las referencias nuevas en la misma transacción.
- Verifica el listado, la creación, la edición y la eliminación con PostgreSQL de prueba. Comprueba los errores de validación y la recuperación de los datos del formulario.
