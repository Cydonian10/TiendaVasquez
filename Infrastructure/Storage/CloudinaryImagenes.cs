using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using TiendaVasquez.Domain.Repository;

namespace TiendaVasquez.Infrastructure.Storage;

internal sealed class CloudinaryOpciones
{
    public string CloudName { get; set; } = "";
    public string ApiKey { get; set; } = "";
    public string ApiSecret { get; set; } = "";
}

internal sealed class CloudinaryImagenes(
    HttpClient cliente, IOptions<CloudinaryOpciones> opciones, TimeProvider reloj,
    ILogger<CloudinaryImagenes> logger) : IAlmacenImagenes
{
    public async Task<string> SubirAsync(string id, Stream contenido, CancellationToken ct)
    {
        using var formulario = new MultipartFormDataContent();
        Firmar(formulario, new(StringComparer.Ordinal)
        {
            ["allowed_formats"] = "webp",
            ["format"] = "webp",
            ["overwrite"] = "false",
            ["public_id"] = id,
            ["transformation"] = "q_auto"
        });
        var archivo = new StreamContent(contenido);
        archivo.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        formulario.Add(archivo, "file", "imagen");

        try
        {
            using var respuesta = await EnviarAsync("upload", formulario, ct);
            if (respuesta.IsSuccessStatusCode)
            {
                using var json = await JsonDocument.ParseAsync(await respuesta.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
                if (Leer(json, "public_id") == id && Leer(json, "format") == "webp" &&
                    Uri.TryCreate(Leer(json, "secure_url"), UriKind.Absolute, out var url) && url.Scheme == Uri.UriSchemeHttps)
                    return url.AbsoluteUri;
            }

            logger.LogWarning("Cloudinary no confirmó la subida de {Id}. HTTP {Estado}.", id, respuesta.StatusCode);
            if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
            {
                using var json = await JsonDocument.ParseAsync(await respuesta.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
                var mensaje = LeerError(json);
                if (mensaje?.StartsWith("Invalid cloud_name", StringComparison.OrdinalIgnoreCase) == true)
                    throw new AlmacenImagenesException("Cloudinary rechazó el CloudName. Revisa el nombre del entorno en la configuración del servidor.");

                throw new AlmacenImagenesException("Cloudinary rechazó las credenciales. Revisa la clave y el secreto del mismo entorno.");
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or IOException or JsonException ||
            ex is OperationCanceledException && !ct.IsCancellationRequested)
        {
            logger.LogWarning("Falló la subida a Cloudinary de {Id}. {TipoError}.", id, ex.GetType().Name);
        }

        throw new AlmacenImagenesException("No se pudo subir la imagen a Cloudinary. Inténtalo de nuevo.");
    }

    public Task DescartarAsync(string id, CancellationToken ct) => EliminarAsync(id, invalidar: false, ct);

    public Task EliminarReemplazadaAsync(string url, CancellationToken ct)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
            uri.Scheme != Uri.UriSchemeHttps || uri.Host != "res.cloudinary.com" || !uri.IsDefaultPort)
            return Task.CompletedTask;

        var segmentos = uri.AbsolutePath.Split('/');
        if (segmentos is not ["", var nube, "image", "upload", var version, "tiendavasquez", "productos", var archivo] ||
            nube != opciones.Value.CloudName || version.Length < 2 || version[0] != 'v' ||
            !version[1..].All(char.IsAsciiDigit))
            return Task.CompletedTask;

        var partes = archivo.Split('.');
        if (partes is not [var id, "webp" or "jpg" or "jpeg" or "png"] || !Guid.TryParseExact(id, "N", out _))
            return Task.CompletedTask;

        return EliminarAsync($"tiendavasquez/productos/{id}", invalidar: true, ct);
    }

    private async Task EliminarAsync(string id, bool invalidar, CancellationToken ct)
    {
        try
        {
            using var formulario = new MultipartFormDataContent();
            var parametros = new SortedDictionary<string, string>(StringComparer.Ordinal) { ["public_id"] = id };
            if (invalidar)
                parametros["invalidate"] = "true";
            Firmar(formulario, parametros);
            using var respuesta = await EnviarAsync("destroy", formulario, ct);
            if (respuesta.IsSuccessStatusCode)
            {
                using var json = await JsonDocument.ParseAsync(await respuesta.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
                if (Leer(json, "result") is "ok" or "not found")
                    return;
            }

            logger.LogWarning("Cloudinary no confirmó el descarte de {Id}. HTTP {Estado}.", id, respuesta.StatusCode);
        }
        catch (Exception ex) when (ex is HttpRequestException or IOException or JsonException or
            OperationCanceledException or AlmacenImagenesException)
        {
            logger.LogWarning("Falló el descarte en Cloudinary de {Id}. {TipoError}.", id, ex.GetType().Name);
        }
    }

    private Task<HttpResponseMessage> EnviarAsync(string accion, HttpContent formulario, CancellationToken ct) =>
        cliente.PostAsync($"/v1_1/{Uri.EscapeDataString(opciones.Value.CloudName)}/image/{accion}", formulario, ct);

    private void Firmar(MultipartFormDataContent formulario, SortedDictionary<string, string> parametros)
    {
        var config = opciones.Value;
        if (string.IsNullOrWhiteSpace(config.CloudName) || string.IsNullOrWhiteSpace(config.ApiKey) ||
            string.IsNullOrWhiteSpace(config.ApiSecret))
            throw new AlmacenImagenesException("El servidor todavía no tiene configurado Cloudinary.");

        parametros["timestamp"] = reloj.GetUtcNow().ToUnixTimeSeconds().ToString(System.Globalization.CultureInfo.InvariantCulture);
        var texto = string.Join("&", parametros.Select(p => $"{p.Key}={p.Value}"));
        var firma = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(texto + config.ApiSecret)));
        foreach (var (nombre, valor) in parametros)
            formulario.Add(new StringContent(valor), nombre);
        formulario.Add(new StringContent(config.ApiKey), "api_key");
        formulario.Add(new StringContent(firma), "signature");
    }

    private static string? Leer(JsonDocument json, string nombre) =>
        json.RootElement.ValueKind == JsonValueKind.Object && json.RootElement.TryGetProperty(nombre, out var valor)
            && valor.ValueKind == JsonValueKind.String ? valor.GetString() : null;

    private static string? LeerError(JsonDocument json) =>
        json.RootElement.ValueKind == JsonValueKind.Object && json.RootElement.TryGetProperty("error", out var error)
            && error.ValueKind == JsonValueKind.Object && error.TryGetProperty("message", out var mensaje)
            && mensaje.ValueKind == JsonValueKind.String ? mensaje.GetString() : null;
}
