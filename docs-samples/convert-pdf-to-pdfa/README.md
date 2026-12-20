# Convert Existing PDF to PDF/A

The `PdfStandardConverter` class converts an existing PDF document to a PDF/A document for long term archiving. The converted document declares the standard, has all its fonts embedded and an output color profile, and no longer contains what the standard does not allow, such as scripts, password protection or hidden annotations. The document can be loaded from memory or from a file, with its password when it is protected.

Source topic: https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/convert-pdf-to-pdfa.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Convert the Document | 6 |
| `Sample2.cs` | Read the Result of the Conversion | 11 |
| `Sample3.cs` | Code Sample - Convert an Existing PDF to PDF/A | 41 |

## Sample1.cs: Convert the Document

```csharp
PdfStandardConverter standardConverter = new PdfStandardConverter();

// PDF/A-3b keeps the files attached to the document
standardConverter.PdfStandard = PdfStandard.PdfA3b;

byte[] pdfaBytes = standardConverter.Convert(inputPdfBytes, null);
```

## Sample2.cs: Read the Result of the Conversion

```csharp
PdfStandardConversionResult result = standardConverter.Result;

if (result.HasRemainingIssues)
{
    // The document was converted, but it does not fully conform to the standard
    foreach (string issue in result.RemainingIssues)
        Console.WriteLine("Remaining issue: " + issue);
}

Console.WriteLine("Fonts embedded: " + string.Join(", ", result.FontsEmbedded));
Console.WriteLine("Signatures removed: " + result.SignaturesRemoved);
```

## Sample3.cs: Code Sample - Convert an Existing PDF to PDF/A

```csharp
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
```
