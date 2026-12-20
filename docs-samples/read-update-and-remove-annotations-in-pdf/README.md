# Read, Update and Remove Annotations in Existing PDF

The `PdfEditor` class reads the annotations of the pages of an existing PDF document, such as notes, links, text marks, shapes and drawings, changes their text, author, subject, color and visibility and removes them. An annotation is described by a `PdfAnnotationInfo` object.

Source topic: https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/read-update-and-remove-annotations-in-pdf.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Read the Annotations of a Page | 7 |
| `Sample2.cs` | Change an Annotation | 9 |
| `Sample3.cs` | Remove an Annotation | 7 |
| `Sample4.cs` | Code Sample - Read, Update and Remove Annotations | 44 |

## Sample1.cs: Read the Annotations of a Page

```csharp
using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, null);

for (int pageNumber = 1; pageNumber <= pdfEditor.PageCount; pageNumber++)
{
    foreach (PdfAnnotationInfo annotation in pdfEditor.GetAnnotations(pageNumber))
        Console.WriteLine("Page {0}: {1} by {2}: {3}", pageNumber, annotation.Type, annotation.Author, annotation.Contents);
}
```

## Sample2.cs: Change an Annotation

```csharp
foreach (PdfAnnotationInfo annotation in pdfEditor.GetAnnotations(1))
{
    if (annotation.Type == "Highlight")
    {
        annotation.Author = "Reviewer";
        annotation.Color = PdfColor.Yellow;
        pdfEditor.UpdateAnnotation(annotation);
    }
}
```

## Sample3.cs: Remove an Annotation

```csharp
foreach (PdfAnnotationInfo annotation in pdfEditor.GetAnnotations(1))
{
    if (annotation.Type == "Text" && annotation.Author == "Draft Reviewer")
        pdfEditor.RemoveAnnotation(annotation);
}

byte[] outPdfBytes = pdfEditor.Save();
```

## Sample4.cs: Code Sample - Read, Update and Remove Annotations

```csharp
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
```
