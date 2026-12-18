converter := winnovativenext.NewHtmlToPdfConverter()
converter.SendLocalResources = true
err := converter.ConvertUrlToFile("/home/user/site/index.html", "site.pdf")
