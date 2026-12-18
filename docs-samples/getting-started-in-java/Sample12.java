PdfOptimizer optimizer = new PdfOptimizer();
optimizer.optimizeToFile("merged.pdf", "merged-small.pdf");
System.out.println(optimizer.getResult().getOptimizedSize());
