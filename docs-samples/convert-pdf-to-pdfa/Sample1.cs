PdfStandardConverter standardConverter = new PdfStandardConverter();

// PDF/A-3b keeps the files attached to the document
standardConverter.PdfStandard = PdfStandard.PdfA3b;

byte[] pdfaBytes = standardConverter.Convert(inputPdfBytes, null);
