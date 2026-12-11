try {
    String text = new PdfToTextConverter().convertToText(pdf);
} catch (WinnovativeNextSourcePdfException e) {
    // the document is not a PDF or it cannot be opened
} catch (WinnovativeNextClientException e) {
    System.err.println(e.getCode() + " " + e.getHttpStatus()
        + " " + e.getDetail() + " " + e.getRequestId());
}
