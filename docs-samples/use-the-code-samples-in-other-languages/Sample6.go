converter := winnovativenext.NewHtmlToPdfConverter()
converter.PdfDocumentOptions.PdfPageSize = winnovativenext.PdfPageSizeA4
converter.PdfDocumentOptions.PdfPageOrientation = winnovativenext.PdfPageOrientationLandscape
converter.PdfDocumentOptions.TopMargin = 20
converter.PdfSecurityOptions.UserPassword = "user"
pdf, err := converter.ConvertUrl("https://www.winnovative-software.com")
