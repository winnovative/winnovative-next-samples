# Getting Started with Winnovative PDF Next in PHP

This topic shows how to use Winnovative PDF Next in a PHP application: how to add the library, how to connect it to your Winnovative PDF Next Self-hosted Service and how to convert and process documents.

Source topic: https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/getting-started-in-php.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.sh` | Install the Package | 1 |
| `Sample2.php` | Set the Address of the Service | 4 |
| `Sample3.php` | Convert HTML to PDF | 14 |
| `Sample4.php` | Convert a Page That Lives on Your Computer | 3 |
| `Sample5.php` | Convert Word, Excel, RTF and Markdown to PDF | 2 |
| `Sample6.php` | Convert HTML to Markdown | 2 |
| `Sample7.php` | Create a PDF Document | 6 |
| `Sample8.php` | Merge PDF Documents | 4 |
| `Sample9.php` | Extract Text and Markdown from a PDF | 3 |
| `Sample10.php` | Tag a PDF for Accessibility | 4 |
| `Sample11.php` | Optimize, Archive and Inspect PDF Documents | 3 |
| `Sample12.php` | Documents and Files | 2 |
| `Sample13.php` | Handle the Errors | 9 |

## Sample1.sh: Install the Package

```bash
composer require winnovative/next-client
```

## Sample2.php: Set the Address of the Service

```php
use Winnovative\Next\Client\ServiceConnection;

ServiceConnection::setDefault(
    new ServiceConnection('http://127.0.0.1:8460'));
```

## Sample3.php: Convert HTML to PDF

```php
use Winnovative\Next\Client\HtmlToPdfConverter;
use Winnovative\Next\Client\PdfPageSize;

$converter = new HtmlToPdfConverter();
$options = $converter->pdfDocumentOptions;
$options->pdfPageSize = PdfPageSize::a4();
$options->pdfHtmlFooter->html = 'Page {page_number} of {total_pages}';

// a web page, by URL
$converter->convertUrlToFile('https://www.winnovative-software.com', 'page.pdf');

// an HTML string, with the base URL of its images and CSS
$pdf = $converter->convertHtml(
    '<h1>Hello World</h1>', 'https://www.winnovative-software.com');
```

## Sample4.php: Convert a Page That Lives on Your Computer

```php
$converter = new HtmlToPdfConverter();
$converter->sendLocalResources = true;
$converter->convertUrlToFile('/home/user/site/index.html', 'site.pdf');
```

## Sample5.php: Convert Word, Excel, RTF and Markdown to PDF

```php
$converter = new WordToPdfConverter();
$converter->convertFileToPdfFile('contract.docx', 'contract.pdf');
```

## Sample6.php: Convert HTML to Markdown

```php
$converter = new HtmlToMarkdownConverter();
$markdown = $converter->convertUrl('https://www.winnovative-software.com');
```

## Sample7.php: Create a PDF Document

```php
$document = new PdfDocument();
$font = PdfFontManager::createStandardFont(
    PdfStandardFont::Helvetica, 14);
$document->addText(
    new PdfTextElement('Created from PHP', $font));
$document->saveToFile('created.pdf');
```

## Sample8.php: Merge PDF Documents

```php
$merge = new PdfMerge();
$merge->addPdfFromFile('page.pdf');
$merge->addPdfFromFile('contract.pdf');
$merge->saveToFile('merged.pdf');
```

## Sample9.php: Extract Text and Markdown from a PDF

```php
$pdf = file_get_contents('merged.pdf');
$text = (new PdfToTextConverter())->convertToText($pdf);
$markdown = (new PdfToMarkdownConverter())->convertToMarkdown($pdf);
```

## Sample10.php: Tag a PDF for Accessibility

```php
$tagger = PdfTagger::fromFile('report.pdf');
$tagger->language = 'en-US';
$tagger->autoTag();
$tagger->saveToFile('report-tagged.pdf');
```

## Sample11.php: Optimize, Archive and Inspect PDF Documents

```php
$optimizer = new PdfOptimizer();
$optimizer->optimizeFileToFile('merged.pdf', 'merged-small.pdf');
echo $optimizer->getResult()->optimizedSize;
```

## Sample12.php: Documents and Files

```php
ServiceConnection::setDefault(
    new ServiceConnection($address, $apiKey, 600, true));
```

## Sample13.php: Handle the Errors

```php
try {
    $text = (new PdfToTextConverter())->convertToText($pdf);
} catch (WinnovativeNextSourcePdfException $error) {
    // the document is not a PDF or it cannot be opened
    throw $error;
} catch (WinnovativeNextClientException $error) {
    echo $error->getErrorCode(), ' ', $error->getHttpStatus(), ' ',
        $error->getDetail(), ' ', $error->getRequestId();
}
```
