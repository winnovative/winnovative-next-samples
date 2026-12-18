PdfPrinterCapabilities capabilities = PdfPrinter.GetPrinterCapabilities("Office Printer");

foreach (PdfPrinterPaperSize paperSize in capabilities.PaperSizes)
    Console.WriteLine("{0}: {1} x {2} points", paperSize.Name, paperSize.Width, paperSize.Height);

foreach (PdfPrinterPaperSource paperSource in capabilities.PaperSources)
    Console.WriteLine("Paper source: " + paperSource.Name);

Console.WriteLine("Both sides: {0}, color: {1}", capabilities.DuplexSupported, capabilities.ColorSupported);
