foreach (PdfAnnotationInfo annotation in pdfEditor.GetAnnotations(1))
{
    if (annotation.Type == "Highlight")
    {
        annotation.Author = "Reviewer";
        annotation.Color = PdfColor.Yellow;
        pdfEditor.UpdateAnnotation(annotation);
    }
}
