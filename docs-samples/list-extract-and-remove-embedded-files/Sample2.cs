foreach (PdfEmbeddedFile embeddedFile in pdfEditor.GetEmbeddedFiles())
{
    if (embeddedFile.Relationship != PdfAttachmentRelationship.Source)
        pdfEditor.RemoveEmbeddedFile(embeddedFile);
}

byte[] outPdfBytes = pdfEditor.Save();
