# Getting Started with Winnovative PDF Next for .NET on Linux

Winnovative PDF Next for .NET is a library that can be integrated into any type of .NET application to create and process PDF documents.

Source topic: https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/getting-started-on-linux.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Include Winnovative.Pdf.Next Namespace | 2 |
| `Sample2.sh` | Install Dependency Packages | 1 |
| `Sample3.sh` | Install Dependency Packages | 1 |
| `Sample4.sh` | Set Execution Permissions for HTML to PDF Converter | 1 |
| `Sample5.sh` | Set Execution Permissions for PDF Processor | 1 |
| `Sample6.cs` | Convert an HTML string to PDF | 8 |
| `Sample7.cs` | Convert a URL to PDF | 9 |
| `Sample8.cs` | Convert an HTML string to PDF in ASP.NET | 9 |
| `Sample9.cs` | Convert a URL to PDF in ASP.NET | 10 |

## Sample1.cs: Include Winnovative.Pdf.Next Namespace

```csharp
// add this using statement at the top of your C# file
using Winnovative.Pdf.Next;
```

## Sample2.sh: Install Dependency Packages

```bash
sudo apt update && sudo apt install -y libnss3 libatk-bridge2.0-0 libcairo2 libpango-1.0-0
```

## Sample3.sh: Install Dependency Packages

```bash
sudo dnf install -y nss at-spi2-atk cairo pango
```

## Sample4.sh: Set Execution Permissions for HTML to PDF Converter

```bash
chmod +x winnovative_runtimes/linux-x64/native/winnovative_loadhtml
```

## Sample5.sh: Set Execution Permissions for PDF Processor

```bash
chmod +x winnovative_runtimes/linux-x64/native/winnovative_pdfprocessor
```

## Sample6.cs: Convert an HTML string to PDF

```csharp
// create the converter object where you want to perform the conversion
HtmlToPdfConverter converter = new HtmlToPdfConverter();

// convert an HTML string to a memory buffer
byte[] htmlToPdfBuffer = converter.ConvertHtml("<b>Hello World</b> from Winnovative !", null);

// write the memory buffer to a PDF file
System.IO.File.WriteAllBytes("HtmlToMemory.pdf", htmlToPdfBuffer);
```

## Sample7.cs: Convert a URL to PDF

```csharp
// create the converter object where you want to perform the conversion
HtmlToPdfConverter converter = new HtmlToPdfConverter();

// convert a URL to a memory buffer
string htmlPageURL = "http://www.winnovative-software.com";
byte[] urlToPdfBuffer = converter.ConvertUrl(htmlPageURL);

// write the memory buffer to a PDF file
System.IO.File.WriteAllBytes("UrlToMemory.pdf", urlToPdfBuffer);
```

## Sample8.cs: Convert an HTML string to PDF in ASP.NET

```csharp
// create the converter object where you want to perform the conversion
HtmlToPdfConverter converter = new HtmlToPdfConverter();

// convert an HTML string to a memory buffer
byte[] htmlToPdfBuffer = converter.ConvertHtml("<b>Hello World</b> from Winnovative !", null);

FileResult fileResult = new FileContentResult(htmlToPdfBuffer, "application/pdf");
fileResult.FileDownloadName = "HtmlToPdf.pdf";
return fileResult;
```

## Sample9.cs: Convert a URL to PDF in ASP.NET

```csharp
// create the converter object where you want to perform the conversion
HtmlToPdfConverter converter = new HtmlToPdfConverter();

// convert a URL to a memory buffer
string htmlPageURL = "http://www.winnovative-software.com";
byte[] urlToPdfBuffer = converter.ConvertUrl(htmlPageURL);

FileResult fileResult = new FileContentResult(urlToPdfBuffer, "application/pdf");
fileResult.FileDownloadName = "UrlToPdf.pdf";
return fileResult;
```
