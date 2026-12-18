const optimizer = new PdfOptimizer();
await optimizer.optimizeToFile("merged.pdf", "merged-small.pdf");
console.log(optimizer.result.originalSize, optimizer.result.optimizedSize);
