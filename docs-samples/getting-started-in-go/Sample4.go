converter := winnovativenext.NewHtmlToPdfConverter()
options := converter.PdfDocumentOptions
options.PdfPageSize = winnovativenext.PdfPageSizeA4
options.PdfHtmlFooter.Html = "Page {page_number} of {total_pages}"

// a web page, by URL
err := converter.ConvertUrlToFile("https://www.winnovative-software.com", "page.pdf")

// an HTML string, with the base URL of its images and CSS
pdf, err := converter.ConvertHtml(
    "<h1>Hello World</h1>", "https://www.winnovative-software.com")
