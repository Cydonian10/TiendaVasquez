# SPEC 01 — Modelo de productos y variantes

> **Estado:** Implementado
> **Dependencias:** Ninguna
> **Fecha:** 2026-12-10
> **Objetivo:** Definir y persistir productos con variantes, categorías, atributos y unidades de medida en PostgreSQL.

## Alcance

**Incluye:**

- Entidades de dominio, configuraciones de EF Core, migración y registro en `ApplicationDbContext`.
- Generación y asignación del SKU al crear una variante.
- Reglas para guardar productos y variantes de manera consistente, incluso ante operaciones concurrentes.
- Datos de ejemplo idempotentes únicamente en desarrollo.

**Fuera de alcance:**

- Pantallas, controladores, API y operaciones CRUD completas.
- Compras, ventas, movimientos de inventario y conversión de precios por unidad.
- Carga o almacenamiento de archivos de imagen; solo se guardan sus URL.

## Modelo de datos

Las entidades viven en `Domain/Entities`, sus configuraciones en `Infrastructure/Persistence/Configurations` y las tablas en PostgreSQL. Los identificadores son claves primarias y las relaciones indicadas son claves foráneas.

| Entidad / tabla | Campos y relaciones |
| --- | --- |
| `Marca` / `marcas` | `Id`, `Nombre`. |
| `Categoria` / `categorias` | `Id`, `Nombre`. |
| `UnidadMedida` / `unidades_medida` | `Id`, `Nombre`. |
| `Producto` / `productos` | `Id`, `Nombre`, `Descripcion` opcional, `ImagenUrl` opcional, `MarcaId` obligatorio. |
| `ProductoCategoria` / `producto_categorias` | `ProductoId`, `CategoriaId`; clave compuesta para evitar asociaciones repetidas. |
| `ProductoUnidadMedida` / `producto_unidades_medida` | `ProductoId`, `UnidadMedidaId`, `FactorConversion`, `EsPrincipal`; clave compuesta por producto y unidad. |
| `Variante` / `variantes` | `Id`, `ProductoId`, `Sku`, `Precio`, `Stock`, `ImagenUrl` opcional, `FirmaAtributos`. |
| `Atributo` / `atributos` | `Id`, `Nombre`; catálogo compartido. |
| `ValorAtributo` / `valores_atributo` | `Id`, `AtributoId`, `Valor`; cada valor pertenece a un atributo. |
| `VarianteAtributo` / `variante_atributos` | `VarianteId`, `AtributoId`, `ValorAtributoId`; clave compuesta por variante y atributo. Una clave foránea compuesta asegura que el valor pertenece al atributo. |

Cada producto tiene una marca, cero o más categorías, una o más variantes y una o más unidades. Cada variante pertenece a un producto y puede carecer de atributos; así se representa un producto sencillo. Una variante puede elegir como máximo un valor por atributo. La URL de imagen del producto y la de cada variante son independientes y opcionales.

El factor indica cuántas unidades principales contiene una unidad: si la principal es unidad, una caja de 12 tiene factor `12`. Es positivo y admite cuatro decimales. Hay exactamente una unidad principal por producto y su factor es `1`. El precio y el stock pertenecen a la variante y se expresan en la unidad principal. El precio admite dos decimales; el stock, cuatro. Ambos pueden ser cero y no pueden ser negativos. Usar columnas decimales de precisión suficiente, por ejemplo `numeric(18,2)` para precio y `numeric(18,4)` para stock y factor.

El SKU es obligatorio y único globalmente. Al crear la variante, se forma con el nombre del producto normalizado en mayúsculas, un guion y seis caracteres alfanuméricos aleatorios, por ejemplo `PANTALON-A7B9K2`. Si hay colisión se genera otro código. Una vez asignado, no cambia aunque cambien el nombre o los atributos. La base de datos mantiene un índice único para resolver también colisiones concurrentes; el mecanismo de creación reintenta ante una colisión de SKU.

Para impedir combinaciones repetidas dentro del mismo producto, `FirmaAtributos` representa de forma canónica los identificadores de los pares atributo-valor, ordenados por atributo; la firma vacía representa una variante sin atributos. Un índice único sobre `(ProductoId, FirmaAtributos)` impide guardar combinaciones duplicadas, incluida una segunda variante sin atributos. El mecanismo de escritura crea o actualiza la firma y las asociaciones en una sola transacción y controla las escrituras concurrentes. No se deben actualizar asociaciones de atributos por fuera de ese mecanismo, pues desincronizarían la firma.

