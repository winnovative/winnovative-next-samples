using System;
using System.IO;

// Use Winnovative Namespace
using Winnovative.Pdf.Next;

namespace PdfToPdfaSample
{
    public static class Program
    {
        public static void Main()
        {
            // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.LicenseKey = "your-license-key";

            byte[] inputPdfBytes = File.ReadAllBytes("Report.pdf");

            PdfStandardConverter standardConverter = new PdfStandardConverter
            {
                PdfStandard = PdfStandard.PdfA2b
            };

            // The password is null for a document that is not protected
            standardConverter.ConvertToFile(inputPdfBytes, "Report_PDFA.pdf", null);

            PdfStandardConversionResult result = standardConverter.Result;
            Console.WriteLine("Converted to " + result.PdfStandard);
            Console.WriteLine("Fonts embedded: " + result.FontsEmbedded.Length);
            Console.WriteLine("Actions removed: " + result.ActionsRemoved);
            Console.WriteLine("Annotations removed: " + result.AnnotationsRemoved);
            Console.WriteLine("Attached files removed: " + result.AttachmentsRemoved.Length);
            Console.WriteLine("Password protection removed: " + result.EncryptionRemoved);

            foreach (string fontName in result.FontsNotEmbedded)
                Console.WriteLine("Font not embedded: " + fontName);

            foreach (string issue in result.RemainingIssues)
                Console.WriteLine("Remaining issue: " + issue);
        }
    }
}
