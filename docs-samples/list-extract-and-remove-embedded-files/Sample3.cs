using System;
using System.IO;

// Use Winnovative Namespace
using Winnovative.Pdf.Next;

namespace PdfEmbeddedFilesSample
{
    public static class Program
    {
        public static void Main()
        {
            // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.LicenseKey = "your-license-key";

            string outputFolder = Path.Combine(Directory.GetCurrentDirectory(), "Attachments");
            Directory.CreateDirectory(outputFolder);

            using PdfEditor pdfEditor = new PdfEditor("Invoice_with_Attachments.pdf", null);

            foreach (PdfEmbeddedFile embeddedFile in pdfEditor.GetEmbeddedFiles())
            {
                Console.WriteLine("{0} ({1}), {2}, panel: {3}, page: {4}", embeddedFile.FileName, embeddedFile.MimeType,
                    embeddedFile.Relationship, embeddedFile.InAttachmentsPanel, embeddedFile.PageNumber);

                // Save the content of the file in the output folder
                byte[] fileData = embeddedFile.GetData();
                File.WriteAllBytes(Path.Combine(outputFolder, Path.GetFileName(embeddedFile.FileName)), fileData);

                // Keep only the XML data of the invoice in the document
                if (embeddedFile.Relationship != PdfAttachmentRelationship.Source)
                    pdfEditor.RemoveEmbeddedFile(embeddedFile);
            }

            pdfEditor.SaveToFile("Invoice_Cleaned.pdf");
        }
    }
}
