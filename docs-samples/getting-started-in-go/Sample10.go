pdf, err := os.ReadFile("merged.pdf")
text, err := winnovativenext.NewPdfToTextConverter().ConvertToText(pdf)
markdown, err := winnovativenext.NewPdfToMarkdownConverter().ConvertToMarkdown(pdf)
