using PdfEditor pdfEditor = new PdfEditor(inputPdfBytes, null);

foreach (PdfSignatureDetails signature in pdfEditor.GetSignatures())
{
    string kind = signature.IsDocumentTimestamp ? "Time stamp" : "Signature of " + signature.SignerName;
    Console.WriteLine("{0}: intact {1}, covers the whole document {2}", kind, signature.IsIntact, signature.CoversWholeDocument);

    // The certificate is not verified by the library: check its chain and its revocation in your application
    byte[] certificateBytes = signature.GetCertificate();
    if (certificateBytes != null)
    {
        X509Certificate2 certificate = new X509Certificate2(certificateBytes);
        Console.WriteLine("Certificate valid until {0}", certificate.NotAfter);
    }
}
