using System;

// Use Winnovative Namespace
using Winnovative.Pdf.Next;

namespace ReducePdfSizeSample
{
    public static class Program
    {
        public static void Main()
        {
            // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.LicenseKey = "your-license-key";

            PdfOptimizer pdfOptimizer = new PdfOptimizer
            {
                CompressObjects = true,
                CompressStreams = true,
                MergeDuplicates = true,
                RemovePrivateData = false
            };

            // Optimize a document made by merging several reports; the password is null for a document that is not protected
            pdfOptimizer.OptimizeToFile("Merged_Reports.pdf", "Merged_Reports_Optimized.pdf", null);

            PdfOptimizationResult result = pdfOptimizer.Result;
            Console.WriteLine("Original size: {0} bytes", result.OriginalSize);
            Console.WriteLine("Optimized size: {0} bytes", result.OptimizedSize);
            Console.WriteLine("Repeated data kept once: {0}", result.DuplicatesMerged);
            Console.WriteLine("Data compressed: {0}", result.StreamsCompressed);
            Console.WriteLine("Password protection removed: {0}", result.EncryptionRemoved);
        }
    }
}
