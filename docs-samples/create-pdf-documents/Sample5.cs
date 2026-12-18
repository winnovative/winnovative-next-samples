// A page of 210 x 297 mm given in points with decimals
PdfPageSize exactA4 = new PdfPageSize(595.28f, 841.89f);
pdfDocument.AddPage(exactA4, PdfPageOrientation.Portrait);

float pageWidth = exactA4.WidthF;
