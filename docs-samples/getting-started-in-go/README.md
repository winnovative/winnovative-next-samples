# Getting Started with Winnovative PDF Next in Go

This topic shows how to use Winnovative PDF Next in a Go application: how to add the library, how to connect it to your Winnovative PDF Next Self-hosted Service and how to convert and process documents.

Source topic: https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/getting-started-in-go.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.sh` | Add the Module | 1 |
| `Sample2.go` | Add the Module | 1 |
| `Sample3.go` | Set the Address of the Service | 2 |
| `Sample4.go` | Convert HTML to PDF | 11 |
| `Sample5.go` | Convert a Page That Lives on Your Computer | 3 |
| `Sample6.go` | Convert Word, Excel, RTF and Markdown to PDF | 2 |
| `Sample7.go` | Convert HTML to Markdown | 2 |
| `Sample8.go` | Create a PDF Document | 8 |
| `Sample9.go` | Merge PDF Documents | 4 |
| `Sample10.go` | Extract Text and Markdown from a PDF | 3 |
| `Sample11.go` | Tag a PDF for Accessibility | 5 |
| `Sample12.go` | Optimize, Archive and Inspect PDF Documents | 3 |
| `Sample13.go` | Cancellation and Deadlines | 5 |
| `Sample14.go` | Handle the Errors | 9 |

## Sample1.sh: Add the Module

```bash
go get github.com/winnovative/winnovative-next-client-go/v21
```

## Sample2.go: Add the Module

```go
import "github.com/winnovative/winnovative-next-client-go/v21/winnovativenext"
```

## Sample3.go: Set the Address of the Service

```go
winnovativenext.SetDefaultConnection(
    winnovativenext.NewServiceConnection("http://127.0.0.1:8460", ""))
```

## Sample4.go: Convert HTML to PDF

```go
converter := winnovativenext.NewHtmlToPdfConverter()
options := converter.PdfDocumentOptions
options.PdfPageSize = winnovativenext.PdfPageSizeA4
options.PdfHtmlFooter.Html = "Page {page_number} of {total_pages}"

// a web page, by URL
err := converter.ConvertUrlToFile("https://www.winnovative-software.com", "page.pdf")

// an HTML string, with the base URL of its images and CSS
pdf, err := converter.ConvertHtml(
    "<h1>Hello World</h1>", "https://www.winnovative-software.com")
```

## Sample5.go: Convert a Page That Lives on Your Computer

```go
converter := winnovativenext.NewHtmlToPdfConverter()
converter.SendLocalResources = true
err := converter.ConvertUrlToFile("/home/user/site/index.html", "site.pdf")
```

## Sample6.go: Convert Word, Excel, RTF and Markdown to PDF

```go
converter := winnovativenext.NewWordToPdfConverter()
err := converter.ConvertFileToPdfFile("contract.docx", "contract.pdf")
```

## Sample7.go: Convert HTML to Markdown

```go
converter := winnovativenext.NewHtmlToMarkdownConverter()
markdown, err := converter.ConvertUrl("https://www.winnovative-software.com")
```

## Sample8.go: Create a PDF Document

```go
document := winnovativenext.NewPdfDocument(
    winnovativenext.NewPdfDocumentCreateSettings())
font := winnovativenext.PdfFontManager.CreateStandardFont(
    winnovativenext.PdfStandardFontHelvetica, 14,
    winnovativenext.PdfFontStyleNormal, winnovativenext.PdfColorBlack)
document.AddText(
    winnovativenext.NewPdfTextElementWithFont("Created from Go", font))
err := document.SaveToFile("created.pdf")
```

## Sample9.go: Merge PDF Documents

```go
merge := winnovativenext.NewPdfMerge()
merge.AddPdfFromFile("page.pdf", "")
merge.AddPdfFromFile("contract.pdf", "")
err := merge.SaveToFile("merged.pdf")
```

## Sample10.go: Extract Text and Markdown from a PDF

```go
pdf, err := os.ReadFile("merged.pdf")
text, err := winnovativenext.NewPdfToTextConverter().ConvertToText(pdf)
markdown, err := winnovativenext.NewPdfToMarkdownConverter().ConvertToMarkdown(pdf)
```

## Sample11.go: Tag a PDF for Accessibility

```go
tagger, err := winnovativenext.NewPdfTaggerFromFile("report.pdf", "")
defer tagger.Dispose()
tagger.Language = "en-US"
err = tagger.AutoTag()
err = tagger.SaveToFile("report-tagged.pdf")
```

## Sample12.go: Optimize, Archive and Inspect PDF Documents

```go
optimizer := winnovativenext.NewPdfOptimizer()
err := optimizer.OptimizeFileToFile("merged.pdf", "merged-small.pdf", "")
fmt.Println(optimizer.Result().OriginalSize, optimizer.Result().OptimizedSize)
```

## Sample13.go: Cancellation and Deadlines

```go
ctx, cancel := context.WithTimeout(context.Background(), 30*time.Second)
defer cancel()

converter := winnovativenext.NewHtmlToPdfConverter()
pdf, err := converter.ConvertHtmlContext(ctx, "<h1>Hello World</h1>", "")
```

## Sample14.go: Handle the Errors

```go
text, err := winnovativenext.NewPdfToTextConverter().ConvertToText(pdf)
var serviceError *winnovativenext.ServiceError
switch {
case errors.Is(err, winnovativenext.ErrSourcePdf):
    // the document is not a PDF or it cannot be opened
case errors.As(err, &serviceError):
    fmt.Println(serviceError.Code, serviceError.HTTPStatus,
        serviceError.Detail, serviceError.RequestID)
}
```
