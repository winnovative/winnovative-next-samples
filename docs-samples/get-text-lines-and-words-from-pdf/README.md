# Get the Text Lines and Words of PDF Pages with Their Positions

The `PdfRedactor` class of the main library returns the text of a page as lines in reading order, each line with its words and the places they have on the page. This is useful to extract the values written at known places of a form or of an invoice, to find the words near a label or to highlight the words of a page in a viewer of your own. Nothing is removed from the document when only the text is read.

Source topic: https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/get-text-lines-and-words-from-pdf.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Get the Lines of a Page | 9 |
| `Sample2.cs` | Read the Value Next to a Label | 17 |
| `Sample3.cs` | Code Sample - Extract the Text Lines and Words of a PDF | 42 |

## Sample1.cs: Get the Lines of a Page

```csharp
using PdfRedactor pdfRedactor = new PdfRedactor(inputPdfBytes, null);

foreach (PdfTextLine line in pdfRedactor.GetTextLines(1))
{
    Console.WriteLine("{0} at ({1}, {2})", line.Text, line.Bounds.X, line.Bounds.Y);

    foreach (PdfTextWord word in line.Words)
        Console.WriteLine("    {0}: {1} x {2} points", word.Text, word.Bounds.Width, word.Bounds.Height);
}
```

## Sample2.cs: Read the Value Next to a Label

```csharp
string invoiceNumber = null;

foreach (PdfTextLine line in pdfRedactor.GetTextLines(1))
{
    for (int i = 0; i < line.Words.Count - 1; i++)
    {
        if (line.Words[i].Text == "Invoice:")
        {
            // The word that follows the label in reading order
            invoiceNumber = line.Words[i + 1].Text;
            break;
        }
    }

    if (invoiceNumber != null)
        break;
}
```

## Sample3.cs: Code Sample - Extract the Text Lines and Words of a PDF

```csharp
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
```
