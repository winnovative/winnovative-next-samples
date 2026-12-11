# The Winnovative Classic demo, running on the Next engine

This folder holds the demo application of the download package `Winnovative-Classic-Demo-v21.1.0.zip`, with the layout it has there. It is the ASP.NET Core demo of Winnovative HTML to PDF Converter Classic. Its code uses the Classic API and the `Winnovative` namespace, and its projects reference the `Winnovative.HtmlToPdf.<Platform>` packages, in which the Classic API works over the Chromium engine of Winnovative PDF Next.

If you have an application written for Winnovative Classic, this is what it becomes once you replace the package reference and change nothing else. You can open the pages of the demo to see how Classic code behaves on the new engine.

| Project name contains | NuGet package | Where it runs |
|---|---|---|
| `_Windows` or `_Windows.Arm64` | `Winnovative.HtmlToPdf.Windows` or `Winnovative.HtmlToPdf.Windows.Arm64` | Windows x64 or ARM64 |
| `_Linux` or `_Linux.Arm64` | `Winnovative.HtmlToPdf.Linux` or `Winnovative.HtmlToPdf.Linux.Arm64` | Linux x64 or ARM64 |
| `_MacOS` | `Winnovative.HtmlToPdf.MacOS` | macOS on Apple Silicon |
| `_MultiPlatform` or `_MultiPlatform.Arm64` | the Windows and the Linux package of the same architecture | Windows and Linux from one build |

There is one set of sources and a project file for every platform and for each of .NET 10 and .NET 8, for example `Winnovative_Classic_AspNetDemo_Linux_net10.0.csproj`. A project builds into its own `obj` and `bin` subfolders. The solutions in the root of the repository contain the .NET 10 projects.

## What the demo contains

The controllers under `Controllers/` are grouped as in the Classic demo:

- `HTML_to_PDF`: getting started, headers and footers, bookmarks, table of contents, page breaks, internal and URI links, HTML elements location and visibility, HTTP headers, cookies, GET and POST, proxy, triggering modes, media types, web fonts, SVG, PDF forms, security, viewer preferences, PDF standards, electronic invoices, watermarks and stamps, merge with existing PDF
- `HTML_to_Image`: HTML to image and HTML to SVG
- `PDF_Creator`: documents built from code with text, images, graphics, HTML, links, bookmarks, attachments, forms, text notes, security and viewer preferences
- `PDF_Editor`: fill PDF forms, merge, split and stamp

## How to run it

- **From Visual Studio.** Open `Winnovative.Pdf.Next.Samples.<Platform>.sln` from the root of the repository, set `Winnovative_Classic_AspNetDemo_<Platform>_net10.0` as the startup project and press F5.
- **From the .NET CLI.** In the `AspNetDemo` folder run `dotnet run --project Winnovative_Classic_AspNetDemo_Windows_net10.0.csproj`, with the project of your platform. The demo opens at `http://localhost:27250`, the address written in `Properties/launchSettings.json`.
- **Published.** `dotnet publish -c Release -r linux-x64 -o publish/linux-x64-net10.0 Winnovative_Classic_AspNetDemo_Linux_net10.0.csproj`. A published application listens on `http://localhost:5000`; give another address with `--urls` or with the `ASPNETCORE_URLS` environment variable.

## Reaching the Next options from Classic code

The Classic converter does its work through a Winnovative PDF Next converter that it creates for each conversion. The `Next` property exposes this converter. To set an option that the Classic API does not have, subscribe to the `NextConverterCreated` event and set the option on the converter the handler receives. The Getting Started page chooses a PDF/A-2, PDF/A-3, PDF/A-4, PDF/UA or WTPDF standard like this, and the Create Electronic Invoice page adds the invoice:

```csharp
htmlToPdfConverter.NextConverterCreated += nextConverter =>
{
    nextConverter.PdfDocumentOptions.PdfStandard = Winnovative.Pdf.Next.PdfStandard.PdfA3b;
    nextConverter.PdfDocumentOptions.AddElectronicInvoice(invoice);
    nextConverter.PdfViewerPreferences.PageMode = Winnovative.Pdf.Next.ViewerPageMode.UseAttachments;
};
```

## Before you run on Linux or macOS

- **System packages on Linux.** Install the [packages the engine needs](https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/getting-started-on-linux.htm). macOS needs none.
- **libgdiplus.** A part of the pages work with `System.Drawing` objects: the pages that draw text with a system font or add a `System.Drawing.Image`, and Convert HTML to Image, whose result is a `System.Drawing.Image`. On Linux and macOS System.Drawing needs the native libgdiplus library. Azure App Service for Linux already has it. On Debian and Ubuntu install it with `apt-get install libgdiplus` (Red Hat and Amazon Linux take it from EPEL) and on macOS with `brew install mono-libgdiplus`.
- **Apple Silicon.** .NET does not look for libraries in the Homebrew folder. Create a link in the folder of the application, meaning the build output folder or the publish folder: `ln -s /opt/homebrew/lib/libgdiplus.dylib libgdiplus.dylib`. Repeat it after a clean build or a new publish, because the folder is created again.

When libgdiplus is missing, the error page of the demo tells which library failed to load. The remaining pages work without it.

## License key

The pages set the `LicenseKey` property of the Classic converter and document objects, the same way a Classic application does. A version 21 HTML to PDF license key is valid for both Winnovative Classic and Winnovative PDF Next, so an application on version 21 keeps its key. Without a valid key the documents have the evaluation stamp.

The migration is described step by step in [Moving from Winnovative Classic to Winnovative PDF Next](https://www.winnovative-software.com/winnovative-classic-to-next-migration).
