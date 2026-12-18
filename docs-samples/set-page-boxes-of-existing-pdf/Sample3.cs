using System;

// Use Winnovative Namespace
using Winnovative.Pdf.Next;

namespace PdfPageBoxesSample
{
    public static class Program
    {
        public static void Main()
        {
            // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.LicenseKey = "your-license-key";

            // Bleed margin of 9 points (1/8 inch) around the finished page
            const float bleed = 9;

            using PdfEditor pdfEditor = new PdfEditor("Brochure.pdf", null);

            for (int pageNumber = 1; pageNumber <= pdfEditor.PageCount; pageNumber++)
            {
                PdfRectangleF mediaBox = pdfEditor.GetPdfPageInfo(pageNumber).MediaBox;

                // The finished page is the media box without the bleed margin
                PdfRectangleF trimBox = new PdfRectangleF(bleed, bleed, mediaBox.Width - 2 * bleed, mediaBox.Height - 2 * bleed);
                pdfEditor.SetPageBox(pageNumber, PdfPageBox.TrimBox, trimBox);

                // The content can extend to the edge of the media box
                pdfEditor.SetPageBox(pageNumber, PdfPageBox.BleedBox, new PdfRectangleF(0, 0, mediaBox.Width, mediaBox.Height));

                PdfPageInfo pageInfo = pdfEditor.GetPdfPageInfo(pageNumber);
                Console.WriteLine("Page {0}: trim box {1} x {2} points", pageNumber, pageInfo.TrimBox.Width, pageInfo.TrimBox.Height);
            }

            pdfEditor.SaveToFile("Brochure_Print.pdf");
        }
    }
}
