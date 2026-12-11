using Winnovative.Pdf.Next;

namespace Winnovative.Pdf.Next.Samples
{
    // Run with: dotnet run --project Quickstarts_<Platform>.csproj -- HtmlToPdf.Basic [arguments]
    public static class HtmlToPdf_Basic
    {
        public static void Run(string[] args)
        {
            // Set the license key from an environment variable; without it the output is watermarked (demo mode).
            string? licenseKey = Environment.GetEnvironmentVariable("WINNOVATIVE_LICENSE_KEY");
            if (!string.IsNullOrEmpty(licenseKey))
                Licensing.LicenseKey = licenseKey;

            string url = args.Length > 0 ? args[0] : "https://www.winnovative-software.com";

            var converter = new HtmlToPdfConverter();
            byte[] pdf = converter.ConvertUrl(url);
            File.WriteAllBytes(SampleFiles.Output("url.pdf"), pdf);
            Console.WriteLine($"output/url.pdf: {pdf.Length:N0} bytes");

            // Converter instances are not reusable: create a new one for every conversion.
            // HTML string; the base URL resolves relative images, CSS and links
            converter = new HtmlToPdfConverter();
            string html = "<html><body><h1>Hello from Winnovative PDF Next</h1><p>Converted on " + DateTime.Now + "</p></body></html>";
            pdf = converter.ConvertHtml(html, "https://www.winnovative-software.com");
            File.WriteAllBytes(SampleFiles.Output("string.pdf"), pdf);
            Console.WriteLine($"output/string.pdf: {pdf.Length:N0} bytes");
        }
    }
}
