using MigraDoc.DocumentObjectModel;
using MigraDoc.Rendering;
using PdfSharp.Fonts;
using TiendaVasquez.Presentation.Models;

namespace TiendaVasquez.Presentation.Pdf;

public sealed class TicketVentaPdf
{
    static TicketVentaPdf() => GlobalFontSettings.FontResolver = new FuenteTicket();

    public byte[] Generar(TicketVentaViewModel ticket)
    {
        var documento = new Document();
        documento.Info.Title = $"Ticket {ticket.Venta.Numero} · Tienda Vasquez";
        var estilo = documento.Styles[StyleNames.Normal]!;
        estilo.Font.Name = "Lato";
        estilo.Font.Size = 9;

        var seccion = documento.AddSection();
        seccion.PageSetup.PageWidth = Unit.FromMillimeter(80);
        seccion.PageSetup.PageHeight = Unit.FromMillimeter(200);
        seccion.PageSetup.LeftMargin = Unit.FromMillimeter(5);
        seccion.PageSetup.RightMargin = Unit.FromMillimeter(5);
        seccion.PageSetup.TopMargin = Unit.FromMillimeter(6);
        seccion.PageSetup.BottomMargin = Unit.FromMillimeter(6);

        var tienda = seccion.AddParagraph("Tienda Vasquez");
        tienda.Format.Font.Size = 15;
        tienda.Format.Font.Bold = true;
        tienda.Format.Alignment = ParagraphAlignment.Center;
        var numero = seccion.AddParagraph($"Ticket {ticket.Venta.Numero}");
        numero.Format.Alignment = ParagraphAlignment.Center;
        numero.Format.SpaceAfter = Unit.FromPoint(7);
        seccion.AddParagraph(ticket.Venta.Fecha);
        seccion.AddParagraph($"Atendió: {ticket.Vendedor}");
        if (ticket.Venta.ClienteNombre is { } cliente)
            seccion.AddParagraph($"Cliente: {cliente}");

        var pago = seccion.AddParagraph($"Medio de pago: {ticket.Venta.MedioPago}");
        pago.Format.SpaceAfter = Unit.FromPoint(6);

        foreach (var linea in ticket.Detalles)
        {
            var nombre = seccion.AddParagraph(linea.Producto);
            nombre.Format.Font.Bold = true;
            nombre.Format.KeepWithNext = true;
            nombre.Format.SpaceBefore = Unit.FromPoint(4);
            var detalle = seccion.AddParagraph(string.IsNullOrEmpty(linea.Variante)
                ? linea.Sku : $"{linea.Variante} · {linea.Sku}");
            detalle.Format.KeepWithNext = true;
            seccion.AddParagraph($"{linea.Cantidad} × {linea.Unidad} · {linea.PrecioUnitario}").Format.KeepWithNext = true;
            if (linea.Descuento is { } descuento)
                seccion.AddParagraph($"Descuento ({linea.TipoDescuento}): -{descuento}").Format.KeepWithNext = true;
            var subtotal = seccion.AddParagraph(linea.Importe);
            subtotal.Format.Alignment = ParagraphAlignment.Right;
        }

        if (ticket.DescuentoTotal is { } descuentoTotal)
            seccion.AddParagraph($"Descuento total   -{descuentoTotal}").Format.Alignment = ParagraphAlignment.Right;

        var total = seccion.AddParagraph($"Total   {ticket.Venta.Total}");
        total.Format.Font.Size = 12;
        total.Format.Font.Bold = true;
        total.Format.Alignment = ParagraphAlignment.Right;
        total.Format.SpaceBefore = Unit.FromPoint(7);
        if (ticket.EfectivoRecibido is { } recibido)
        {
            total.Format.KeepWithNext = true;
            var efectivo = seccion.AddParagraph($"Efectivo recibido   {recibido}");
            efectivo.Format.Alignment = ParagraphAlignment.Right;
            efectivo.Format.KeepWithNext = true;
            seccion.AddParagraph($"Vuelto   {ticket.Vuelto}").Format.Alignment = ParagraphAlignment.Right;
        }

        var render = new PdfDocumentRenderer { Document = documento };
        render.RenderDocument();
        using var salida = new MemoryStream();
        using var pdf = render.PdfDocument;
        pdf.Save(salida, false);
        return salida.ToArray();
    }

    private sealed class FuenteTicket : IFontResolver
    {
        public FontResolverInfo ResolveTypeface(string familyName, bool bold, bool italic) =>
            new(bold ? "Lato-Bold" : "Lato-Regular");

        public byte[] GetFont(string faceName)
        {
            using var archivo = typeof(TicketVentaPdf).Assembly.GetManifestResourceStream(
                $"TiendaVasquez.Presentation.Pdf.Fonts.{faceName}.ttf")
                ?? throw new InvalidOperationException("No se encontró la fuente del ticket.");
            using var fuente = new MemoryStream();
            archivo.CopyTo(fuente);
            return fuente.ToArray();
        }
    }
}
