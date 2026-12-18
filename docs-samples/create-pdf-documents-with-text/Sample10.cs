PdfFont font = PdfFontManager.CreateStandardFont(PdfStandardFont.Helvetica, 12f);

string missing = font.GetMissingCharacters(customerName);
if (missing.Length > 0)
{
    // The standard font does not have some characters, for example Greek or Cyrillic letters
    font = PdfFontManager.CreateFont(baseFont, 12f, PdfFontStyle.Normal, PdfColor.Black);
}

pdfDocument.AddText(new PdfTextElement(customerName, font) { X = 0, Y = crtYPos });
