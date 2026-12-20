# Getting Started with Winnovative PDF Next in Node.js

This topic shows how to use Winnovative PDF Next in a Node.js application: how to add the library, how to connect it to your Winnovative PDF Next Self-hosted Service and how to convert and process documents.

Source topic: https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/getting-started-in-nodejs.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.sh` | Install the Package | 1 |
| `Sample2.js` | Set the Address of the Service | 4 |
| `Sample3.js` | Convert HTML to PDF | 13 |
| `Sample4.js` | Convert a Page That Lives on Your Computer | 2 |
| `Sample5.js` | Convert Word, Excel, RTF and Markdown to PDF | 2 |
| `Sample6.js` | Convert HTML to Markdown | 2 |
| `Sample7.js` | Create a PDF Document | 4 |
| `Sample8.js` | Merge PDF Documents | 4 |
| `Sample9.js` | Extract Text and Markdown from a PDF | 3 |
| `Sample10.js` | Tag a PDF for Accessibility | 4 |
| `Sample11.js` | Optimize, Archive and Inspect PDF Documents | 3 |
| `Sample12.js` | Asynchronous Methods | 2 |
| `Sample13.js` | Handle the Errors | 11 |

## Sample1.sh: Install the Package

```bash
npm install @winnovative/next-client
```

## Sample2.js: Set the Address of the Service

```javascript
import { ServiceConnection } from "@winnovative/next-client";

ServiceConnection.setDefault(
    new ServiceConnection("http://127.0.0.1:8460"));
```

## Sample3.js: Convert HTML to PDF

```javascript
import { HtmlToPdfConverter, PdfPageSize } from "@winnovative/next-client";

const converter = new HtmlToPdfConverter();
converter.pdfDocumentOptions.pdfPageSize = PdfPageSize.A4;
converter.pdfDocumentOptions.pdfHtmlFooter.html =
    "Page {page_number} of {total_pages}";

// a web page, by URL
await converter.convertUrlToFile("https://www.winnovative-software.com", "page.pdf");

// an HTML string, with the base URL of its images and CSS
const pdf = await converter.convertHtml(
    "<h1>Hello World</h1>", "https://www.winnovative-software.com");
```

## Sample4.js: Convert a Page That Lives on Your Computer

```javascript
const converter = new HtmlToPdfConverter({ sendLocalResources: true });
await converter.convertUrlToFile("/home/user/site/index.html", "site.pdf");
```

## Sample5.js: Convert Word, Excel, RTF and Markdown to PDF

```javascript
const converter = new WordToPdfConverter();
await converter.convertToPdfFile("contract.docx", "contract.pdf");
```

## Sample6.js: Convert HTML to Markdown

```javascript
const converter = new HtmlToMarkdownConverter();
const markdown = await converter.convertUrl("https://www.winnovative-software.com");
```

## Sample7.js: Create a PDF Document

```javascript
const document = new PdfDocument();
const font = PdfFontManager.createStandardFont("Helvetica", 14);
document.addText({ text: "Created from Node.js", font });
await document.saveToFile("created.pdf");
```

## Sample8.js: Merge PDF Documents

```javascript
const merge = new PdfMerge();
await merge.addPdf("page.pdf");
await merge.addPdf("contract.pdf");
await merge.saveToFile("merged.pdf");
```

## Sample9.js: Extract Text and Markdown from a PDF

```javascript
const pdf = await readFile("merged.pdf");
const text = await new PdfToTextConverter().convertToText(pdf);
const markdown = await new PdfToMarkdownConverter().convertToMarkdown(pdf);
```

## Sample10.js: Tag a PDF for Accessibility

```javascript
const tagger = new PdfTagger("report.pdf");
tagger.language = "en-US";
await tagger.autoTag();
await tagger.saveToFile("report-tagged.pdf");
```

## Sample11.js: Optimize, Archive and Inspect PDF Documents

```javascript
const optimizer = new PdfOptimizer();
await optimizer.optimizeToFile("merged.pdf", "merged-small.pdf");
console.log(optimizer.result.originalSize, optimizer.result.optimizedSize);
```

## Sample12.js: Asynchronous Methods

```javascript
const converter = new HtmlToPdfConverter();
const pdf = await converter.convertHtml("<h1>Hello World</h1>");
```

## Sample13.js: Handle the Errors

```javascript
try {
    const text = await new PdfToTextConverter().convertToText(pdf);
} catch (error) {
    if (error instanceof WinnovativeNextSourcePdfError) {
        // the document is not a PDF or it cannot be opened
    } else if (error instanceof WinnovativeNextClientError) {
        console.error(error.code, error.httpStatus, error.detail, error.requestId);
    } else {
        throw error;
    }
}
```
