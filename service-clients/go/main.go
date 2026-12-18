// Winnovative PDF Next in Go: the main operations, one after another.
//
// Usage: go run . [address of the service]
// The files are written in the output folder.
package main

import (
	"context"
	"errors"
	"fmt"
	"os"
	"time"

	"github.com/winnovative/winnovative-next-client-go/v21/winnovativenext"
)

func main() {
	// the address of your Winnovative PDF Next Self-hosted Service
	address := "http://127.0.0.1:8460"
	if len(os.Args) > 1 {
		address = os.Args[1]
	}
	if err := run(address); err != nil {
		fmt.Fprintln(os.Stderr, err)
		os.Exit(1)
	}
}

func run(address string) error {
	// once, when the application starts; the API key is empty when the service has none
	apiKey := os.Getenv("WINNOVATIVE_API_KEY")
	winnovativenext.SetDefaultConnection(winnovativenext.NewServiceConnection(address, apiKey))

	if err := os.MkdirAll("output", 0o755); err != nil {
		return err
	}

	// HTML to PDF
	converter := winnovativenext.NewHtmlToPdfConverter()
	options := converter.PdfDocumentOptions
	options.PdfPageSize = winnovativenext.PdfPageSizeA4
	options.PdfPageOrientation = winnovativenext.PdfPageOrientationLandscape
	options.PdfHtmlFooter.Html = "Page {page_number} of {total_pages}"

	// a web page, by URL
	if err := converter.ConvertUrlToFile("https://www.winnovative-software.com", "output/page.pdf"); err != nil {
		return err
	}

	// an HTML string, with the base URL of its images and CSS
	pdf, err := converter.ConvertHtml("<h1>Hello World</h1>", "https://www.winnovative-software.com")
	if err != nil {
		return err
	}
	fmt.Println("HTML to PDF: output/page.pdf; size of the PDF of the HTML string:", len(pdf))

	// a PDF protected with a password
	protected := winnovativenext.NewHtmlToPdfConverter()
	protected.PdfDocumentOptions.TopMargin = 20
	protected.PdfSecurityOptions.UserPassword = "user"
	if err := protected.ConvertHtmlToFile("<h1>Confidential</h1>", "", "output/protected.pdf"); err != nil {
		return err
	}
	fmt.Println("Protected PDF: output/protected.pdf")

	// Word and Markdown to PDF
	// a Word document; ExcelToPdfConverter is used the same way
	word := winnovativenext.NewWordToPdfConverter()
	if err := word.ConvertFileToPdfFile("../data/contract.docx", "output/contract.pdf"); err != nil {
		return err
	}

	// a Markdown string; the second argument is the base URL of its images
	notes, err := winnovativenext.NewMarkdownToPdfConverter().ConvertStringToPdf("# Notes\n\nCreated from **Markdown**.", "")
	if err != nil {
		return err
	}
	fmt.Println("Word to PDF: output/contract.pdf; size of the PDF of the Markdown string:", len(notes))

	// HTML to Markdown
	pageMarkdown, err := winnovativenext.NewHtmlToMarkdownConverter().ConvertUrl("https://www.winnovative-software.com")
	if err != nil {
		return err
	}
	fmt.Println("HTML to Markdown, characters:", len(pageMarkdown))

	// HTML to image
	toImage := winnovativenext.NewHtmlToImageConverter()
	if err := toImage.ConvertUrlToFile("https://www.winnovative-software.com", winnovativenext.ImageTypePng, "output/page.png"); err != nil {
		return err
	}
	fmt.Println("HTML to image: output/page.png")

	// create a PDF document
	document := winnovativenext.NewPdfDocument(winnovativenext.NewPdfDocumentCreateSettings())
	font := winnovativenext.PdfFontManager.CreateStandardFont(winnovativenext.PdfStandardFontHelvetica, 14,
		winnovativenext.PdfFontStyleNormal, winnovativenext.PdfColorBlack)
	document.AddText(winnovativenext.NewPdfTextElementWithFont("Created from Go", font))
	if err := document.SaveToFile("output/created.pdf"); err != nil {
		return err
	}
	fmt.Println("Created PDF: output/created.pdf")

	// edit a PDF document
	// the second argument is the password of the document, empty when it has none
	editor, err := winnovativenext.NewPdfEditorFromFile("output/page.pdf", "")
	if err != nil {
		return err
	}
	pages, err := editor.PageCount()
	if err != nil {
		return err
	}
	editor.AddText(1, winnovativenext.NewPdfTextElementWithFont("Reviewed", font))
	if err := editor.SaveToFile("output/page-reviewed.pdf"); err != nil {
		return err
	}
	fmt.Println("Edited PDF: output/page-reviewed.pdf; pages of the document:", pages)

	// merge PDF documents
	merge := winnovativenext.NewPdfMerge()
	if _, err := merge.AddPdfFromFile("output/page.pdf", ""); err != nil {
		return err
	}
	if _, err := merge.AddPdfFromFile("output/contract.pdf", ""); err != nil {
		return err
	}
	if err := merge.SaveToFile("output/merged.pdf"); err != nil {
		return err
	}
	fmt.Println("Merged PDF: output/merged.pdf")

	// split a PDF document
	merged, err := os.ReadFile("output/merged.pdf")
	if err != nil {
		return err
	}
	split, err := winnovativenext.NewPdfSplit(merged, "")
	if err != nil {
		return err
	}
	parts, err := split.SplitByPageCount(2)
	if err != nil {
		return err
	}
	fmt.Println("Split PDF, documents:", len(parts))

	// PDF to text and to Markdown
	text, err := winnovativenext.NewPdfToTextConverter().ConvertToText(merged)
	if err != nil {
		return err
	}
	markdown, err := winnovativenext.NewPdfToMarkdownConverter().ConvertToMarkdown(merged)
	if err != nil {
		return err
	}
	fmt.Println("PDF to text and to Markdown, characters:", len(text), len(markdown))

	// the pages of a PDF to images
	// one image file for each page, named with the prefix and the page number; the folder must exist
	if err := os.MkdirAll("output/images", 0o755); err != nil {
		return err
	}
	if err := winnovativenext.NewPdfToImageConverter().ConvertToImageFiles(pdf, "output/images", "page"); err != nil {
		return err
	}
	fmt.Println("PDF to images: output/images")

	// redact text in a PDF
	redactor, err := winnovativenext.NewPdfRedactor(pdf, "")
	if err != nil {
		return err
	}
	defer redactor.Dispose()
	// the second and the third argument: match the case, match whole words
	found, err := redactor.RedactText("Hello World", false, false)
	if err != nil {
		return err
	}
	if err := redactor.SaveToFile("output/redacted.pdf"); err != nil {
		return err
	}
	fmt.Println("Redacted PDF: output/redacted.pdf; occurrences found:", found)

	// tag a PDF for accessibility
	tagger, err := winnovativenext.NewPdfTaggerFromFile("output/created.pdf", "")
	if err != nil {
		return err
	}
	defer tagger.Dispose()
	tagger.Language = "en-US"
	if err := tagger.AutoTag(); err != nil {
		return err
	}
	if err := tagger.SaveToFile("output/created-tagged.pdf"); err != nil {
		return err
	}
	fmt.Println("Tagged PDF: output/created-tagged.pdf")

	// reduce the size of a PDF
	optimizer := winnovativenext.NewPdfOptimizer()
	if err := optimizer.OptimizeFileToFile("output/merged.pdf", "output/merged-small.pdf", ""); err != nil {
		return err
	}
	saved := optimizer.Result().OriginalSize - optimizer.Result().OptimizedSize
	fmt.Println("Smaller PDF: output/merged-small.pdf; bytes saved:", saved)

	// convert a PDF to PDF/A
	archiver := winnovativenext.NewPdfStandardConverter()
	archiver.PdfStandard = winnovativenext.PdfStandardPdfA2b
	if err := archiver.ConvertFileToFile("output/created.pdf", "output/created-archive.pdf", ""); err != nil {
		return err
	}
	issues := archiver.Result().RemainingIssues
	fmt.Println("PDF/A: output/created-archive.pdf; issues left:", len(issues))

	// cancellation and deadlines
	// the conversion ends when the context is cancelled or its deadline is reached
	ctx, cancel := context.WithTimeout(context.Background(), 30*time.Second)
	defer cancel()
	report, err := winnovativenext.NewHtmlToPdfConverter().ConvertHtmlContext(ctx, "<h1>Hello World</h1>", "")
	if err != nil {
		return err
	}
	fmt.Println("Conversion with a deadline, size:", len(report))

	// errors
	// a file that is not a PDF
	uploaded := []byte("this is not a PDF")
	_, err = winnovativenext.NewPdfToTextConverter().ConvertToText(uploaded)
	var serviceError *winnovativenext.ServiceError
	switch {
	case errors.Is(err, winnovativenext.ErrSourcePdf):
		fmt.Println("The document is not a PDF or it cannot be opened")
	case errors.As(err, &serviceError):
		fmt.Println(serviceError.Code, serviceError.HTTPStatus, serviceError.Detail, serviceError.RequestID)
	case err != nil:
		return err
	}
	return nil
}
