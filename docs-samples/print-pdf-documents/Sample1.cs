foreach (PdfPrinterInfo printerInfo in PdfPrinter.GetPrinters())
    Console.WriteLine("{0}{1} - {2}", printerInfo.Name, printerInfo.IsDefault ? " (default)" : "", printerInfo.Status);

PdfPrinter pdfPrinter = new PdfPrinter();
pdfPrinter.PrinterName = "Office Printer";
