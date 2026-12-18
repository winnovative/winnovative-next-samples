using PdfMerge pdfMerge = new PdfMerge();

// The title, the author, the viewer preferences and the open action of the first document
pdfMerge.KeepFirstDocumentProperties = true;

// The files attached to the merged documents
pdfMerge.KeepSourceAttachments = true;

pdfMerge.AddPdf(firstPdfBytes);
pdfMerge.AddPdf(secondPdfBytes);

byte[] mergedPdf = pdfMerge.Save();
