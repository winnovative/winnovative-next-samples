foreach (PdfAnnotationInfo annotation in pdfEditor.GetAnnotations(1))
{
    if (annotation.Type == "Text" && annotation.Author == "Draft Reviewer")
        pdfEditor.RemoveAnnotation(annotation);
}

byte[] outPdfBytes = pdfEditor.Save();
