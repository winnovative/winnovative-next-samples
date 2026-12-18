using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, null);

for (int pageNumber = 1; pageNumber <= pdfEditor.PageCount; pageNumber++)
{
    foreach (PdfAnnotationInfo annotation in pdfEditor.GetAnnotations(pageNumber))
        Console.WriteLine("Page {0}: {1} by {2}: {3}", pageNumber, annotation.Type, annotation.Author, annotation.Contents);
}
