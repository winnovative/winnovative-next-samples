string invoiceNumber = null;

foreach (PdfTextLine line in pdfRedactor.GetTextLines(1))
{
    for (int i = 0; i < line.Words.Count - 1; i++)
    {
        if (line.Words[i].Text == "Invoice:")
        {
            // The word that follows the label in reading order
            invoiceNumber = line.Words[i + 1].Text;
            break;
        }
    }

    if (invoiceNumber != null)
        break;
}
