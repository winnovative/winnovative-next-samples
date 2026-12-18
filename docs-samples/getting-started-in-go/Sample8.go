document := winnovativenext.NewPdfDocument(
    winnovativenext.NewPdfDocumentCreateSettings())
font := winnovativenext.PdfFontManager.CreateStandardFont(
    winnovativenext.PdfStandardFontHelvetica, 14,
    winnovativenext.PdfFontStyleNormal, winnovativenext.PdfColorBlack)
document.AddText(
    winnovativenext.NewPdfTextElementWithFont("Created from Go", font))
err := document.SaveToFile("created.pdf")
