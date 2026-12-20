# Keep your DinkToPdf code and convert with Winnovative PDF Next

This folder has one C# file, `DinkToPdfAdapter.cs`, with the class names of [DinkToPdf](https://www.nuget.org/packages/DinkToPdf): `IConverter`, `SynchronizedConverter`, `PdfTools`, `HtmlToPdfDocument`, `GlobalSettings`, `ObjectSettings` and their settings classes. Behind those names the conversion is made by Winnovative PDF Next, with its Chromium engine. Code written for DinkToPdf or for [Haukcode.WkHtmlToPdfDotNet](https://www.nuget.org/packages/Haukcode.WkHtmlToPdfDotNet) builds against the file as it is, and wkhtmltopdf is no longer needed. The adapter is source code you copy, so you can read it and adjust it.

| File | Content |
|---|---|
| [`DinkToPdfAdapter.cs`](DinkToPdfAdapter.cs) | The adapter, with the differences from DinkToPdf listed in the comment at the top |
| [`Program.cs`](Program.cs) | A DinkToPdf program left as it was: an invoice with header and footer, then a web page by URL |
| [`DinkToPdfSample.csproj`](DinkToPdfSample.csproj) | The .NET 10 console project of the sample |

## Steps for an existing project

1. Take out the DinkToPdf package and reference the Winnovative PDF Next package for the platform of the application. The names are `Winnovative.Pdf.Next.Windows`, `Winnovative.Pdf.Next.Linux` and `Winnovative.Pdf.Next.MacOS`, each with an `.Arm64` variant, and `Winnovative.Pdf.Next` for all of them.

   ```shell
   dotnet remove package DinkToPdf
   dotnet add package Winnovative.Pdf.Next.Windows
   ```

2. Add `DinkToPdfAdapter.cs` to the project.
3. Remove the `libwkhtmltox` files from the deployment and the lines that load them. This start-up code

   ```csharp
   // the native wkhtmltopdf library, loaded from a file deployed with the application
   var context = new CustomAssemblyLoadContext();
   context.LoadUnmanagedLibrary(Path.Combine(Directory.GetCurrentDirectory(), "libwkhtmltox.dll"));

   builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
   ```

   is reduced to

   ```csharp
   Winnovative.Pdf.Next.Licensing.LicenseKey = "your-license-key";

   builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
   ```

The rest of the application stays the same, for example:

```csharp
var doc = new HtmlToPdfDocument
{
    GlobalSettings = {
        ColorMode = ColorMode.Color,
        Orientation = Orientation.Portrait,
        PaperSize = PaperKind.A4,
        Margins = new MarginSettings { Top = 20, Bottom = 20, Left = 15, Right = 15 },
        DocumentTitle = "Invoice 1042"
    },
    Objects = {
        new ObjectSettings {
            PagesCount = true,
            HtmlContent = html,
            WebSettings = { DefaultEncoding = "utf-8" },
            HeaderSettings = { FontName = "Arial", FontSize = 9, Right = "Page [page] of [toPage]", Line = true },
            FooterSettings = { FontName = "Arial", FontSize = 9, Center = "Invoice 1042" }
        }
    }
};

byte[] pdf = converter.Convert(doc);
```

## Code written for Haukcode.WkHtmlToPdfDotNet

With the `WKHTMLTOPDFDOTNET` compilation symbol the file declares its classes in the `WkHtmlToPdfDotNet` and `WkHtmlToPdfDotNet.Contracts` namespaces, which is what that code imports:

```xml
<PropertyGroup>
  <DefineConstants>$(DefineConstants);WKHTMLTOPDFDOTNET</DefineConstants>
</PropertyGroup>
```

## Where each setting goes

