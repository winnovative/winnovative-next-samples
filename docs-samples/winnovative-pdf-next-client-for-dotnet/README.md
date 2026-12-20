# Winnovative PDF Next Client for .NET

A .NET application on Windows, Linux or macOS references the Winnovative PDF Next library and the engine runs inside the application. The Winnovative PDF Next Client for .NET is a second package with the same API for the .NET applications that run where the library is not available, such as a container based on Alpine Linux, which is not based on glibc. The client sends each operation to an Winnovative PDF Next Self-hosted Service that you run in a Docker container or on another machine.

Source topic: https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/winnovative-pdf-next-client-for-dotnet.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.sh` | Use the Client | 1 |
| `Sample2.cs` | Use the Client | 16 |
| `Sample3.cs` | Convert a Page That Lives on Your Computer | 2 |
| `Sample4.cs` | Optimize, Archive and Inspect PDF Documents | 3 |

## Sample1.sh: Use the Client

```bash
dotnet add package Winnovative.Pdf.Next.Client
```

## Sample2.cs: Use the Client

```csharp
using Winnovative.Pdf.Next.Client;

ServiceConnection.Default =
    new ServiceConnection("http://127.0.0.1:8460");

var converter = new HtmlToPdfConverter();
converter.PdfDocumentOptions.PdfPageSize = PdfPageSize.A4;
converter.PdfDocumentOptions.PdfHtmlFooter.Html =
    "Page {page_number} of {total_pages}";

// a web page, by URL
converter.ConvertUrlToFile("https://www.winnovative-software.com", "page.pdf");

// an HTML string, with the base URL of its images and CSS
byte[] pdf = converter.ConvertHtml(
    "<h1>Hello World</h1>", "https://www.winnovative-software.com");
```

## Sample3.cs: Convert a Page That Lives on Your Computer

```csharp
var converter = new HtmlToPdfConverter { SendLocalResources = true };
converter.ConvertUrlToFile(@"C:\site\index.html", "Site.pdf");
```

## Sample4.cs: Optimize, Archive and Inspect PDF Documents

```csharp
var optimizer = new PdfOptimizer();
optimizer.OptimizeToFile("Merged.pdf", "Merged_Small.pdf", null);
Console.WriteLine($"{optimizer.Result.OriginalSize} bytes reduced to {optimizer.Result.OptimizedSize} bytes");
```
