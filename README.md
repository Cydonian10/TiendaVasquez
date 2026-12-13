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
dotnet user-secrets set 'UserAdmin:AdminUser' 'admin@ejemplo.com'
dotnet user-secrets set 'UserAdmin:AdminPassword' '<contraseña inicial>'
dotnet ef database update
dotnet run
```

La contraseña y los demás valores de la cadena de conexión deben coincidir con `.env`. Si cambias `POSTGRES_PORT`, actualiza también `Port` en la cadena de conexión. El archivo `.env` configura Compose; la aplicación obtiene la cadena desde secretos de usuario o la variable de entorno `ConnectionStrings__DefaultConnection`. El volumen `postgres_data` conserva los datos al detener el contenedor con `docker compose down`. Los valores de usuario, contraseña y base de datos inicializan un volumen nuevo; cambiarlos después no modifica una base existente. La sección «Tareas» contiene un ejemplo CRUD con validación, mapeo manual, casos de uso y repositorios.

El inicio de sesión usa correo electrónico. Configura un correo en `UserAdmin:AdminUser` y reemplaza la contraseña de ejemplo por una que cumpla la política de Identity. Al aplicar las migraciones se crean los roles y, si proporcionaste ambas claves, la cuenta inicial con rol `ADMIN`. Si la cuenta ya es administradora, conserva su contraseña. Si el correo pertenece a una cuenta con otro rol, el arranque señala el conflicto y conserva ese rol.

Para recompilar los estilos automáticamente, ejecuta `npm run css:watch` en otra terminal. Antes de publicar, ejecuta `npm run css:build`. Fredoka se carga desde Google Fonts: admite 400 y 600 y llega hasta 700; al solicitar 800, el navegador utiliza el peso más cercano disponible.

Los componentes visuales utilizan daisyUI sobre Tailwind CSS v4. Para botones, usa clases como `btn btn-primary`, `btn btn-ghost` o `btn btn-error`; el tema predeterminado se configura en `Styles/tailwind.css`.

Para un campo con sugerencias filtrables y valores ncuevos, añade `data-buscador` a un `input` asociado mediante `list` a un `datalist`. El layout carga el comportamiento compartido automáticamente; conserva una etiqueta accesible y un `id` único para el `datalist`. Para campos añadidos dinámicamente, llama a `inicializarBuscadores(contenedor)` después de insertarlos.

```html
<label for="marca">Marca</label>
<input id="marca" class="input w-full" data-buscador list="marcas" />
<datalist id="marcas"><option value="Bosch"></option></datalist>
```

## Correr Producto en desrrollo

`DOTNET_USE_POLLING_FILE_WATCHER=1 dotnet watch run`

## Producción con Docker Compose o Dokploy

Usa `compose.production.yaml` para desplegar la aplicación y PostgreSQL 16. El `Dockerfile` recompila los recursos web, publica .NET en modo Release y ejecuta la aplicación con un usuario sin privilegios. PostgreSQL y la aplicación se comunican por la red de Compose. El servicio `app` escucha en el puerto interno `8080` y está pensado para recibir tráfico HTTPS a través de un proxy inverso. Compose conserva los datos de PostgreSQL y las claves de sesión de ASP.NET Core en volúmenes.

### Variables de entorno

ASP.NET Core carga los User Secrets automáticamente en `Development`. En producción, define las mismas claves mediante variables de entorno y sustituye `:` por `__`. En Dokploy, pega las variables en **Environment**. Para ejecutar Compose directamente, copia `.env.production.example` a `.env.production` y edita el archivo. Guárdalo fuera del control de versiones y limita su lectura al operador. [Configuración de ASP.NET Core](https://learn.microsoft.com/aspnet/core/fundamentals/configuration/?view=aspnetcore-10.0) · [Variables para Compose en Dokploy](https://docs.dokploy.com/docs/core/docker-compose)

```dotenv
POSTGRES_DB=tiendavasquez
POSTGRES_USER=tiendavasquez
POSTGRES_PASSWORD='<misma contraseña PostgreSQL>'
ConnectionStrings__DefaultConnection='Host=postgres;Port=5432;Database=tiendavasquez;Username=tiendavasquez;Password=<misma contraseña PostgreSQL>'

CloudinarySettings__CloudName='<cloud name>'
CloudinarySettings__ApiKey='<api key>'
CloudinarySettings__ApiSecret='<api secret>'

UserAdmin__AdminUser=admin@ejemplo.com
UserAdmin__AdminPassword='<contraseña inicial>'

