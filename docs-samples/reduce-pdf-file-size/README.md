# Reduce the File Size of PDF Documents

The `PdfOptimizer` class reduces the size of a PDF document you already have, and the pages keep their appearance. The document is written in a compact form, the data stored several times is kept once and the data stored without compression is compressed. The images are not resampled and no content is removed, so the optimized document shows exactly what the source document showed.

Source topic: https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/reduce-pdf-file-size.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Optimize the Document | 9 |
| `Sample2.cs` | Code Sample - Reduce the Size of a PDF File | 34 |

## Sample1.cs: Optimize the Document

```csharp
PdfOptimizer pdfOptimizer = new PdfOptimizer();

// Also remove the page thumbnails and the private data of the applications that made the document
pdfOptimizer.RemovePrivateData = true;

byte[] optimizedPdf = pdfOptimizer.Optimize(inputPdfBytes, null);

PdfOptimizationResult result = pdfOptimizer.Result;
Console.WriteLine("{0} bytes reduced to {1} bytes", result.OriginalSize, result.OptimizedSize);
```

## Sample2.cs: Code Sample - Reduce the Size of a PDF File

```csharp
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
```
