# Java, Python, Node.js, PHP, Go and .NET client programs for Winnovative PDF Next

Six programs, one in each folder, that create and process PDF documents with Winnovative PDF Next from a language other than C#, and from a .NET application that works with the service instead of loading the library.

Winnovative PDF Next itself is a .NET library and runs inside a .NET application. For Java, Python, Node.js, PHP and Go there is the [Winnovative PDF Next Self-hosted Service](https://www.winnovative-software.com/winnovative-pdf-next-service), which hosts the same engine, and a library for each language that talks to it. These libraries keep the class names, the options and the results of the .NET library.

You start the service yourself: as a Docker container, or installed on Windows, Linux or macOS. A library connects to the address you give it and to nothing else, so the HTML, the documents and the PDF files do not leave your machines.

## What a program does

A program goes through the main operations of Winnovative PDF Next in order. Each operation takes a few lines, short enough to copy into an application:

1. a web page and an HTML string to PDF, with the page size, the orientation and a footer with page numbers
2. a PDF protected with a password
3. a Word document and a Markdown string to PDF
4. a web page to Markdown
5. a web page to an image
6. a PDF document created from text
7. text added to a page of an existing PDF document
8. PDF documents merged into one
9. a PDF document split into parts
10. the text of a PDF document, as plain text and as Markdown
11. the pages of a PDF document as images
12. a text redacted in a PDF document
13. a PDF document tagged for accessibility
14. a PDF document made smaller
15. a PDF document brought to PDF/A
16. conversions started asynchronously (with a deadline in Go, with the timeout of the request in PHP)
17. the error raised for a document that is not a PDF

## Step 1: the service

```bash
docker run -d --name winnovative -p 127.0.0.1:8460:8460 winnovative/winnovative-next-service:21.4.1
curl http://127.0.0.1:8460/version
```

A service started without a license key works in evaluation mode. It is the full product, and the documents it creates carry a demo watermark. To run it licensed add `-e WINNOVATIVE_LICENSE_KEY=your-license-key` to the command. If you do not use Docker, [download the service](https://www.winnovative-software.com/download) for Windows, Linux or macOS and start it with `.\manage.ps1 run` or `./manage.sh run`.

## Step 2: the program of your language

| Folder | Library | Requires | Run |
|---|---|---|---|
| [`java/`](java) | [`com.winnovative-software:winnovative-next-client`](https://central.sonatype.com/artifact/com.winnovative-software/winnovative-next-client), from Maven Central | Java 8 or later, Maven | `mvn` |
| [`python/`](python) | [`winnovative-next-client`](https://pypi.org/project/winnovative-next-client/), from PyPI | Python 3.8 or later | `pip install -r requirements.txt` then `python quickstart.py` |
| [`nodejs/`](nodejs) | [`@winnovative/next-client`](https://www.npmjs.com/package/@winnovative/next-client), from npm | Node.js 18 or later | `npm install` then `node quickstart.mjs` |
| [`php/`](php) | [`winnovative/next-client`](https://packagist.org/packages/winnovative/next-client), from Packagist | PHP 8.1 or later, Composer | `composer install` then `php quickstart.php` |
| [`go/`](go) | [`github.com/winnovative/winnovative-next-client-go/v21`](https://github.com/winnovative/winnovative-next-client-go), a Go module | Go 1.24 or later | `go run .` |
| [`dotnet-client/`](dotnet-client) | [`Winnovative.Pdf.Next.Client`](https://www.nuget.org/packages/Winnovative.Pdf.Next.Client), from NuGet | .NET 10 SDK | `dotnet run` |

A program prints a line for every operation. Its files go to an `output` folder created next to the program. The Word document used at operation 3 is [`data/contract.docx`](data).

The address the programs connect to is `http://127.0.0.1:8460`. When the service is somewhere else, give its address as the argument: `python quickstart.py http://pdf-server:8460`, `node quickstart.mjs http://pdf-server:8460`, `php quickstart.php http://pdf-server:8460`, `go run . http://pdf-server:8460`, `dotnet run -- http://pdf-server:8460`, `mvn -Dexec.args=http://pdf-server:8460`. For a service that was started with API keys, set the `WINNOVATIVE_API_KEY` environment variable to your key before you run the program.

## When to use the .NET client

On Windows, Linux and macOS a .NET application references the Winnovative PDF Next library directly and has no need for the service. The [quickstarts](../quickstarts) of this repository work this way. The `Winnovative.Pdf.Next.Client` package is for .NET applications that run in a place where the library is not available, a container based on Alpine Linux for example. Its namespace, `Winnovative.Pdf.Next.Client`, contains the same classes. The topic is [Winnovative PDF Next Client for .NET](https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/winnovative-pdf-next-client-for-dotnet.htm).

## Reading a C# sample in another language

Because the classes and the options are those of the .NET library, a C# sample from this repository or from the documentation turns into Java, Python, Node.js, PHP or Go code with a few naming rules:

| In C# | Java | Python | Node.js | PHP | Go |
|---|---|---|---|---|---|
| `HtmlToPdfConverter` | the same name | the same name | the same name | the same name | the same name, created with `NewHtmlToPdfConverter()` |
| `PdfPageSize` (property) | `getPdfPageSize()`, `setPdfPageSize(value)` | `pdf_page_size` | `pdfPageSize` | `pdfPageSize` | `PdfPageSize` |
| `ConvertUrl(url)` | `convertUrl(url)` | `convert_url(url)` | `await convertUrl(url)` | `convertUrl($url)` | `ConvertUrl(url)`, which also returns an error |
| `PdfPageOrientation.Landscape` | `PdfPageOrientation.Landscape` | `PdfPageOrientation.Landscape` | `"Landscape"` | `PdfPageOrientation::Landscape` | `PdfPageOrientationLandscape` |
| `PdfPageSize.A4` | `PdfPageSize.A4` | `PdfPageSize.A4` | `PdfPageSize.A4` | `PdfPageSize::a4()` | `PdfPageSizeA4` |

One sample written in every language is in [Use the Code Samples of the Documentation in Java, Python, Node.js, PHP and Go](../docs-samples/use-the-code-samples-in-other-languages).

## Where to read more

- Getting started topics, whose samples are in [`docs-samples/`](../docs-samples): [Java](https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/getting-started-in-java.htm), [Python](https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/getting-started-in-python.htm), [Node.js](https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/getting-started-in-nodejs.htm), [PHP](https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/getting-started-in-php.htm), [Go](https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/getting-started-in-go.htm)
- Topics about the service: [Run the Service with Docker](https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/run-the-service-with-docker.htm), [Install the Service on Windows, Linux and macOS](https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/install-the-service.htm), [Service Settings](https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/service-settings.htm)
- The API reference of each library: [Java](https://www.winnovative-software.com/help/winnovative-pdf-next-client-java/index.html), [Python](https://www.winnovative-software.com/help/winnovative-pdf-next-client-python/index.html), [Node.js](https://www.winnovative-software.com/help/winnovative-pdf-next-client-nodejs/index.html), [PHP](https://www.winnovative-software.com/help/winnovative-pdf-next-client-php/index.html), [Go](https://www.winnovative-software.com/help/winnovative-pdf-next-client-go/index.html), [.NET client](https://www.winnovative-software.com/help/winnovative-pdf-next-client-dotnet/index.html)
- Pages on the website: [Self-hosted Service](https://www.winnovative-software.com/winnovative-pdf-next-service), [Java](https://www.winnovative-software.com/winnovative-pdf-next-client-java), [Python](https://www.winnovative-software.com/winnovative-pdf-next-client-python), [Node.js](https://www.winnovative-software.com/winnovative-pdf-next-client-node), [PHP](https://www.winnovative-software.com/winnovative-pdf-next-client-php), [Go](https://www.winnovative-software.com/winnovative-pdf-next-client-go), [.NET client](https://www.winnovative-software.com/winnovative-pdf-next-client-dotnet)
