PdfOptimizer pdfOptimizer = new PdfOptimizer();

// Also remove the page thumbnails and the private data of the applications that made the document
pdfOptimizer.RemovePrivateData = true;

byte[] optimizedPdf = pdfOptimizer.Optimize(inputPdfBytes, null);

PdfOptimizationResult result = pdfOptimizer.Result;
Console.WriteLine("{0} bytes reduced to {1} bytes", result.OriginalSize, result.OptimizedSize);
