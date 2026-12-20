# List, Extract and Remove Attached Files of Existing PDF

The `PdfEditor` class lists the files attached to an existing PDF document, reads their content and removes them one by one. The files listed in the Attachments panel of the PDF viewers and the files attached to pages as icons are both returned. Each file is described by a `PdfEmbeddedFile` object.

Source topic: https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/list-extract-and-remove-embedded-files.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Extract the Content of a File | 8 |
| `Sample2.cs` | Remove an Attached File | 7 |
| `Sample3.cs` | Code Sample - List, Extract and Remove Attached Files | 38 |

## Sample1.cs: Extract the Content of a File

```csharp
using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, null);

foreach (PdfEmbeddedFile embeddedFile in pdfEditor.GetEmbeddedFiles())
{
    // Keep only the name part of the file name written in the document
    string safeName = Path.GetFileName(embeddedFile.FileName);
    embeddedFile.SaveToFile(Path.Combine(outputFolder, safeName));
}
```

## Sample2.cs: Remove an Attached File

```csharp
foreach (PdfEmbeddedFile embeddedFile in pdfEditor.GetEmbeddedFiles())
{
    if (embeddedFile.Relationship != PdfAttachmentRelationship.Source)
        pdfEditor.RemoveEmbeddedFile(embeddedFile);
}

byte[] outPdfBytes = pdfEditor.Save();
```

## Sample3.cs: Code Sample - List, Extract and Remove Attached Files

```csharp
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
```