| Setting in DinkToPdf | Member of Winnovative PDF Next | Details |
|---|---|---|
| `GlobalSettings.PaperSize`, `Orientation`, width of `ViewportSize` | `FitBrowserWindowToPage(pageSize, orientation, windowWidth)` | A4, portrait and a 1024 pixel window when not set |
| `GlobalSettings.Margins` | `PdfDocumentOptions.LeftMargin`, `RightMargin`, `TopMargin`, `BottomMargin` | converted to points; 10 mm for a margin that is not set |
| `GlobalSettings.DocumentTitle` | `PdfDocumentInfo.Title` |  |
| `GlobalSettings.Outline`, `OutlineDepth`, `ObjectSettings.IncludeInOutline` | `PdfDocumentOptions.GenerateDocumentOutline`, `OutlineHeadingSelectors` | bookmarks from the headings |
| `GlobalSettings.PageOffset` | `PageNumberOffset` and `TotalPagesOffset` of the header and footer |  |
| `GlobalSettings.Out` | the PDF is written to the file | `Convert` returns an empty array |
| `ObjectSettings.HtmlContent` | `ConvertHtml` |  |
| `ObjectSettings.Page` | `ConvertUrl` | a URL or the path of a file |
| `ObjectSettings.ProduceForms` | `PdfDocumentOptions.GeneratePdfFormFields` |  |
| `WebSettings.Background` | `PdfDocumentOptions.PrintBackgrounds` |  |
| `WebSettings.PrintMediaType` | `MediaType` | `"print"` when true, otherwise `"screen"` |
| `WebSettings.EnableJavascript` | `JavaScriptEnabled` |  |
| `LoadSettings.JSDelay` | `ConversionDelay` | milliseconds become seconds, rounded up |
| `LoadSettings.ZoomFactor` | `HtmlViewerZoom` | 1.5 becomes 150 |
| `LoadSettings.Username`, `Password` | `AuthenticationOptions` |  |
| `LoadSettings.CustomHeaders`, `RepeatCustomHeaders` | `HttpRequestHeaders`, `PersistentHttpRequestHeaders` |  |
| `LoadSettings.Cookies` | `HttpRequestCookies` |  |
| `LoadSettings.Post` (WkHtmlToPdfDotNet) | `HttpPostFields` |  |
| `LoadSettings.BlockLocalFileAccess` | `LocalFilesEnabled` | set to false |
| `HeaderSettings`, `FooterSettings` | `PdfDocumentOptions.PdfHtmlHeader.Html`, `PdfHtmlFooter.Html` | HTML built from `Left`, `Center`, `Right`, `FontName`, `FontSize`, `Line`, `Spacing` |
| `HeaderSettings.HtmUrl`, `FooterSettings.HtmUrl` (`HtmlUrl` in WkHtmlToPdfDotNet) | `HtmlSourceUrl` of the header and footer |  |
| several `ObjectSettings` | `PdfMerge` | one conversion for each object |

## Differences to expect

- Chromium renders the page in place of the Qt WebKit engine of wkhtmltopdf. Text can wrap and pages can break at other places when the layout was tuned for wkhtmltopdf. Current CSS and JavaScript are supported.
- Headers and footers are generated as HTML. The variables `[page]`, `[toPage]`, `[frompage]`, `[date]`, `[isodate]`, `[time]`, `[title]`, `[doctitle]`, `[webpage]`, `[sitepage]` and `[sitepages]` are filled in, `[section]` and `[subsection]` are removed. When the header is a page given in `HtmUrl`, it writes `{page_number}` and `{total_pages}`; nothing is passed in the query string.
- Several `ObjectSettings` are converted one after another and merged. Each object counts its pages from the beginning in headers and footers.
- When a conversion fails, `Error` and `Finished` are raised and the exception of the library is thrown. `PhaseChanged`, `ProgressChanged` and `Warning` exist and are not raised.
- `SynchronizedConverter` has no queue: conversions run in parallel.

The settings below are kept so that the code compiles and they change nothing:

| Class | Settings |
|---|---|
| `GlobalSettings` | `ColorMode`, `UseCompression`, `DPI`, `ImageDPI`, `ImageQuality`, `Copies`, `Collate`, `DumpOutline`, `CookieJar`, the height of `ViewportSize` |
| `ObjectSettings` | `UseExternalLinks`, `UseLocalLinks`, `PagesCount`, `Encoding` |
| `WebSettings` | `LoadImages`, `EnableIntelligentShrinking`, `MinimumFontSize`, `DefaultEncoding`, `UserStyleSheet`, `enablePlugins` |
| `LoadSettings` | `StopSlowScript`, `DebugJavascript`, `LoadErrorHandling`, `Proxy` |

## Running the sample

```shell
dotnet run
dotnet run -- https://www.example.com
```

`invoice.pdf` is always written. A URL in the command line adds `page.pdf`, a landscape Letter page. The evaluation mark appears on the pages until a license key is set.

## After the switch

The adapter changes the engine and leaves the code alone. For code written from now on, the API of the library is more direct: the [guide for moving from DinkToPdf](https://www.winnovative-software.com/dinktopdf-to-winnovative-migration) puts every DinkToPdf setting beside the Winnovative PDF Next call, the [guide for wkhtmltopdf](https://www.winnovative-software.com/wkhtmltopdf-to-winnovative-migration) does it for the command line options, and the [documentation](https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/) describes the whole API.
