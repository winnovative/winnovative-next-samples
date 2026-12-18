PdfPrinter pdfPrinter = new PdfPrinter
{
    PrinterName = "Microsoft Print to PDF",
    OutputFileName = @"C:\Output\Printed_Report.pdf"
};

pdfPrinter.Print(File.ReadAllBytes("Report.pdf"));
