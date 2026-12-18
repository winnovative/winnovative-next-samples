PdfPrinter pdfPrinter = new PdfPrinter
{
    PrinterName = "Office Printer",
    PaperSize = new PdfPrinterPaperSize("A4"),
    PageRanges = "1-4,9",
    Copies = 2,
    Duplex = PdfPrinterDuplex.LongEdge,
    ColorMode = PdfPrinterColorMode.Grayscale,
    Scaling = PdfPrinterScaling.FitToPaper,
    Margins = new PdfPrinterMargins(18)
};

PdfPrinterResult result = pdfPrinter.Print("Report.pdf");
Console.WriteLine("{0} pages printed on {1} sheet sides", result.PageCount, result.SheetCount);
