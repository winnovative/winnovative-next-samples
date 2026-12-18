using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, null);

PdfRectangleF mediaBox = pdfEditor.GetPdfPageInfo(1).MediaBox;

// The rectangle is measured from the top left corner of the media box
pdfEditor.SetPageBox(1, PdfPageBox.CropBox, new PdfRectangleF(0, 0, mediaBox.Width, mediaBox.Height / 2));

byte[] outPdfBytes = pdfEditor.Save();
