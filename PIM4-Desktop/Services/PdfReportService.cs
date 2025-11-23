using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using PIM4_Desktop.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace PIM4_Desktop.Services
{
    public class PdfReportService
    {
        public void GeneratePdf(List<Ticket> tickets, string summary)
        {
            using var document = new PdfDocument();
            document.Info.Title = "Relatório de Chamados - Help-me";

            var page = document.AddPage();
            var gfx = XGraphics.FromPdfPage(page);

            var fontTitle = new XFont("Arial", 20, XFontStyle.Bold);
            var fontHeader = new XFont("Arial", 12, XFontStyle.Bold);
            var fontItem = new XFont("Arial", 10, XFontStyle.Regular);

            int yPoint = 40;

            var brushPrimary = new XSolidBrush(XColor.FromArgb(49, 30, 111));

            gfx.DrawString("Relatório de Suporte Técnico | Help-me", fontTitle, brushPrimary,
                new XRect(0, yPoint, page.Width, page.Height), XStringFormats.TopCenter);

            yPoint += 40;
            gfx.DrawString($"Gerado em: {DateTime.Now:dd/MM/yyyy HH:mm}", fontItem, XBrushes.Black, 40, yPoint);
            yPoint += 20;
            gfx.DrawString($"Resumo: {summary}", fontHeader, XBrushes.DarkGray, 40, yPoint);
            yPoint += 40;

            gfx.DrawString("ID", fontHeader, brushPrimary, 40, yPoint);
            gfx.DrawString("TÍTULO DO CHAMADO", fontHeader, brushPrimary, 80, yPoint);
            gfx.DrawString("STATUS", fontHeader, brushPrimary, 400, yPoint);
            gfx.DrawString("DATA", fontHeader, brushPrimary, 500, yPoint);

            yPoint += 10;
            gfx.DrawLine(XPens.LightGray, 40, yPoint, page.Width - 40, yPoint);
            yPoint += 20;

            foreach (var t in tickets)
            {
                if (yPoint > page.Height - 50)
                {
                    page = document.AddPage();
                    gfx = XGraphics.FromPdfPage(page);
                    yPoint = 40;
                }

                gfx.DrawString(t.Id.ToString(), fontItem, XBrushes.Black, 40, yPoint);

                string tituloAjustado = t.Title.Length > 45 ? t.Title.Substring(0, 42) + "..." : t.Title;
                gfx.DrawString(tituloAjustado, fontItem, XBrushes.Black, 80, yPoint);

                var brushStatus = t.Status == "Resolvido" ? XBrushes.Green : (t.Status == "Aberto" ? XBrushes.Red : XBrushes.Orange);
                gfx.DrawString(t.Status, fontHeader, brushStatus, 400, yPoint);

                gfx.DrawString(t.CreatedAt.ToString("dd/MM/yy"), fontItem, XBrushes.Black, 500, yPoint);

                yPoint += 20;
            }

            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string filename = $"Relatorio_HelpMe_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            string fullPath = Path.Combine(desktopPath, filename);

            document.Save(fullPath);

            try
            {
                var p = new Process();
                p.StartInfo = new ProcessStartInfo(fullPath) { UseShellExecute = true };
                p.Start();
            }
            catch { /* Ignora se não conseguir abrir, o arquivo já está salvo */ }
        }
    }
}