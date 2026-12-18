using System;
using System.Collections.Generic;
using System.IO;

// Use Winnovative Namespace
using Winnovative.Pdf.Next;

namespace PdfTextLinesSample
{
    public static class Program
    {
        public static void Main()
        {
            // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.LicenseKey = "your-license-key";

            byte[] inputPdfBytes = File.ReadAllBytes("Invoice.pdf");

            using PdfRedactor pdfRedactor = new PdfRedactor(inputPdfBytes, null);

            for (int pageNumber = 1; pageNumber <= pdfRedactor.PageCount; pageNumber++)
            {
                List<PdfTextLine> lines = pdfRedactor.GetTextLines(pageNumber);
                Console.WriteLine("Page {0}: {1} lines", pageNumber, lines.Count);

                foreach (PdfTextLine line in lines)
                {
                    Console.WriteLine("  [{0:0.#}, {1:0.#}, {2:0.#}, {3:0.#}] {4}",
                        line.Bounds.Left, line.Bounds.Top, line.Bounds.Right, line.Bounds.Bottom, line.Text);

                    foreach (PdfTextWord word in line.Words)
                    {
                        // The corners of the word along the direction of its text
                        PdfQuadF quad = word.Quad;
                        Console.WriteLine("      {0} from ({1:0.#}, {2:0.#}) to ({3:0.#}, {4:0.#})", word.Text,
                            quad.TopLeft.X, quad.TopLeft.Y, quad.BottomRight.X, quad.BottomRight.Y);
                    }
                }
            }
        }
    }
}
