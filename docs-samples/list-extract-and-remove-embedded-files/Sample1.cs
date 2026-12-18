using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, null);

foreach (PdfEmbeddedFile embeddedFile in pdfEditor.GetEmbeddedFiles())
{
    // Keep only the name part of the file name written in the document
    string safeName = Path.GetFileName(embeddedFile.FileName);
    embeddedFile.SaveToFile(Path.Combine(outputFolder, safeName));
}
