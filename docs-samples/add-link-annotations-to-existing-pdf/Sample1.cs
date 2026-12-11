PdfTextElement t = new PdfTextElement("Visit winnovative-software.com", linkFont) { X = 0, Y = crtYPos };
var info = pdfEditor.AddText(currentPage, t);
var b = info.LastPageRectangle.Bounds;

PdfLinkAnnotation link = PdfLinkAnnotation.FromUrl(
    url: "https://www.winnovative-software.com",
    pageNumber: currentPage,
    x: b.X, y: b.Y, width: b.Width, height: b.Height);
link.Description = "Winnovative homepage";
link.BorderStyle = PdfLinkBorderStyle.None;
pdfEditor.AddLinkAnnotation(link);
