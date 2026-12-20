# Convert HTML to Markdown

Winnovative PDF Next for .NET can convert HTML pages and HTML strings to Markdown text. The headings, paragraphs, lists, tables, code blocks, links and images of the HTML document are written with the Markdown syntax, which makes the content easy to store, to index and to pass to AI tools.

Source topic: https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/convert-html-to-markdown.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | Convert HTML to Markdown Using the HtmlToMarkdownConverter Class | 5 |
| `Sample2.cs` | Convert HTML to Markdown Using the HtmlToMarkdownConverter Class | 6 |
| `Sample3.cs` | Convert HTML to Markdown Using the HtmlToMarkdownConverter Class | 4 |
| `Sample4.cs` | Markdown Options | 5 |
| `Sample5.cs` | Markdown Options | 5 |
| `Sample6.cs` | HTML Loading Options | 2 |
| `Sample7.cs` | Asynchronous HTML to Markdown Methods | 3 |
| `Sample8.cs` | Code Sample - Convert HTML to Markdown | 95 |

## Sample1.cs: Convert HTML to Markdown Using the HtmlToMarkdownConverter Class

```csharp
// Create a HTML to Markdown converter object with default settings
HtmlToMarkdownConverter htmlToMarkdownConverter = new HtmlToMarkdownConverter();

// Convert the web page to a Markdown string
string markdown = htmlToMarkdownConverter.ConvertUrl("https://www.example.com");
```

## Sample2.cs: Convert HTML to Markdown Using the HtmlToMarkdownConverter Class

```csharp
// Create a HTML to Markdown converter object with default settings
HtmlToMarkdownConverter htmlToMarkdownConverter = new HtmlToMarkdownConverter();

// Convert the HTML string to a Markdown string
// The base URL is used to resolve the relative URLs found in the HTML string
string markdown = htmlToMarkdownConverter.ConvertHtml("<h1>Title</h1><p>The first paragraph</p>", "https://www.example.com/");
```

## Sample3.cs: Convert HTML to Markdown Using the HtmlToMarkdownConverter Class

```csharp
HtmlToMarkdownConverter htmlToMarkdownConverter = new HtmlToMarkdownConverter();

// Convert the web page and write the Markdown text to a file
htmlToMarkdownConverter.ConvertUrlToFile("https://www.example.com", "page.md");
```

## Sample4.cs: Markdown Options

```csharp
// Write the text of the links without their addresses
htmlToMarkdownConverter.IncludeLinks = false;

// Embed the images in the Markdown text
htmlToMarkdownConverter.ImageMode = MarkdownImageMode.Embed;
```

## Sample5.cs: Markdown Options

```csharp
// Convert only the main content of the page
htmlToMarkdownConverter.ConvertedElementsSelector = "main";

// Leave the navigation and the footer out of the Markdown
htmlToMarkdownConverter.ExcludedElementsSelector = "nav, footer";
```

## Sample6.cs: HTML Loading Options

```csharp
// Start the conversion after the element with the given CSS selector is present in the page
htmlToMarkdownConverter.WaitForSelector = "#content-loaded";
```

## Sample7.cs: Asynchronous HTML to Markdown Methods

```csharp
HtmlToMarkdownConverter htmlToMarkdownConverter = new HtmlToMarkdownConverter();

string markdown = await htmlToMarkdownConverter.ConvertUrlAsync("https://www.example.com", cancellationToken);
```

## Sample8.cs: Code Sample - Convert HTML to Markdown

```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Winnovative_Next_AspNetDemo.Models;
using Winnovative_Next_AspNetDemo.Models.HTML_to_Markdown;

// Use Winnovative Namespace
using Winnovative.Pdf.Next;

namespace Winnovative_Next_AspNetDemo.Controllers.HTML_to_Markdown
{
    public class HTML_to_MarkdownController : Controller
    {
        public IActionResult Index()
        {
            var model = new HTML_to_Markdown_ViewModel();

            return View(model);
        }

        [HttpPost]
        public ActionResult ConvertHtmlToMarkdown(HTML_to_Markdown_ViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = ModelStateHelper.GetModelErrors(ModelState);
                throw new ValidationException(errorMessage);
            }

            // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.LicenseKey = "your-license-key";

            // Create a HTML to Markdown converter object with default settings
            HtmlToMarkdownConverter htmlToMarkdownConverter = new HtmlToMarkdownConverter();

            // Set HTML Viewer width in pixels which is the equivalent in converter of the browser window width
            htmlToMarkdownConverter.HtmlViewerWidth = model.HtmlViewerWidth;

            // Write the links of the HTML document as Markdown links
            htmlToMarkdownConverter.IncludeLinks = model.IncludeLinks;

            // Set how the images of the HTML document are written in Markdown
            htmlToMarkdownConverter.ImageMode = SelectedImageMode(model.ImageMode);

            // Set the maximum time in seconds to wait for HTML page to be loaded
            // Leave it not set for a default 120 seconds maximum wait time
            htmlToMarkdownConverter.NavigationTimeout = model.NavigationTimeout;

            // Set an additional delay in seconds to wait for JavaScript or AJAX calls after page load completed
            // Set this property to 0 if you don't need to wait for such asynchronous operations to finish
            if (model.ConversionDelay.HasValue)
                htmlToMarkdownConverter.ConversionDelay = model.ConversionDelay.Value;

            string markdown = null;
            if (model.HtmlPageSource == "Url")
            {
                string url = model.Url;

                // Convert the HTML page given by an URL to Markdown
                markdown = htmlToMarkdownConverter.ConvertUrl(url);
            }
            else
            {
                string htmlString = model.HtmlString;
                string baseUrl = model.BaseUrl;

                // Convert a HTML string with a base URL to Markdown
                markdown = htmlToMarkdownConverter.ConvertHtml(htmlString ?? string.Empty, baseUrl);
            }

            // Send the Markdown file to browser
            FileResult fileResult = new FileContentResult(Encoding.UTF8.GetBytes(markdown), "text/markdown; charset=utf-8");
            fileResult.FileDownloadName = "HTML_to_Markdown.md";

            return fileResult;
        }

        private MarkdownImageMode SelectedImageMode(string selectedValue)
        {
            switch (selectedValue)
            {
                case "None":
                    return MarkdownImageMode.None;
                case "KeepSource":
                    return MarkdownImageMode.KeepSource;
                case "Embed":
                    return MarkdownImageMode.Embed;
                default:
                    return MarkdownImageMode.Link;
            }
        }
    }
}
```
