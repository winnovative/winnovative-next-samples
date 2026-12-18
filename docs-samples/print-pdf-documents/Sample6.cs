using System;
using System.Threading;
using System.Threading.Tasks;

// Use Winnovative Namespace
using Winnovative.Pdf.Next;

namespace PrintPdfSample
{
    public static class Program
    {
        public static async Task Main()
        {
            // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.LicenseKey = "your-license-key";

            string printerName = PdfPrinter.GetDefaultPrinterName();
            if (printerName == null)
            {
                Console.WriteLine("There is no default printer");
                return;
            }

            PdfPrinterCapabilities capabilities = PdfPrinter.GetPrinterCapabilities(printerName);

            PdfPrinter pdfPrinter = new PdfPrinter
            {
                PrinterName = printerName,
                JobName = "Monthly Report",
                PageRanges = "1-10",
                Copies = 1,
                // Print on both sides only when the printer can do it
                Duplex = capabilities.DuplexSupported ? PdfPrinterDuplex.LongEdge : PdfPrinterDuplex.OneSided,
                ColorMode = capabilities.ColorSupported ? PdfPrinterColorMode.Color : PdfPrinterColorMode.Grayscale,
                Scaling = PdfPrinterScaling.ShrinkToFit,
                Resolution = 300
            };

            pdfPrinter.PrintPage += (sender, e) =>
                Console.WriteLine("Sheet side {0} of {1}: page {2}", e.SheetNumber, e.SheetCount, e.PageNumber);

            using CancellationTokenSource cancellation = new CancellationTokenSource(TimeSpan.FromMinutes(5));

            try
            {
                PdfPrinterResult result = await pdfPrinter.PrintAsync("Monthly_Report.pdf", cancellation.Token);
                Console.WriteLine("Sent {0} pages to {1}, job {2}", result.PageCount, result.PrinterName, result.JobId);
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("The print job was cancelled");
            }
            catch (PdfException ex)
            {
                Console.WriteLine("The document could not be printed: " + ex.Message);
            }
        }
    }
}
