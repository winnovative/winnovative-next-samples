using PdfRedactor pdfRedactor = new PdfRedactor(inputPdfBytes, password);

List<PdfTextMatch> names = await pdfRedactor.FindTextAsync("Jane Smith", false, true, cancellationToken);
List<PdfTextMatch> cards = await pdfRedactor.FindPersonalDataAsync(PdfPersonalDataTypes.PaymentCardNumber, cancellationToken);

foreach (PdfTextMatch match in names)
    pdfRedactor.AddRedaction(match);
