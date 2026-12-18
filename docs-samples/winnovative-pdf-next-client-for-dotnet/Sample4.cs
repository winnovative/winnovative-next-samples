var optimizer = new PdfOptimizer();
optimizer.OptimizeToFile("Merged.pdf", "Merged_Small.pdf", null);
Console.WriteLine($"{optimizer.Result.OriginalSize} bytes reduced to {optimizer.Result.OptimizedSize} bytes");
