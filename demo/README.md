# The demo applications of Winnovative PDF Next

This folder holds the two demo applications of the download package `Winnovative-Next-v21.4.1.zip`, with the layout they have there. Each application has one set of sources and, in the same folder, a project file for every platform and for each of .NET 10 and .NET 8. A project builds into its own `obj` and `bin` subfolders, so several of them can be built next to each other.

| Project name contains | NuGet package | Where it runs |
|---|---|---|
| `_Windows` or `_Windows.Arm64` | `Winnovative.Pdf.Next.Windows` or `Winnovative.Pdf.Next.Windows.Arm64` | Windows x64 or ARM64 |
| `_Linux` or `_Linux.Arm64` | `Winnovative.Pdf.Next.Linux` or `Winnovative.Pdf.Next.Linux.Arm64` | Linux x64 or ARM64 |
| `_MacOS` | `Winnovative.Pdf.Next.MacOS` | macOS on Apple Silicon |
| `_MultiPlatform` or `_MultiPlatform.Arm64` | `Winnovative.Pdf.Next`, or `Winnovative.Pdf.Next.Windows.Arm64` together with `Winnovative.Pdf.Next.Linux.Arm64` | Windows and Linux from one build |

The name of a project ends in `_net10.0` or `_net8.0`, for example `Winnovative_Next_AspNetDemo_Linux_net10.0.csproj`. The solutions in the root of the repository contain the .NET 10 projects.

## AspNetDemo

This is the ASP.NET Core MVC application you can try at [winnovative-software.com](https://www.winnovative-software.com/winnovative-pdf-next-aspnet-demo/). The C# code of each demo page is in a controller under `Controllers/`:

- HTML to PDF, with electronic invoices and digital signatures, HTML to Image and HTML to Markdown
- PDF Creator, and PDF Editor with forms, page operations, merge and split, the signatures found in a document, PDF to PDF/A conversion and smaller PDF files
- Word, Excel, RTF and Markdown to PDF, and Word, Excel and RTF to Markdown
- Redact PDF and Tag PDF
- PDF to Text, PDF to Markdown, Find Text, PDF to Image and Extract PDF Images

Three pages are about the application as a whole. Global Settings sets the license key, the HTML rendering mode and the maximum number of parallel conversions. Persistent Renderer Process shows the state of the renderer process and how many times it was replaced. HTML to PDF Benchmark converts one document on several threads and reports the throughput and the latency.

A build does not copy `wwwroot` (the styles, the images and the input files of the demo) to `bin`. During development ASP.NET Core serves that folder from the project folder. For this reason do not start the executable found in `bin`; run the application in one of these three ways:

- **From Visual Studio.** Open `Winnovative.Pdf.Next.Samples.<Platform>.sln` from the root of the repository, set `Winnovative_Next_AspNetDemo_<Platform>_net10.0` as the startup project and press F5.
- **From the .NET CLI.** In the `AspNetDemo` folder run `dotnet run --project Winnovative_Next_AspNetDemo_Windows_net10.0.csproj`, with the project of your platform.
- **Published.** `dotnet publish Winnovative_Next_AspNetDemo_Linux_net10.0.csproj -c Release -o publish` puts `wwwroot` next to the executable. From the `publish` folder the application runs on any machine, under IIS or in a container.

Visual Studio and `dotnet run` open the demo in the browser at `http://localhost:27200`. Both read the address, and the request to open a browser, from `Properties/launchSettings.json`, a file used only during development. A publish does not include it, so a published application listens on `http://localhost:5000`, the default address of ASP.NET Core. To keep the first address start the application with `--urls http://localhost:27200` or set the `ASPNETCORE_URLS` environment variable.

## ConsoleDemo

A command-line HTML to PDF converter in one file, `Program.cs`. It is the smallest complete application built on the library. It has no content files, so it runs from the build output as well:

```bash
dotnet run --project Winnovative_Next_ConsoleDemo_Linux_net10.0.csproj -- https://www.winnovative-software.com
# or after a build: bin/Linux_net10.0/Debug/net10.0/Winnovative_Next_ConsoleDemo_Linux_net10.0 https://www.winnovative-software.com
```

The result is `output.pdf`, with A4 pages. The web page is laid out as in a browser window 1024 pixels wide and scaled to the width of the PDF page. The options are written before the URL, and the console demo lists all of them when it is started without arguments. One example for each page layout:

```bash
# The same layout with a 1280 pixel browser window, on A4 landscape pages
dotnet run --project Winnovative_Next_ConsoleDemo_Linux_net10.0.csproj -- /outFileName:fit.pdf /htmlViewerWidth:1280 /orientation:Landscape https://www.winnovative-software.com
# A page designed for the paper size, laid out at the width of Letter pages
dotnet run --project Winnovative_Next_ConsoleDemo_Linux_net10.0.csproj -- /outFileName:page-width.pdf /layout:LayoutAtPageWidth /pageSize:Letter https://www.winnovative-software.com
# The output of the Save as PDF command of Chrome
dotnet run --project Winnovative_Next_ConsoleDemo_Linux_net10.0.csproj -- /outFileName:chrome.pdf /layout:PrintLikeChrome https://www.winnovative-software.com
# A page as wide as the browser window, with all the content on one page
dotnet run --project Winnovative_Next_ConsoleDemo_Linux_net10.0.csproj -- /outFileName:window.pdf /layout:PageWidthFromBrowserWindow /singlePage:true https://www.winnovative-software.com
```

## Before you run

- **Linux.** Install the [system packages](https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/getting-started-on-linux.htm) the engine needs.
- **.NET 11.** Change `TargetFramework` to `net11.0` in a project file and build with the .NET 11 SDK.
- **License key.** Without one the library works in demo mode and stamps the documents it creates. The ASP.NET demo sets the key in a single place, the `DemoSettings` class in `Models/Settings`, and the Global Settings page can change it while the application runs. In the console demo the key is set at the top of `Program.cs`.
