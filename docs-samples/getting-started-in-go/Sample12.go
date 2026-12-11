text, err := winnovativenext.NewPdfToTextConverter().ConvertToText(pdf)
var serviceError *winnovativenext.ServiceError
switch {
case errors.Is(err, winnovativenext.ErrSourcePdf):
    // the document is not a PDF or it cannot be opened
case errors.As(err, &serviceError):
    fmt.Println(serviceError.Code, serviceError.HTTPStatus,
        serviceError.Detail, serviceError.RequestID)
}
