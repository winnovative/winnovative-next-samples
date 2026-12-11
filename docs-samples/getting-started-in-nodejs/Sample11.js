try {
    const text = await new PdfToTextConverter().convertToText(pdf);
} catch (error) {
    if (error instanceof WinnovativeNextSourcePdfError) {
        // the document is not a PDF or it cannot be opened
    } else if (error instanceof WinnovativeNextClientError) {
        console.error(error.code, error.httpStatus, error.detail, error.requestId);
    } else {
        throw error;
    }
}
