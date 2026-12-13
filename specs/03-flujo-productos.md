# Flujo de productos

El módulo permite al rol `ADMIN` listar, crear, editar y eliminar productos. El formulario Razor usa un campo oculto `datos` para enviar el JSON que genera `wwwroot/js/producto-crear.js`.

## Responsabilidades y puntos de entrada

| Ubicación | Responsabilidad |
| --- | --- |
| `Presentation/Controllers/ProductosController.cs` | Rutas, autorización, lectura del JSON, antiforgery, errores del formulario y redirecciones. |
| `Presentation/Models` | Estructura del JSON recibido y datos que leen las vistas Razor. |
| `Presentation/Mappers/ProductoMapper.cs` | Conversión de modelos de formulario a DTOs y de DTOs a modelos de vista. |
| `Domain/UseCases/Productos` | Listar, consultar una edición, cargar catálogos, guardar y eliminar. |
| `Domain/DTOs/Productos` y `Domain/Mappers/ProductoDtoMapper.cs` | Contratos de los casos de uso y conversión de entidades a DTOs de lectura. |
| `Domain/Productos/ValidacionProducto.cs` | Reglas del producto y firmas de combinaciones de atributos. |
| `Domain/Repository/IProductoRepository.cs` e `Infrastructure/Repositories/ProductoRepository*.cs` | Puerto de persistencia e implementación de consultas, resolución de referencias, bloqueo, transacciones y guardado. |

## Lectura y edición

- El listado busca por nombre, ordena por nombre e identificador y pagina de diez en diez. Cada fila muestra marca, categorías, unidades y variantes.
- Para editar, el caso de uso obtiene el agregado y devuelve un DTO. El mapper de presentación reconstruye el JSON para el formulario. Los catálogos de marcas, categorías, unidades, atributos y valores se cargan mediante un caso de uso separado.
- El formulario muestra una categoría. Al editar un producto con varias categorías, el guardado reemplaza la categoría que corresponde al formulario y conserva las demás.

## Escritura

- El caso de uso valida los datos antes del guardado. Los errores con campo vuelven al control correspondiente y los errores generales aparecen en el resumen del formulario. Los datos enviados se conservan cuando hay un error.
- El repositorio comprueba la existencia de las unidades y resuelve las referencias por nombre. La marca, la categoría, los atributos y los valores nuevos se guardan en la misma transacción que el producto.
- La edición bloquea la fila del producto antes de cargar los datos que necesita conservar. Las variantes existentes mantienen identificador y SKU. Si no se selecciona un archivo nuevo, el producto y las variantes conservan sus imágenes. Las variantes nuevas reciben un SKU y el repositorio reintenta ante una colisión de SKU.
- El formulario permite arrastrar o seleccionar imágenes opcionales y las envía mediante multipart. El caso de uso las valida y las sube a Cloudinary, que las guarda en WebP con calidad automática, antes de registrar sus URLs. Si el guardado se rechaza, intenta descartar los archivos nuevos. Tras confirmar una edición, solicita eliminar de Cloudinary las imágenes reemplazadas que subió la aplicación y ya no se usan. Los datos ingresados se recuperan en el formulario y el usuario vuelve a elegir sus archivos.
- La eliminación tiene una pantalla de confirmación y un POST protegido. Conserva la búsqueda y la página de retorno.

## Verificación al cambiar el flujo

1. Compila con `dotnet build` y usa una base de datos PostgreSQL aislada para las pruebas.
2. Crea un producto con unidad principal, unidad secundaria y variantes. Comprueba que el listado muestre las unidades, el stock, el precio y los SKU.
3. Edita una variante y comprueba que conserve su identificador y SKU. Intenta guardar una combinación repetida y verifica que se conserve el formulario y la versión guardada.
4. Elimina el producto desde la confirmación y verifica que desaparezca del listado.
5. Si cambias clases de vistas o JavaScript, ejecuta `npm run css:build`.
