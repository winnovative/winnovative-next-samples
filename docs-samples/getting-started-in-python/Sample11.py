optimizer = PdfOptimizer()
optimizer.optimize_to_file("merged.pdf", "merged-small.pdf")
print(optimizer.result.original_size, optimizer.result.optimized_size)
