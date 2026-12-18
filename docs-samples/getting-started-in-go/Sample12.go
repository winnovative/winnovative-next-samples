optimizer := winnovativenext.NewPdfOptimizer()
err := optimizer.OptimizeFileToFile("merged.pdf", "merged-small.pdf", "")
fmt.Println(optimizer.Result().OriginalSize, optimizer.Result().OptimizedSize)
