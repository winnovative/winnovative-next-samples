# Getting Started with Winnovative PDF Next in Java

This topic shows how to use Winnovative PDF Next in a Java application: how to add the library, how to connect it to your Winnovative PDF Next Self-hosted Service and how to convert and process documents.

Source topic: https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/getting-started-in-java.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.xml` | Add the Library | 5 |
| `Sample2.gradle` | Add the Library | 1 |
| `Sample3.java` | Set the Address of the Service | 4 |
| `Sample4.java` | Convert HTML to PDF | 11 |
| `Sample5.java` | Convert a Page That Lives on Your Computer | 3 |
| `Sample6.java` | Convert Word, Excel, RTF and Markdown to PDF | 2 |
| `Sample7.java` | Convert HTML to Markdown | 2 |
| `Sample8.java` | Create a PDF Document | 6 |
| `Sample9.java` | Merge PDF Documents | 4 |
| `Sample10.java` | Extract Text and Markdown from a PDF | 3 |
| `Sample11.java` | Tag a PDF for Accessibility | 6 |
| `Sample12.java` | Optimize, Archive and Inspect PDF Documents | 3 |
| `Sample13.java` | Asynchronous Methods | 4 |
| `Sample14.java` | Handle the Errors | 8 |

## Sample1.xml: Add the Library

```xml
<dependency>
    <groupId>com.winnovative-software</groupId>
    <artifactId>winnovative-next-client</artifactId>
    <version>21.4.1</version>
</dependency>
```

## Sample2.gradle: Add the Library

```groovy
implementation 'com.winnovative-software:winnovative-next-client:21.4.1'
```

## Sample3.java: Set the Address of the Service

```java
import com.winnovative.next.client.*;

ServiceConnection.setDefault(
    new ServiceConnection("http://127.0.0.1:8460"));
```

## Sample4.java: Convert HTML to PDF

```java
HtmlToPdfConverter converter = new HtmlToPdfConverter();
PdfDocumentOptions options = converter.getPdfDocumentOptions();
options.setPdfPageSize(PdfPageSize.A4);
options.getPdfHtmlFooter().setHtml("Page {page_number} of {total_pages}");

// a web page, by URL
converter.convertUrlToFile("https://www.winnovative-software.com", "page.pdf");

// an HTML string, with the base URL of its images and CSS
byte[] pdf = converter.convertHtml(
    "<h1>Hello World</h1>", "https://www.winnovative-software.com");
```

## Sample5.java: Convert a Page That Lives on Your Computer

```java
HtmlToPdfConverter converter = new HtmlToPdfConverter();
converter.setSendLocalResources(true);
converter.convertUrlToFile("/home/user/site/index.html", "site.pdf");
```

## Sample6.java: Convert Word, Excel, RTF and Markdown to PDF

```java
WordToPdfConverter converter = new WordToPdfConverter();
converter.convertToPdfFile("contract.docx", "contract.pdf");
```

## Sample7.java: Convert HTML to Markdown

```java
HtmlToMarkdownConverter converter = new HtmlToMarkdownConverter();
String markdown = converter.convertUrl("https://www.winnovative-software.com");
```

## Sample8.java: Create a PDF Document

```java
try (PdfDocument document = new PdfDocument()) {
    PdfFont font = PdfFontManager.createStandardFont(
        PdfStandardFont.Helvetica, 14);
    document.addText(new PdfTextElement("Created from Java", font));
    document.saveToFile("created.pdf");
}
```

## Sample9.java: Merge PDF Documents

```java
PdfMerge merge = new PdfMerge();
merge.addPdf("page.pdf");
merge.addPdf("contract.pdf");
merge.saveToFile("merged.pdf");
```

## Sample10.java: Extract Text and Markdown from a PDF

```java
byte[] pdf = Files.readAllBytes(Paths.get("merged.pdf"));
String text = new PdfToTextConverter().convertToText(pdf);
String markdown = new PdfToMarkdownConverter().convertToMarkdown(pdf);
```

## Sample11.java: Tag a PDF for Accessibility

```java
byte[] pdf = Files.readAllBytes(Paths.get("report.pdf"));
try (PdfTagger tagger = new PdfTagger(pdf)) {
    tagger.setLanguage("en-US");
    tagger.autoTag();
    tagger.saveToFile("report-tagged.pdf");
}
```

## Sample12.java: Optimize, Archive and Inspect PDF Documents

```java
PdfOptimizer optimizer = new PdfOptimizer();
optimizer.optimizeToFile("merged.pdf", "merged-small.pdf");
System.out.println(optimizer.getResult().getOptimizedSize());
```

## Sample13.java: Asynchronous Methods

```java
HtmlToPdfConverter converter = new HtmlToPdfConverter();
CompletableFuture<byte[]> future =
    converter.convertHtmlAsync("<h1>Hello World</h1>", null);
byte[] pdf = future.get();
```

## Sample14.java: Handle the Errors

```java
try {
    String text = new PdfToTextConverter().convertToText(pdf);
} catch (WinnovativeNextSourcePdfException e) {
    // the document is not a PDF or it cannot be opened
} catch (WinnovativeNextClientException e) {
    System.err.println(e.getCode() + " " + e.getHttpStatus()
        + " " + e.getDetail() + " " + e.getRequestId());
}
```
