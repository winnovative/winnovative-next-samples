pdfPrinter.PrintPage += (sender, e) =>
{
    Console.WriteLine("Printing page {0} on sheet side {1} of {2}", e.PageNumber, e.SheetNumber, e.SheetCount);

    // Print the first page on the paper of the second tray (Windows only)
    if (e.PageNumber == 1)
        e.PaperSource = "Tray 2";

    // Stop a job that became too long
    if (e.SheetNumber > 200)
        e.Cancel = true;
};

try
{
    PdfPrinterResult result = await pdfPrinter.PrintAsync("Report.pdf", cancellationToken);
}
catch (OperationCanceledException)
{
    Console.WriteLine("The print job was cancelled");
}
