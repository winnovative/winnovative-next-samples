PdfHtmlElement boxContent = new PdfHtmlElement("<p style=\"font-size: 12px\">Approved by the reviewer</p>", null)
{
    X = 380,
    Y = 700,
    Width = 180,
    LayoutAtElementWidth = true
};
pdfEditor.AddHtml(1, boxContent);
