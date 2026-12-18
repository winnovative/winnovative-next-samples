ctx, cancel := context.WithTimeout(context.Background(), 30*time.Second)
defer cancel()

converter := winnovativenext.NewHtmlToPdfConverter()
pdf, err := converter.ConvertHtmlContext(ctx, "<h1>Hello World</h1>", "")
