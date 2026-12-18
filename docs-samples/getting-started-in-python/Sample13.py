try:
    text = PdfToTextConverter().convert_to_text(pdf)
except WinnovativeNextSourcePdfError:
    # the document is not a PDF or it cannot be opened
    raise
except WinnovativeNextClientError as error:
    print(error.code, error.http_status, error.detail, error.request_id)