Database__ApplyMigrationsOnStartup=true
Proxy__RedConfiable=
```

- Reemplaza los valores entre `< >`. Usa el mismo nombre de base, usuario y contraseña en PostgreSQL y en la cadena de conexión. Dentro de Docker, `Host=postgres` apunta al servicio de base de datos. `localhost` sirve para la aplicación que ejecutas en tu equipo con el Compose de desarrollo.
- Completa las tres variables de Cloudinary si vas a subir imágenes. Puedes dejarlas vacías si no vas a usar esa función.
- `UserAdmin__AdminUser` y `UserAdmin__AdminPassword` son opcionales juntas. Después de verificar el acceso del administrador inicial, puedes retirar ambas variables y volver a desplegar. Cambiar la contraseña en estas variables solo afecta la creación de una cuenta nueva.
- En `Proxy__RedConfiable` indica la IP del proxy en formato CIDR, por ejemplo `172.20.0.2/32`, o la subred dedicada que comparte con la aplicación. Usa los valores de tu red. ASP.NET Core utiliza esta configuración para reconocer `X-Forwarded-Proto` y respetar el esquema HTTPS en las redirecciones. [Configuración de proxies en ASP.NET Core](https://learn.microsoft.com/aspnet/core/host-and-deploy/proxy-load-balancer?view=aspnetcore-10.0)

### Despliegue

**Dokploy.** Crea un servicio de tipo **Docker Compose** desde tu repositorio y selecciona `compose.production.yaml` como ruta del archivo. Agrega las variables en **Environment**. En **Domains**, configura tu dominio con HTTPS, selecciona el servicio `app` y usa **Container Port** `8080`. En **Preview Compose** puedes comprobar la red que Dokploy conecta al servicio. Configura `Proxy__RedConfiable` con la IP de Traefik o la subred dedicada correspondiente antes de desplegar. [Dominios para Docker Compose en Dokploy](https://docs.dokploy.com/docs/core/docker-compose/domains)

**Docker Compose desde terminal.** Con `.env.production` completo, ejecuta estos comandos. Conecta tu proxy inverso a la red del proyecto y dirige el dominio al servicio `app:8080`.

```sh
docker compose --env-file .env.production -f compose.production.yaml -p tiendavasquez-prod config --quiet
docker compose --env-file .env.production -f compose.production.yaml -p tiendavasquez-prod up -d --build --wait
docker compose --env-file .env.production -f compose.production.yaml -p tiendavasquez-prod logs -f app
```

Usa el mismo proyecto de Compose en despliegues posteriores para conservar sus volúmenes. Si ya tienes datos en otro proyecto o servidor, respalda y restaura PostgreSQL en el proyecto de destino antes de iniciar la aplicación. Las variables `POSTGRES_*` se usan al inicializar un volumen vacío. Para cambiar credenciales de una base existente, cambia también la contraseña del rol en PostgreSQL.

### Migraciones al iniciar

Por defecto, el Compose de producción espera a PostgreSQL y la aplicación ejecuta `MigrateAsync()` antes de atender peticiones. Eso aplica las migraciones pendientes que vienen compiladas en la imagen y ejecuta la inicialización de roles y del administrador. El usuario de la conexión necesita permisos para aplicar cambios al esquema. Para un despliegue donde aplicas las migraciones por separado, configura `Database__ApplyMigrationsOnStartup=false`. [Aplicación de migraciones con EF Core](https://learn.microsoft.com/ef/core/managing-schemas/migrations/applying)

Cuando cambies el modelo, genera y revisa la migración en desarrollo antes de construir la nueva imagen.

```sh
dotnet ef migrations add NombreDelCambio --output-dir Infrastructure/Persistence/Migrations
```

## Imágenes de productos y variantes

En el formulario de productos puedes arrastrar o elegir una imagen principal y una imagen para cada variante, incluida la variante base. Se admiten archivos JPG, PNG y WebP de hasta 5 MB por imagen y 24 MB en total por guardado.

Configura las credenciales del entorno de Cloudinary en los secretos de desarrollo:

```sh
dotnet user-secrets set 'CloudinarySettings:CloudName' 'tu-cloud-name'
dotnet user-secrets set 'CloudinarySettings:ApiKey' 'tu-api-key'
dotnet user-secrets set 'CloudinarySettings:ApiSecret' 'tu-api-secret'
```

Para un despliegue, configura `CloudinarySettings__CloudName`, `CloudinarySettings__ApiKey` y `CloudinarySettings__ApiSecret` en el entorno del servidor. Al guardar, la aplicación sube los archivos a Cloudinary, que los guarda en WebP con calidad automática. PostgreSQL registra sus URLs HTTPS. Si editas un producto y dejas vacío un selector de imagen, se conserva la imagen actual. Cuando reemplazas una imagen, la aplicación guarda la nueva URL antes de pedir a Cloudinary que borre la anterior. Borra las imágenes subidas por la aplicación que ya no están referenciadas en el catálogo. Si Cloudinary rechaza el borrado, se registra el fallo y el catálogo sigue mostrando la nueva foto.
