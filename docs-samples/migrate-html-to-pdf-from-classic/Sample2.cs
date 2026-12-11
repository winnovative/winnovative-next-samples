using Winnovative;

HtmlToPdfConverter converter = new HtmlToPdfConverter();
converter.LicenseKey = "...";
converter.NextConverterCreated += next =>
    next.PdfDocumentOptions.PdfStandard = Winnovative.Pdf.Next.PdfStandard.PdfUa1;

byte[] pdf = converter.ConvertUrl(url);
