try {
    $text = (new PdfToTextConverter())->convertToText($pdf);
} catch (WinnovativeNextSourcePdfException $error) {
    // the document is not a PDF or it cannot be opened
    throw $error;
} catch (WinnovativeNextClientException $error) {
    echo $error->getErrorCode(), ' ', $error->getHttpStatus(), ' ',
        $error->getDetail(), ' ', $error->getRequestId();
}