La base de datos restringe factores inválidos, precio o stock negativos y más de una unidad principal por producto. La creación y modificación de productos debe guardar transaccionalmente el producto junto con exactamente una unidad principal; la regla de al menos una principal se verifica en el mecanismo de escritura. Se impide borrar marcas, categorías, unidades y atributos mientras estén en uso. La eliminación de datos de ejemplo no forma parte de esta especificación.

## Plan de implementación

1. Agregar las entidades de catálogos y producto, sus configuraciones, relaciones y conjuntos en `Infrastructure/Persistence/ApplicationDbContext.cs`; generar una migración aplicable y comprobar que el proyecto compila.
2. Agregar unidades por producto, variantes y sus configuraciones, índices y restricciones; incorporar la migración correspondiente y comprobar que se aplica.
3. Agregar atributos, valores y asociaciones de variante, incluidas las claves que aseguran la pertenencia del valor y la firma única; generar la migración y comprobar su aplicación.
4. Implementar la generación de SKU y el mecanismo transaccional de escritura para mantener unidad principal, firma y atributos coherentes; verificar colisiones y duplicados.
5. Agregar `Infrastructure/Persistence/Seeders/CatalogoSeeder.cs` y conectarlo a la inicialización existente en `Program.cs` solo en desarrollo. Crear de forma idempotente una marca, categorías, unidades, atributos, valores y un pantalón con variantes y unidades; comprobar que ejecutar el seeder dos veces no duplica datos.

## Criterios de aceptación

- [x] Las migraciones se aplican a PostgreSQL y el proyecto compila.
- [x] Un producto puede tener varias categorías y una marca obligatoria, descripción e imagen opcionales.
- [x] Un producto sencillo puede tener una variante sin atributos con precio y stock.
- [x] Un producto con variantes puede tener talla y color, y cada variante admite como máximo un valor por atributo.
- [x] Se rechaza asociar a un atributo un valor que pertenece a otro.
- [x] Se rechazan dos variantes del mismo producto con la misma combinación, incluso si los atributos se proporcionan en orden distinto o ambos conjuntos están vacíos.
- [x] La escritura rechaza un producto sin unidad principal o con más de una; la principal tiene factor `1` y los demás factores son positivos.
- [x] Una caja con factor `12` representa 12 unidades principales; precio y stock se guardan por variante en la unidad principal.
- [x] Se rechazan precio, stock o factores inválidos y se admiten las precisiones acordadas.
- [x] El SKU tiene el formato acordado, es único, sobrevive a cambios de nombre y atributos y se reintenta ante una colisión.
- [x] No se puede eliminar una marca, categoría, unidad o atributo mientras esté en uso.
- [x] En desarrollo, el ejemplo de pantalón se crea sin duplicarse al ejecutar dos veces el seeder; fuera de desarrollo no se insertan esos datos de ejemplo.

## Decisiones tomadas y descartadas

- **Datos de ejemplo mediante un seeder de desarrollo:** `HasData` en la migración cargaría esos ejemplos también en producción.
- **Unidades por producto:** todas sus variantes comparten la unidad principal y sus factores.
- **Precio y stock por variante:** no se guardan precios ni existencias independientes por unidad alternativa.
- **SKU generado y estable:** nombre normalizado más código aleatorio, en lugar de depender de atributos que pueden cambiar.
- **Catálogos compartidos:** los atributos y sus valores se reutilizan entre productos.
- **Una variante sin atributos:** permite representar productos sencillos sin mover el precio ni el stock al producto.
- **Firma canónica por variante:** permite un índice único para combinaciones de valores; su mantenimiento transaccional forma parte de la escritura.

## Riesgos identificados

| Riesgo | Mitigación |
| --- | --- |
| Modificar atributos directamente desincroniza la firma. | Centralizar las escrituras en el mecanismo transaccional y verificar la consistencia en pruebas. |
| Una modificación parcial deja al producto sin unidad principal. | Guardar los cambios en una transacción y validar antes de confirmar. |
| Dos creaciones simultáneas generan el mismo SKU o combinación. | Índices únicos en PostgreSQL y reintento específico ante colisión de SKU. |

## Lo que no incluye esta especificación

- Interfaces de usuario, API y CRUD completos.
- Ventas, compras, movimientos de inventario o precios por unidad alternativa.
- Subida de imágenes.
