using System;
using System.IO;

// Use Winnovative Namespace
using Winnovative.Pdf.Next;

namespace PdfAnnotationsSample
{
    public static class Program
    {
        public static void Main()
        {
            // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.LicenseKey = "your-license-key";

            byte[] inputPdfBytes = File.ReadAllBytes("Reviewed_Document.pdf");

            using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, null);

            for (int pageNumber = 1; pageNumber <= pdfEditor.PageCount; pageNumber++)
            {
                foreach (PdfAnnotationInfo annotation in pdfEditor.GetAnnotations(pageNumber))
                {
                    Console.WriteLine("Page {0}, {1} at ({2}, {3}), {4}: {5}", annotation.PageNumber, annotation.Type,
                        annotation.Bounds.X, annotation.Bounds.Y, annotation.Author, annotation.Contents);

                    if (annotation.Type == "Text")
                    {
                        // Keep the notes, signed by the final reviewer
                        annotation.Author = "Final Reviewer";
                        pdfEditor.UpdateAnnotation(annotation);
                    }
                    else if (annotation.Type == "StrikeOut")
                    {
                        // Remove the strike out marks with their replies
                        pdfEditor.RemoveAnnotation(annotation);
                    }
                }
            }

            pdfEditor.SaveToFile("Reviewed_Document_Updated.pdf");
        }
    }
}
