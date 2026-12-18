PdfHtmlElement sideNote = new PdfHtmlElement("<p style=\"font-size: 12px\">A note in a narrow column</p>", null)
{
    X = 0,
    Y = crtYPos,
    Width = 200,
    // A browser window as wide as the element, with the 12px text drawn at 9 points
    LayoutAtElementWidth = true
};
pdfDocument.AddHtml(sideNote);
