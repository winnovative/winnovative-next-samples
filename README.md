<h1 align="center">Winnovative PDF Next: code samples and demo applications</h1>

<p align="center">Working code for <b>Winnovative PDF Next</b>, the PDF library for .NET on Windows, Linux and macOS: C# quickstarts that run from the command line, the samples of the documentation as files, the demo applications, and one program for each of <b>Java, Python, Node.js, PHP and Go</b>.</p>

<p align="center">
  <a href="https://www.nuget.org/packages/Winnovative.Pdf.Next"><img src="https://img.shields.io/nuget/v/Winnovative.Pdf.Next?label=Winnovative.Pdf.Next&logo=nuget" alt="NuGet"></a>
  <a href="https://github.com/winnovative/winnovative-next-samples/actions/workflows/build.yml"><img src="https://github.com/winnovative/winnovative-next-samples/actions/workflows/build.yml/badge.svg" alt="build"></a>
  <a href="https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/"><img src="https://img.shields.io/badge/docs-winnovative--software.com-1E6FB8" alt="Documentation"></a>
  <img src="https://img.shields.io/badge/Windows%20%7C%20Linux%20%7C%20macOS-x64%20%7C%20ARM64-555" alt="Platforms">
</p>

---

## What you find here

| Folder | Content | Start with |
|---|---|---|
| [`quickstarts/`](quickstarts) | 39 short C# samples. Each one shows a single feature and all of them are built by one .NET 10 console project for each platform | `dotnet run --project Quickstarts_<Platform>.csproj -- <SampleName>` |
| [`docs-samples/`](docs-samples) | The 779 code samples of 139 documentation topics, unchanged, one file per sample in its own language (C#, Java, Python, JavaScript, PHP, Go, shell, PowerShell, Dockerfile, HTML, XML, YAML, JSON). Every folder links back to its topic | Copy the file you need; the topic explains it |
| [`demo/`](demo) | The two demo applications of the download package: the ASP.NET Core demo that is online at [winnovative-software.com](https://www.winnovative-software.com/winnovative-pdf-next-aspnet-demo/), with the code behind each of its pages, and the console demo. Every platform has its own project file over the same sources | Open the solution of your platform and run |
| [`classic-demo/`](classic-demo) | The demo application of Winnovative HTML to PDF Converter Classic on the Next engine. The code is the Classic one, in the `Winnovative` namespace, and the projects reference the `Winnovative.HtmlToPdf.<Platform>` packages. It shows what an existing Classic application produces after the package reference is replaced | [`classic-demo/README.md`](classic-demo/README.md) |
| [`service-clients/`](service-clients) | A program in Java, in Python, in Node.js, in PHP and in Go, and one for the .NET client. Each program goes through seventeen operations: HTML, Word and Markdown to PDF, HTML to Markdown and to image, then creating, editing, merging, splitting, redacting and tagging PDF documents, making a PDF smaller and bringing it to PDF/A. These languages reach the engine through the Winnovative PDF Next Self-hosted Service | [`service-clients/README.md`](service-clients/README.md) |

The C# code is written for the `Winnovative.Pdf.Next` namespace, version 21.4. The quickstarts take the license key from the `WINNOVATIVE_LICENSE_KEY` environment variable. When the variable is not set the library works in demo mode and marks the documents it creates. In the other languages the license key belongs to the service, so the programs have no key at all.

## Run your first quickstart

```bash
git clone https://github.com/winnovative/winnovative-next-samples
cd winnovative-next-samples/quickstarts
dotnet run --project Quickstarts_Windows.csproj -- HtmlToPdf.Basic https://www.winnovative-software.com
dotnet run --project Quickstarts_Windows.csproj
```

The first `dotnet run` converts a web page. The second one, without a sample name, prints the names of all the samples. On another platform use the project of that platform: `Quickstarts_Linux.csproj`, `Quickstarts_Linux.Arm64.csproj`, `Quickstarts_MacOS.csproj`, `Quickstarts_Windows.Arm64.csproj`, `Quickstarts_MultiPlatform.csproj` or `Quickstarts_MultiPlatform.Arm64.csproj`.

How the folder is organized:

- The code of a sample is one file, `quickstarts/Samples/<Name>.cs`.
- Seven project files in the same folder build the same samples, each against the NuGet package of one platform. A project has its own `obj` and `bin` subfolder, so the builds do not overwrite each other. The demo applications follow the same layout.
- The input documents are in `quickstarts/Files`: a Word, an Excel, an RTF, a Markdown and a PDF document, a report without tags, a Factur-X invoice with its HTML page, a page with signature fields and a test certificate. A build copies them next to the executable.
- A sample needs no arguments. It writes its results to an `output` folder next to the executable. Give your own file or URL as the argument after the sample name when you want to convert something else.

| Sample | What it does |
|---|---|
| [`HtmlToPdf.Basic`](quickstarts/Samples/HtmlToPdf.Basic.cs) | Converts a web page by URL and an HTML string to PDF |
| [`HtmlToPdf.PageSetup`](quickstarts/Samples/HtmlToPdf.PageSetup.cs) | Goes through the page layouts: the desktop layout on A4, a template as wide as the page, the Save as PDF output of Chrome, a receipt on a single page, a page as wide as the browser window |
| [`HtmlToPdf.HeadersFooters`](quickstarts/Samples/HtmlToPdf.HeadersFooters.cs) | Adds a header and a footer written in HTML, with page numbers |
| [`HtmlToPdf.DynamicContent`](quickstarts/Samples/HtmlToPdf.DynamicContent.cs) | Waits for content created by JavaScript: a fixed delay, an element that appears, a signal sent by the page |
| [`HtmlToPdf.RenderingModes`](quickstarts/Samples/HtmlToPdf.RenderingModes.cs) | Works with the renderer process that stays running: the global settings, starting it ahead of the first conversion, its replacement and its status |
| [`HtmlToPdf.Parallel`](quickstarts/Samples/HtmlToPdf.Parallel.cs) | Converts several web pages at the same time and joins the results in one PDF |
| [`HtmlToPdf.Standards`](quickstarts/Samples/HtmlToPdf.Standards.cs) | Creates PDF/UA and PDF/A documents |
| [`HtmlToPdf.Security`](quickstarts/Samples/HtmlToPdf.Security.cs) | Sets passwords, permissions and the document properties |
| [`HtmlToPdf.DigitalSignature`](quickstarts/Samples/HtmlToPdf.DigitalSignature.cs) | Signs the PDF with a visible PAdES signature. The level is B-B, or B-T when a timestamp server URL is the second argument |
| [`HtmlToPdf.ElectronicInvoice`](quickstarts/Samples/HtmlToPdf.ElectronicInvoice.cs) | Builds a Factur-X / ZUGFeRD invoice: the page comes from HTML, the invoice XML is embedded, the result is PDF/A-3 and PDF/UA-1 |
| [`HtmlToImage`](quickstarts/Samples/HtmlToImage.cs) | Saves a web page as a PNG image |
| [`HtmlToMarkdown`](quickstarts/Samples/HtmlToMarkdown.cs) | Turns a web page and an HTML string into Markdown and picks the main content with a CSS selector |
| [`WordToPdf`](quickstarts/Samples/WordToPdf.cs) | Converts a DOCX document to PDF |
| [`ExcelToPdf`](quickstarts/Samples/ExcelToPdf.cs) | Converts an XLSX workbook to PDF |
| [`RtfToPdf`](quickstarts/Samples/RtfToPdf.cs) | Converts an RTF document to PDF |
| [`MarkdownToPdf`](quickstarts/Samples/MarkdownToPdf.cs) | Converts a Markdown document to PDF |
| [`WordToMarkdown`](quickstarts/Samples/WordToMarkdown.cs) | Converts a DOCX document to Markdown and saves its pictures as files |
| [`ExcelToMarkdown`](quickstarts/Samples/ExcelToMarkdown.cs) | Converts an XLSX workbook to Markdown: the tables of each worksheet under a heading with the worksheet name |
| [`RtfToMarkdown`](quickstarts/Samples/RtfToMarkdown.cs) | Converts an RTF document to Markdown |
| [`PdfProcessor.PdfToText`](quickstarts/Samples/PdfProcessor.PdfToText.cs) | Reads the text of a PDF, in the layout of the page or in reading order |
| [`PdfProcessor.PdfToMarkdown`](quickstarts/Samples/PdfProcessor.PdfToMarkdown.cs) | Converts a PDF to Markdown. Headings, lists, tables and links are found from the content of the pages and the images are saved as PNG files |
| [`PdfProcessor.FindText`](quickstarts/Samples/PdfProcessor.FindText.cs) | Searches a PDF for a text and prints where each match is on its page |
| [`PdfProcessor.PdfToImage`](quickstarts/Samples/PdfProcessor.PdfToImage.cs) | Saves the pages of a PDF as PNG images |
| [`PdfProcessor.ExtractImages`](quickstarts/Samples/PdfProcessor.ExtractImages.cs) | Takes out the images stored in a PDF |
| [`PdfEditor.Stamp`](quickstarts/Samples/PdfEditor.Stamp.cs) | Puts a stamp made from an HTML template on the pages of an existing PDF |
| [`PdfEditor.SignatureFields`](quickstarts/Samples/PdfEditor.SignatureFields.cs) | Creates signature fields in the places the HTML page marks for each signer, then signs the first field |
| [`PdfDocument.MultipleHtml`](quickstarts/Samples/PdfDocument.MultipleHtml.cs) | Renders several HTML documents one after another into the same PDF with `PdfDocument.AddHtml` |
| [`PdfEditor.EditPages`](quickstarts/Samples/PdfEditor.EditPages.cs) | Changes an existing PDF: a cover page with HTML content is inserted, a page is rotated and a bookmark is added |
| [`PdfEditor.FillForm`](quickstarts/Samples/PdfEditor.FillForm.cs) | Builds a PDF form in code and then fills it in the saved document. With `flatten` as argument the fields become static content |
| [`PdfMerge.PageRanges`](quickstarts/Samples/PdfMerge.PageRanges.cs) | Joins whole documents, a blank page and selected pages, and adds a bookmark for each part |
| [`PdfSplit`](quickstarts/Samples/PdfSplit.cs) | Extracts page ranges and splits a PDF into documents of one page |
| [`PdfRedactor.Redact`](quickstarts/Samples/PdfRedactor.Redact.cs) | Removes a name, the email addresses, the phone numbers and the IBANs from a PDF for good |
| [`PdfTagger.AutoTag`](quickstarts/Samples/PdfTagger.AutoTag.cs) | Adds accessibility tags to a PDF that has none, saves it as PDF/UA-1 and reports what was tagged |
| [`TaggedPdfToMarkdown`](quickstarts/Samples/TaggedPdfToMarkdown.cs) | Converts a tagged PDF to Markdown from the structure of the document. The sample report is tagged first |
| [`PdfOptimizer`](quickstarts/Samples/PdfOptimizer.cs) | Shrinks a PDF and reports its size before and after |
| [`PdfStandardConverter`](quickstarts/Samples/PdfStandardConverter.cs) | Brings an existing PDF to PDF/A-2b and reports the issues left |
| [`PdfEditor.ReadDetails`](quickstarts/Samples/PdfEditor.ReadDetails.cs) | Reads the signatures, the attached files and the annotations a PDF has |
| [`PdfRedactor.TextLines`](quickstarts/Samples/PdfRedactor.TextLines.cs) | Reads the text lines of a page together with their positions |
| [`PdfProcessor.Printers`](quickstarts/Samples/PdfProcessor.Printers.cs) | Lists the system printers and the abilities of the default one; nothing is printed |

## Other languages: Java, Python, Node.js, PHP, Go

Winnovative PDF Next is loaded as a library only by .NET applications. A Java, Python, Node.js, PHP or Go application works with the same engine in another way: it calls the [Winnovative PDF Next Self-hosted Service](https://www.winnovative-software.com/winnovative-pdf-next-service) through the library of its language. You start the service yourself, on your own machines, as a Docker container or as a program installed on Windows, Linux or macOS. The classes of these libraries have the names, the options and the results of the .NET classes.

```bash
docker run -d --name winnovative -p 127.0.0.1:8460:8460 winnovative/winnovative-next-service:21.4.1
cd winnovative-next-samples/service-clients/python
pip install -r requirements.txt
python quickstart.py
```

| Language | Package | Needs | Program | Samples of the getting started topic |
|---|---|---|---|---|
| Java | [`com.winnovative-software:winnovative-next-client`](https://central.sonatype.com/artifact/com.winnovative-software/winnovative-next-client), Maven Central | Java 8 or later | [`service-clients/java`](service-clients/java) | [`getting-started-in-java`](docs-samples/getting-started-in-java) |
| Python | [`winnovative-next-client`](https://pypi.org/project/winnovative-next-client/), PyPI | Python 3.8 or later | [`service-clients/python`](service-clients/python) | [`getting-started-in-python`](docs-samples/getting-started-in-python) |
| Node.js | [`@winnovative/next-client`](https://www.npmjs.com/package/@winnovative/next-client), npm | Node.js 18 or later | [`service-clients/nodejs`](service-clients/nodejs) | [`getting-started-in-nodejs`](docs-samples/getting-started-in-nodejs) |
| PHP | [`winnovative/next-client`](https://packagist.org/packages/winnovative/next-client), Packagist | PHP 8.1 or later | [`service-clients/php`](service-clients/php) | [`getting-started-in-php`](docs-samples/getting-started-in-php) |
| Go | [`github.com/winnovative/winnovative-next-client-go/v21`](https://github.com/winnovative/winnovative-next-client-go), Go module | Go 1.24 or later | [`service-clients/go`](service-clients/go) | [`getting-started-in-go`](docs-samples/getting-started-in-go) |
| .NET client | [`Winnovative.Pdf.Next.Client`](https://www.nuget.org/packages/Winnovative.Pdf.Next.Client), NuGet | .NET Standard 2.0 | [`service-clients/dotnet-client`](service-clients/dotnet-client) | [`winnovative-pdf-next-client-for-dotnet`](docs-samples/winnovative-pdf-next-client-for-dotnet) |

The last row is for .NET applications that cannot load the library, for example in a container built on Alpine Linux. The `Winnovative.Pdf.Next.Client` namespace has the classes of the library and sends the work to the service. On Windows, Linux and macOS a .NET application references the library and does not need the service.

A C# sample of this repository becomes a sample in another language through a small set of naming rules. They are listed in [`service-clients/README.md`](service-clients/README.md), and [`use-the-code-samples-in-other-languages`](docs-samples/use-the-code-samples-in-other-languages) shows one sample in every language. For the service itself see [`run-the-service-with-docker`](docs-samples/run-the-service-with-docker), [`install-the-service-on-windows`](docs-samples/install-the-service-on-windows), [`install-the-service-on-linux`](docs-samples/install-the-service-on-linux), [`install-the-service-on-macos`](docs-samples/install-the-service-on-macos) and [`service-settings`](docs-samples/service-settings).

## The demo applications

- **ASP.NET Core demo.** In Visual Studio open the solution of your platform, make `Winnovative_Next_AspNetDemo_<Platform>_net10.0` the startup project and press F5. From a terminal, go to `demo/AspNetDemo` and run `dotnet run --project Winnovative_Next_AspNetDemo_<Platform>_net10.0.csproj`. The demo opens at `http://localhost:27200`. To run it on another machine publish it first (`dotnet publish <project> -c Release -o publish`) and start it from the `publish` folder. The executable in `bin` does not work on its own, because a build does not copy the `wwwroot` folder there.
- **Classic demo on the Next engine.** It starts the same way: `Winnovative_Classic_AspNetDemo_<Platform>_net10.0` as the startup project in Visual Studio, or `dotnet run --project Winnovative_Classic_AspNetDemo_<Platform>_net10.0.csproj` in `classic-demo/AspNetDemo`. It opens at `http://localhost:27250`.
- **Console demo.** It runs from the build output: `Winnovative_Next_ConsoleDemo_<Platform>_net10.0 /outFileName:output.pdf https://www.winnovative-software.com`. Without arguments it prints its options.
- **Quickstarts.** `Quickstarts.exe <SampleName> [input]` from the build output under `quickstarts/bin/<Platform>`, or `dotnet run --project Quickstarts_<Platform>.csproj -- <SampleName>`.

More details are in [`demo/README.md`](demo/README.md) and in [`classic-demo/README.md`](classic-demo/README.md).

## One solution for each platform

| Solution | NuGet package | Where it runs |
|---|---|---|
| `Winnovative.Pdf.Next.Samples.Windows.sln` | `Winnovative.Pdf.Next.Windows` | Windows x64 |
| `Winnovative.Pdf.Next.Samples.Windows.Arm64.sln` | `Winnovative.Pdf.Next.Windows.Arm64` | Windows ARM64 |
| `Winnovative.Pdf.Next.Samples.Linux.sln` | `Winnovative.Pdf.Next.Linux` | Linux x64 |
| `Winnovative.Pdf.Next.Samples.Linux.Arm64.sln` | `Winnovative.Pdf.Next.Linux.Arm64` | Linux ARM64 |
| `Winnovative.Pdf.Next.Samples.MacOS.sln` | `Winnovative.Pdf.Next.MacOS` | macOS on Apple Silicon |
| `Winnovative.Pdf.Next.Samples.MultiPlatform.sln` | `Winnovative.Pdf.Next` | Windows x64 and Linux x64 from one build |
| `Winnovative.Pdf.Next.Samples.MultiPlatform.Arm64.sln` | `Winnovative.Pdf.Next.Windows.Arm64` and `Winnovative.Pdf.Next.Linux.Arm64` | Windows ARM64 and Linux ARM64 from one build |

A solution contains four projects of its platform: the quickstarts, the ASP.NET Core demo, the console demo and the Classic demo on the Next engine, all for .NET 10. The Classic demo references the `Winnovative.HtmlToPdf` package of the same platform. The demo folders also have project files for .NET 8. The `build` workflow of this repository builds the seven solutions on Windows, Linux and macOS runners, and the `service-clients` workflow starts the service from its Docker image and runs the six programs of `service-clients/`. On Linux the engine needs a few [system packages](https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/getting-started-on-linux.htm) before the first conversion.

## The samples of the documentation

In each topic folder, `README.md` contains the code of the samples, every sample under a heading with its file name and section.

| Topic | Samples |
|---|---|
| [Access a HTML Page Using GET and POST HTTP Methods](docs-samples/access-html-pages-with-get-and-post) | 1 |
| [Add a Digital Signature to Generated PDF Document](docs-samples/digitally-sign-the-generated-pdf) | 2 |
| [Add Attachments to Generated PDF](docs-samples/add-attachments-to-generated-pdf) | 3 |
| [Add Bookmarks and Open Action to Generated PDF](docs-samples/add-bookmarks-and-open-action) | 3 |
| [Add Cookies to HTML Page Request](docs-samples/add-cookies-to-html-page-request) | 1 |
| [Add Excel Workbooks to PDF Documents](docs-samples/add-excel-workbooks-to-pdf-documents) | 2 |
| [Add File Attachments to Existing PDF](docs-samples/add-file-attachments-to-existing-pdf) | 3 |
| [Add Header and Footer to PDF from Multiple HTML](docs-samples/header-and-footer-on-pdf-from-multiple-html) | 3 |
| [Add HTML as Image to Existing PDF](docs-samples/add-html-as-image-to-existing-pdf) | 2 |
| [Add HTML in Header and Footer Using Browser Mode](docs-samples/html-header-and-footer-in-browser-mode) | 3 |
| [Add HTML in Header and Footer with Page Numbers](docs-samples/html-header-and-footer-with-page-numbers) | 5 |
| [Add HTML Stamp with Page Numbering to Existing PDF](docs-samples/add-html-stamp-to-existing-pdf) | 8 |
| [Add HTML Stamp with Page Numbering to Generated PDF](docs-samples/add-html-stamp-to-generated-pdf) | 4 |
| [Add HTML to Existing PDF](docs-samples/add-html-to-existing-pdf) | 4 |
| [Add HTTP Headers to HTML Page Request](docs-samples/add-http-headers-to-html-page-request) | 1 |
| [Add Images to Existing PDF](docs-samples/add-images-to-existing-pdf) | 1 |
| [Add Link Annotations to Existing PDF](docs-samples/add-link-annotations-to-existing-pdf) | 2 |
| [Add Markdown Content to PDF Documents](docs-samples/add-markdown-content-to-pdf-documents) | 3 |
| [Add Pages of Other PDF Documents to Existing PDF](docs-samples/add-pdf-pages-to-existing-pdf) | 2 |
| [Add Polylines, Polygons and Paths to Existing PDF](docs-samples/add-paths-and-polygons-to-existing-pdf) | 1 |
| [Add RTF Documents to PDF Documents](docs-samples/add-rtf-documents-to-pdf-documents) | 3 |
| [Add Shapes to Existing PDF](docs-samples/add-shapes-to-existing-pdf) | 1 |
| [Add Signature Fields from HTML Elements](docs-samples/add-signature-fields-from-html-elements) | 1 |
| [Add Text Annotations to Existing PDF](docs-samples/add-text-annotations-to-existing-pdf) | 2 |
| [Add Text to Existing PDF](docs-samples/add-text-to-existing-pdf) | 4 |
| [Add Word Documents to PDF Documents](docs-samples/add-word-documents-to-pdf-documents) | 3 |
| [Add, Insert, Move, Rotate and Remove PDF Pages](docs-samples/add-insert-move-rotate-and-remove-pdf-pages) | 5 |
| [Apply Redaction Annotations in PDF](docs-samples/apply-redaction-annotations-in-pdf) | 3 |
| [Auto Create Hierarchical Bookmarks](docs-samples/auto-create-hierarchical-bookmarks) | 3 |
| [Auto Create Table of Contents](docs-samples/auto-create-table-of-contents) | 10 |
| [Auto Tag PDF for Accessibility](docs-samples/auto-tag-pdf-for-accessibility) | 5 |
| [Avoid Page Breaks Inside HTML Elements Using CSS](docs-samples/avoid-page-break-inside-elements-uising-css) | 2 |
| [Build and Publish Demo Applications](docs-samples/build-and-publish-demo-applications) | 33 |
| [Convert a HTML Page to PDF in Same Session](docs-samples/convert-html-page-to-pdf-in-same-session) | 2 |
| [Convert Excel XLSX to Markdown](docs-samples/convert-excel-xlsx-to-markdown) | 9 |
| [Convert Excel XLSX to PDF](docs-samples/convert-excel-xlsx-to-pdf) | 26 |
| [Convert Existing PDF to PDF/A](docs-samples/convert-pdf-to-pdfa) | 3 |
| [Convert HTML Pages with Authentication](docs-samples/convert-html-pages-with-authentication) | 2 |
| [Convert HTML through a Proxy Server](docs-samples/convert-html-through-proxy-server) | 1 |
| [Convert HTML to Markdown](docs-samples/convert-html-to-markdown) | 8 |
| [Convert HTML with SVG to PDF](docs-samples/convert-html-with-svg-to-pdf) | 1 |
| [Convert HTML with Web Fonts to PDF](docs-samples/convert-html-with-web-fonts-to-pdf) | 1 |
| [Convert Internal Links from HTML to PDF](docs-samples/convert-internal-links-from-html-to-pdf) | 1 |
| [Convert Markdown to PDF](docs-samples/convert-markdown-to-pdf) | 16 |
| [Convert Multiple HTML Pages to PDF in Parallel](docs-samples/convert-multiple-html-to-pdf-in-parallel) | 1 |
| [Convert Multiple HTML to a Single PDF](docs-samples/merge-multiple-html-to-pdf) | 1 |
| [Convert PDF Pages to Images](docs-samples/convert-pdf-pages-to-images) | 27 |
| [Convert PDF to Markdown](docs-samples/convert-pdf-to-markdown) | 10 |
| [Convert PDF to Text](docs-samples/convert-pdf-to-text) | 20 |
| [Convert RTF to Markdown](docs-samples/convert-rtf-to-markdown) | 7 |
| [Convert RTF to PDF](docs-samples/convert-rtf-to-pdf) | 26 |
| [Convert RTF to PDF with Document Headers and Footers](docs-samples/convert-rtf-to-pdf-with-document-headers-and-footers) | 3 |
| [Convert Tagged PDF to Markdown](docs-samples/convert-tagged-pdf-to-markdown) | 10 |
| [Convert the Current HTML Page to PDF](docs-samples/convert-current-html-page-to-pdf) | 1 |
| [Convert Word DOCX to Markdown](docs-samples/convert-word-docx-to-markdown) | 7 |
| [Convert Word DOCX to PDF](docs-samples/convert-word-docx-to-pdf) | 19 |
| [Convert Word to PDF with Document Fonts](docs-samples/convert-word-to-pdf-with-document-fonts) | 4 |
| [Convert Word to PDF with Document Headers and Footers](docs-samples/convert-word-to-pdf-with-document-headers-and-footers) | 3 |
| [Convert Word to PDF with Outline, Open Action and Attachments](docs-samples/convert-word-to-pdf-with-outline-open-action-and-attachments) | 5 |
| [Create Electronic Invoices from Word](docs-samples/create-electronic-invoices-from-word) | 1 |
| [Create Factur-X, ZUGFeRD and XRechnung Electronic Invoices](docs-samples/create-electronic-invoice-pdf) | 1 |
| [Create PDF Documents](docs-samples/create-pdf-documents) | 12 |
| [Create PDF Documents with File Attachments](docs-samples/create-pdf-documents-with-file-attachments) | 4 |
| [Create PDF Documents with Gradient Fills](docs-samples/create-pdf-documents-with-gradient-fills) | 3 |
| [Create PDF Documents with HTML as Image](docs-samples/create-pdf-documents-with-html-as-image) | 4 |
| [Create PDF Documents with HTML Content](docs-samples/create-pdf-documents-with-html-content) | 6 |
| [Create PDF Documents with Images](docs-samples/create-pdf-documents-with-images) | 5 |
| [Create PDF Documents with Link Annotations](docs-samples/create-pdf-documents-with-link-annotations) | 3 |
| [Create PDF Documents with Pages of Other PDF Documents](docs-samples/create-pdf-documents-with-pdf-pages) | 2 |
| [Create PDF Documents with Polylines, Polygons and Paths](docs-samples/create-pdf-documents-with-paths-and-polygons) | 2 |
| [Create PDF Documents with Shapes](docs-samples/create-pdf-documents-with-shapes) | 2 |
| [Create PDF Documents with Text](docs-samples/create-pdf-documents-with-text) | 11 |
| [Create PDF Documents with Text Annotations](docs-samples/create-pdf-documents-with-text-annotations) | 3 |
| [Create PDF Forms from Code](docs-samples/create-pdf-forms-from-code) | 3 |
| [Create PDF Forms from HTML Forms](docs-samples/create-pdf-forms-from-html-forms) | 2 |
| [Create PDF/UA and PDF/A Compliant Documents](docs-samples/create-pdfua-and-pdfa-documents) | 1 |
| [Create PDF/UA and PDF/A Documents](docs-samples/create-pdf-documents-with-standards) | 2 |
| [Digitally Sign Existing PDF](docs-samples/digitally-sign-existing-pdf) | 3 |
| [Extract Images from PDF](docs-samples/extract-images-from-pdf) | 24 |
| [Fill, Flatten and Edit PDF Forms](docs-samples/fill-flatten-and-edit-pdf-forms) | 4 |
| [Get the Text Lines and Words of PDF Pages with Their Positions](docs-samples/get-text-lines-and-words-from-pdf) | 3 |
| [Getting Started with Winnovative PDF Next for .NET on Linux](docs-samples/getting-started-on-linux) | 9 |
| [Getting Started with Winnovative PDF Next for .NET on macOS](docs-samples/getting-started-on-macos) | 5 |
| [Getting Started with Winnovative PDF Next for .NET on Windows](docs-samples/getting-started-on-windows) | 5 |
| [Getting Started with Winnovative PDF Next in Go](docs-samples/getting-started-in-go) | 14 |
| [Getting Started with Winnovative PDF Next in Java](docs-samples/getting-started-in-java) | 14 |
| [Getting Started with Winnovative PDF Next in Node.js](docs-samples/getting-started-in-nodejs) | 13 |
| [Getting Started with Winnovative PDF Next in PHP](docs-samples/getting-started-in-php) | 13 |
| [Getting Started with Winnovative PDF Next in Python](docs-samples/getting-started-in-python) | 13 |
| [HTML to Image Converter Overview](docs-samples/html-to-image-converter-overview) | 1 |
| [HTML To PDF Converter Options](docs-samples/html-to-pdf-converter-options) | 2 |
| [HTML to PDF Converter Overview](docs-samples/html-to-pdf-converter-overview) | 1 |
| [HTML to PDF Page Setup and Scaling](docs-samples/html-to-pdf-page-setup-and-scaling) | 15 |
| [HTML to PDF Rendering Modes and the Persistent Rendering Engine](docs-samples/html-to-pdf-rendering-modes) | 3 |
| [Insert Page Breaks in PDF Using CSS in HTML](docs-samples/insert-page-breaks-in-pdf-using-css) | 2 |
| [Install the Winnovative PDF Next Self-hosted Service on Linux](docs-samples/install-the-service-on-linux) | 7 |
| [Install the Winnovative PDF Next Self-hosted Service on macOS](docs-samples/install-the-service-on-macos) | 7 |
| [Install the Winnovative PDF Next Self-hosted Service on Windows](docs-samples/install-the-service-on-windows) | 8 |
| [Licensing for Winnovative PDF Next](docs-samples/licensing-for-winnovative-pdf-next) | 1 |
| [List, Extract and Remove Attached Files of Existing PDF](docs-samples/list-extract-and-remove-embedded-files) | 3 |
| [Merge PDF Documents](docs-samples/merge-pdf-documents) | 5 |
| [Migrate HTML to PDF Page Setup and Headers from Winnovative Classic](docs-samples/migrate-html-to-pdf-from-classic) | 15 |
| [Print PDF Documents](docs-samples/print-pdf-documents) | 6 |
| [Publish Winnovative PDF Next ASP.NET Demo to Docker on Linux](docs-samples/publish-to-docker-on-linux) | 14 |
| [Publish Winnovative PDF Next ASP.NET Demo to Docker on Windows](docs-samples/publish-to-docker-on-windows) | 9 |
| [Read the Digital Signatures of Existing PDF](docs-samples/read-digital-signatures-of-pdf) | 2 |
| [Read, Update and Remove Annotations in Existing PDF](docs-samples/read-update-and-remove-annotations-in-pdf) | 4 |
| [Redact Areas and Pages of PDF](docs-samples/redact-areas-and-pages-in-pdf) | 3 |
| [Redact Text and Personal Data in PDF](docs-samples/redact-text-and-personal-data-in-pdf) | 5 |
| [Reduce the File Size of PDF Documents](docs-samples/reduce-pdf-file-size) | 2 |
| [Repeat HTML Table Header and Footer in PDF Pages](docs-samples/repeat-html-table-header-and-footer-in-pdf) | 2 |
| [Retrieve HTML Element Positions in PDF](docs-samples/retrieve-html-element-positions-in-pdf) | 2 |
| [Retrieve HTML to PDF Conversion Information](docs-samples/retrieve-html-to-pdf-conversion-information) | 2 |
| [Run the Winnovative PDF Next Self-hosted Service with Docker](docs-samples/run-the-service-with-docker) | 4 |
| [Search for Text in PDF](docs-samples/search-for-text-in-pdf) | 18 |
| [Select Conversion Triggering Mode](docs-samples/select-conversion-triggering-mode) | 6 |
| [Select HTML Elements to Convert to Image](docs-samples/select-html-elements-to-convert-to-image) | 1 |
| [Select HTML Elements to Convert to PDF](docs-samples/select-html-elements-to-convert-to-pdf) | 1 |
| [Select HTML Elements to Exclude from Image](docs-samples/select-html-elements-to-exclude-from-image) | 1 |
| [Select HTML Elements to Exclude from PDF](docs-samples/select-html-elements-to-exclude-from-pdf) | 1 |
| [Select Media Type for Screen or Print](docs-samples/select-media-type-for-screen-or-print) | 2 |
| [Set PDF Viewer Preferences for the Generated PDF Document](docs-samples/set-pdf-viewer-preferences) | 3 |
| [Set Permissions and Password of the Generated PDF Document](docs-samples/set-pdf-permissions-and-password) | 2 |
| [Set the Page Boxes of Existing PDF](docs-samples/set-page-boxes-of-existing-pdf) | 3 |
| [Settings of the Winnovative PDF Next Self-hosted Service](docs-samples/service-settings) | 4 |
| [Split PDF Documents](docs-samples/split-pdf-documents) | 4 |
| [Use the Code Samples of the Documentation in Java, Python, Node.js, PHP and Go](docs-samples/use-the-code-samples-in-other-languages) | 6 |
| [Using Winnovative PDF Next for .NET in Amazon ECS on AWS Fargate](docs-samples/publish-to-amazon-ecs) | 9 |
| [Using Winnovative PDF Next for .NET in AWS Elastic Beanstalk on Linux](docs-samples/publish-to-aws-elastic-beanstalk-linux) | 4 |
| [Using Winnovative PDF Next for .NET in AWS Elastic Beanstalk on Windows](docs-samples/publish-to-aws-elastic-beanstalk-windows) | 2 |
| [Using Winnovative PDF Next for .NET in AWS Lambda](docs-samples/publish-to-aws-lambda) | 7 |
| [Using Winnovative PDF Next for .NET in Azure Container Apps](docs-samples/publish-to-azure-container-apps) | 7 |
| [Using Winnovative PDF Next for .NET in Azure Functions on Linux](docs-samples/publish-to-azure-function-linux) | 14 |
| [Using Winnovative PDF Next for .NET in Google Cloud Run](docs-samples/publish-to-google-cloud-run) | 7 |
| [Using Winnovative PDF Next for .NET in Kubernetes](docs-samples/publish-to-kubernetes) | 7 |
| [Using Winnovative PDF Next for .NET on  Azure App Service for Linux](docs-samples/publish-to-azure-app-service-linux) | 5 |
| [Winnovative PDF Next Client for .NET](docs-samples/winnovative-pdf-next-client-for-dotnet) | 4 |
| [Winnovative PDF Next for .NET Overview](docs-samples/winnovative-pdf-next-overview) | 3 |
| [Winnovative PDF Next for .NET Overview](docs-samples/winnovative-pdf-next-user-guide) | 3 |

## From DinkToPdf without code changes

The file `DinkToPdfAdapter.cs` in [`migration/dinktopdf`](migration/dinktopdf) gives a project written for DinkToPdf or Haukcode.WkHtmlToPdfDotNet the same class names on top of Winnovative PDF Next, so the project builds as it is and wkhtmltopdf is removed. A console sample and the table of settings are in the same folder.

## Links

- [Documentation of Winnovative PDF Next](https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/), [the components of the library](https://www.winnovative-software.com/winnovative-pdf-next-dotnet), [the packages on NuGet](https://www.nuget.org/profiles/Winnovative)
- [Downloads](https://www.winnovative-software.com/download): the demo package for Windows, Linux and macOS with .NET 8 and .NET 10 projects, the Classic demo on the Next engine, and the Self-hosted Service
- [Moving from Winnovative Classic to Winnovative PDF Next](https://www.winnovative-software.com/winnovative-classic-to-next-migration)
- [The Self-hosted Service](https://www.winnovative-software.com/winnovative-pdf-next-service) and its libraries: [Java](https://www.winnovative-software.com/winnovative-pdf-next-client-java), [Python](https://www.winnovative-software.com/winnovative-pdf-next-client-python), [Node.js](https://www.winnovative-software.com/winnovative-pdf-next-client-node), [PHP](https://www.winnovative-software.com/winnovative-pdf-next-client-php), [Go](https://www.winnovative-software.com/winnovative-pdf-next-client-go), [.NET client](https://www.winnovative-software.com/winnovative-pdf-next-client-dotnet)
- [Skills for AI coding assistants](https://github.com/winnovative/winnovative-agent-skills): the rules of the API, written for Claude Code, GitHub Copilot, Cursor and other assistants
- [Prices and licenses](https://www.winnovative-software.com/buy), [questions and answers](https://www.winnovative-software.com/faq)

## License

The code of this repository is under the MIT license. Winnovative PDF Next, its Self-hosted Service and the libraries for the other languages are commercial software. You can evaluate them for as long as you need: without a license key they work in demo mode and mark the documents they create.
