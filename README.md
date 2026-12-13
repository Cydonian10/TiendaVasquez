# Tienda Vasquez

Aplicación ASP.NET Core MVC con .NET 10, organizada siguiendo el proyecto Aprendiendo:

- `Domain`: entidades, contratos de repositorio y casos de uso de la tienda. Los casos de uso que implementen `ICasoDeUso` se registran automáticamente con alcance por solicitud.
- `Infrastructure`: acceso a datos, configuraciones de entidades, migraciones e implementaciones de repositorios. `ApplicationDbContext` utiliza PostgreSQL y descubre configuraciones de EF Core del ensamblado.
- `Presentation`: controladores, modelos de vista, validadores, mapeadores y vistas Razor en `Presentation/Views`. Los archivos públicos permanecen en `wwwroot`.

FluentValidation registra los validadores del ensamblado en inyección de dependencias; los controladores o servicios deben invocar `ValidateAsync` explícitamente. Mapster dispone de una configuración registrada para cuando sea útil; también se pueden usar mapeadores manuales según cada caso.

## Desarrollo

Requisitos: SDK de .NET 10, Node.js con npm, Docker con Compose y la herramienta `dotnet-ef` compatible con EF Core 10.

```sh
npm install
npm run css:build
npm run dashboard:build
cp .env.example .env
# Edita .env y establece una contraseña local.
docker compose up -d
dotnet user-secrets set 'ConnectionStrings:DefaultConnection' 'Host=localhost;Port=5432;Database=tiendavasquez;Username=tiendavasquez;Password=cambia-esta-clave-local'
dotnet ef database update
dotnet run
```

La contraseña y los demás valores de la cadena de conexión deben coincidir con `.env`. Si cambias `POSTGRES_PORT`, actualiza también `Port` en la cadena de conexión. El archivo `.env` configura Compose; la aplicación obtiene la cadena desde secretos de usuario o la variable de entorno `ConnectionStrings__DefaultConnection`. El volumen `postgres_data` conserva los datos al detener el contenedor con `docker compose down`. Los valores de usuario, contraseña y base de datos inicializan un volumen nuevo; cambiarlos después no modifica una base existente. La sección «Tareas» contiene un ejemplo CRUD con validación, mapeo manual, casos de uso y repositorios.

Para recompilar los estilos automáticamente, ejecuta `npm run css:watch` en otra terminal. Antes de publicar, ejecuta `npm run css:build`. Fredoka se carga desde Google Fonts: admite 400 y 600 y llega hasta 700; al solicitar 800, el navegador utiliza el peso más cercano disponible.

Los componentes visuales utilizan daisyUI sobre Tailwind CSS v4. Para botones, usa clases como `btn btn-primary`, `btn btn-ghost` o `btn btn-error`; el tema predeterminado se configura en `Styles/tailwind.css`.

Para un campo con sugerencias filtrables y valores nuevos, añade `data-buscador` a un `input` asociado mediante `list` a un `datalist`. El layout carga el comportamiento compartido automáticamente; conserva una etiqueta accesible y un `id` único para el `datalist`. Para campos añadidos dinámicamente, llama a `inicializarBuscadores(contenedor)` después de insertarlos.

```html
<label for="marca">Marca</label>
<input id="marca" class="input w-full" data-buscador list="marcas" />
<datalist id="marcas"><option value="Bosch"></option></datalist>
```

## Correr Producto en desrrollo

`DOTNET_USE_POLLING_FILE_WATCHER=1 dotnet watch run`

## Imágenes de productos y variantes

En el formulario de productos puedes arrastrar o elegir una imagen principal y una imagen para cada variante, incluida la variante base. Se admiten archivos JPG, PNG y WebP de hasta 5 MB por imagen y 24 MB en total por guardado.

Configura las credenciales del entorno de Cloudinary en los secretos de desarrollo:

```sh
dotnet user-secrets set 'CloudinarySettings:CloudName' 'tu-cloud-name'
dotnet user-secrets set 'CloudinarySettings:ApiKey' 'tu-api-key'
dotnet user-secrets set 'CloudinarySettings:ApiSecret' 'tu-api-secret'
```

Para un despliegue, configura `CloudinarySettings__CloudName`, `CloudinarySettings__ApiKey` y `CloudinarySettings__ApiSecret` en el entorno del servidor. Al guardar, la aplicación sube los archivos a Cloudinary, que los guarda en WebP con calidad automática. PostgreSQL registra sus URLs HTTPS. Si editas un producto y dejas vacío un selector de imagen, se conserva la imagen actual. Cuando reemplazas una imagen, la aplicación guarda la nueva URL antes de pedir a Cloudinary que borre la anterior. Borra las imágenes subidas por la aplicación que ya no están referenciadas en el catálogo. Si Cloudinary rechaza el borrado, se registra el fallo y el catálogo sigue mostrando la nueva foto.
