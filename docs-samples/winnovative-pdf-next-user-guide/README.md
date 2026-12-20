# Winnovative PDF Next for .NET Overview

Winnovative PDF Next for .NET is a library that can be integrated into any type of .NET application to create and process PDF documents.

Source topic: https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/winnovative-pdf-next-user-guide.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Winnovative.Pdf.Next Namespace | 2 |
| `Sample2.cs` | Sample C# Code to Convert an HTML String to PDF | 8 |
| `Sample3.cs` | Convert a URL to PDF | 9 |

## Sample1.cs: Winnovative.Pdf.Next Namespace

```csharp
// add this using statement at the top of your C# file
using Winnovative.Pdf.Next;
```

## Sample2.cs: Sample C# Code to Convert an HTML String to PDF

```csharp
// create the converter object in your code where you want to run conversion
HtmlToPdfConverter converter = new HtmlToPdfConverter();

// convert an HTML string to a memory buffer
byte[] htmlToPdfBuffer = converter.ConvertHtml("<b>Hello World</b> from Winnovative !", null);

// write the data from the memory buffer to a PDF file
System.IO.File.WriteAllBytes("HtmlToMemory.pdf", htmlToPdfBuffer);
```

## Sample3.cs: Convert a URL to PDF

```csharp
// create the converter object where you want to perform the conversion
HtmlToPdfConverter converter = new HtmlToPdfConverter();

// convert a URL to a memory buffer
string htmlPageURL = "http://www.winnovative-software.com";
byte[] urlToPdfBuffer = converter.ConvertUrl(htmlPageURL);

// write the data from the memory buffer to a PDF file
System.IO.File.WriteAllBytes("UrlToMemory.pdf", urlToPdfBuffer);
```
