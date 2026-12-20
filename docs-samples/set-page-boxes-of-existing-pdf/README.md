# Set the Page Boxes of Existing PDF

A PDF page has up to five boxes that describe its areas: the whole page, the part that is displayed and printed, the part kept in a print production workflow, the size of the finished page after trimming and the area of its meaningful content. The `PdfEditor` class reads these boxes and sets or removes them, for example to show only a part of a page or to prepare a document for a print shop. The content of the page is not changed.

Source topic: https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/set-page-boxes-of-existing-pdf.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Set or Remove a Box | 8 |
| `Sample2.cs` | Set or Remove a Box | 2 |
| `Sample3.cs` | Code Sample - Prepare the Pages of a Document for Printing | 38 |

## Sample1.cs: Set or Remove a Box

```csharp
using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, null);

PdfRectangleF mediaBox = pdfEditor.GetPdfPageInfo(1).MediaBox;

// The rectangle is measured from the top left corner of the media box
pdfEditor.SetPageBox(1, PdfPageBox.CropBox, new PdfRectangleF(0, 0, mediaBox.Width, mediaBox.Height / 2));

byte[] outPdfBytes = pdfEditor.Save();
```

## Sample2.cs: Set or Remove a Box

```csharp
// The page is displayed again with its whole media box
pdfEditor.SetPageBox(1, PdfPageBox.CropBox, null);
```

## Sample3.cs: Code Sample - Prepare the Pages of a Document for Printing

```csharp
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
```
