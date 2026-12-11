# SPEC 02 — Listado de productos y variantes

> **Estado:** Implementado
> **Dependencias:** SPEC 01
> **Fecha:** 2026-12-11
> **Objetivo:** Permitir al administrador consultar productos agrupados con sus variantes y unidades de medida.

## Alcance

**Incluye:**

- Una opción «Productos» en el menú de administración y una página de consulta accesible solo para el rol `ADMIN`.
- Listado paginado de productos con búsqueda por nombre, marca, categorías y unidad principal visibles.
- Despliegue de las variantes de cada producto con sus atributos, SKU, precio y stock.
- Un desplegable pequeño por producto para consultar su unidad principal y unidades secundarias con sus factores de conversión.
- Botones «Nuevo producto» y «Editar producto» visibles y deshabilitados; controles funcionales para buscar, paginar y desplegar información, con iconos de Lucide.
- Estados de catálogo vacío y búsqueda sin resultados, y presentación adaptable a pantallas pequeñas.

**Fuera de alcance:**

- Crear, editar o eliminar productos, variantes y unidades.
- Buscar por SKU, filtrar por otros campos y gestionar inventario o precios.
- Cambios en el modelo persistido, migraciones y carga de imágenes.

## Modelo de datos

No se agregan entidades ni columnas. Se consulta el modelo de la SPEC 01: `Producto`, su `Marca`, categorías, unidades y variantes, junto con los atributos y valores de estas. El precio y el stock corresponden a la variante y se expresan en la unidad principal; el factor de una unidad secundaria indica cuántas unidades principales contiene.

El listado utiliza modelos de lectura con nombre, marca, categorías, unidad principal, unidades secundarias y variantes; cada variante contiene SKU, precio, stock y pares de nombre de atributo y valor. El resultado incluye el término de búsqueda, página actual, total de páginas y total de productos coincidentes. Una variante sin atributos se identifica como «Sin atributos».

## Plan de implementación

1. Agregar una consulta de lectura paginada en `Domain/Repository/IProductoRepository.cs` e implementarla en `Infrastructure/Repositories/ProductoRepository.cs`, con búsqueda por nombre y orden estable por nombre e identificador. Cargar los datos relacionados de los productos de la página sin modificar los registros.
2. Incorporar el caso de uso de consulta en `Domain/UseCases/Productos` y los modelos de presentación en `Presentation/Models`; mantener la búsqueda y la paginación en la consulta, con 10 productos por página.
3. Crear `Presentation/Controllers/ProductosController.cs` con acceso restringido al rol `ADMIN` y una acción de listado que reciba `buscar` y `pagina`; agregar la opción «Productos» para administradores en `Presentation/Views/Shared/_Layout.cshtml`.
4. Crear `Presentation/Views/Productos/Index.cshtml` con búsqueda, listado, paginación y botones deshabilitados. Usar iconos de Lucide como SVG, siguiendo el patrón de iconos existente, con etiquetas accesibles.
5. Incorporar los controles de despliegue de variantes y unidades en la vista, accesibles por teclado y con estado expandido identificable; comprobar el contenido con los datos de ejemplo y los estados vacíos.

## Criterios de aceptación

- [x] Un administrador autenticado puede abrir Productos desde el menú; el menú no aparece para otros roles y la ruta también restringe el acceso a `ADMIN`.
- [x] Cada página muestra hasta 10 productos y el total corresponde a productos, no a variantes; al cambiar de página se conserva la búsqueda.
- [x] Buscar por nombre devuelve productos coincidentes y permite limpiar la búsqueda; el SKU no se utiliza como criterio de búsqueda.
- [x] Cada producto muestra nombre, marca, categorías y unidad principal; si no tiene categorías se indica «Sin categorías».
- [x] Al desplegar un producto se muestran todas sus variantes, sus atributos o «Sin atributos», SKU, precio y stock; se puede volver a contraer.
- [x] El desplegable de unidades muestra la unidad principal y cada unidad secundaria con su factor; cuando no hay secundarias indica «Sin unidades secundarias».
- [x] «Nuevo producto» y «Editar producto» aparecen deshabilitados y no ejecutan acciones ni llevan a rutas inexistentes.
- [x] Los controles de despliegue y búsqueda funcionan con teclado y tienen nombres accesibles; los iconos decorativos no sustituyen sus etiquetas.
- [x] Se distinguen un catálogo vacío y una búsqueda sin coincidencias; el listado sigue siendo utilizable en una pantalla pequeña.
- [x] El proyecto compila y la consulta no altera los productos ni sus variantes.

## Decisiones tomadas y descartadas

- **Productos agrupados:** conservan el contexto del catálogo y evitan repetir los datos comunes de cada variante. Se descarta por ahora una fila principal independiente por variante.
- **Búsqueda por nombre:** cubre la navegación inicial; la búsqueda por SKU se deja para después.
- **Desplegable pequeño para unidades:** permite consultar los factores sin ocupar espacio permanente en la tabla; se descarta una ventana superpuesta.
- **Botones de creación y edición deshabilitados:** muestran acciones previstas sin incorporar el CRUD a esta entrega.
- **Acceso exclusivo a `ADMIN`:** tanto el menú como la ruta deben respetar la autorización.

## Lo que no incluye esta especificación

- CRUD de productos, variantes o unidades.
- Búsqueda por SKU y filtros adicionales.
- Migraciones, movimientos de inventario y carga de imágenes.
