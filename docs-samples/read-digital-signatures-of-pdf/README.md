# Read the Digital Signatures of Existing PDF

The `PdfEditor` class reads the digital signatures and the document time stamps of an existing PDF document and tells for each of them whether the content it covers is still the content that was signed. Each signature is described by a `PdfSignatureDetails` object with the signer, the certificate, the signing time, the reason and the location.

Source topic: https://www.winnovative-software.com/help/winnovative-pdf-next-dotnet/html/read-digital-signatures-of-pdf.htm

| File | Section | Lines |
| --- | --- | --- |
| `Sample1.cs` | What Is Verified and What Is Not | 15 |
| `Sample2.cs` | Code Sample - Read the Digital Signatures of a PDF | 59 |

## Sample1.cs: What Is Verified and What Is Not

```csharp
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
```

## Sample2.cs: Code Sample - Read the Digital Signatures of a PDF

```csharp
using System;
using System.Security.Cryptography.X509Certificates;

// Use Winnovative Namespace
using Winnovative.Pdf.Next;

namespace PdfSignaturesSample
{
    public static class Program
    {
        public static void Main()
        {
            // Set the license key received after purchase to use the library in licensed mode; leave it commented for demo mode
            // Licensing.LicenseKey = "your-license-key";

            using PdfEditor pdfEditor = new PdfEditor("Signed_Contract.pdf", null);

            PdfSignatureDetails[] signatures = pdfEditor.GetSignatures();
            if (signatures.Length == 0)
            {
                Console.WriteLine("The document is not signed");
                return;
            }

            foreach (PdfSignatureDetails signature in signatures)
            {
                Console.WriteLine("Field: " + signature.FieldName);

                if (signature.IsDocumentTimestamp)
                {
                    Console.WriteLine("  Document time stamp at {0} UTC", signature.TimestampTime);
                }
                else
                {
                    Console.WriteLine("  Signer: " + signature.SignerName);
                    Console.WriteLine("  Issuer: " + signature.CertificateIssuer);
                    Console.WriteLine("  Signing time: {0}", signature.SigningTime);
                    Console.WriteLine("  Time stamp: {0}", signature.TimestampTime);
                    Console.WriteLine("  Reason: " + signature.Reason);
                    Console.WriteLine("  Location: " + signature.Location);
                }

                // The signed content was not changed and the signature matches the key of its certificate
                Console.WriteLine("  Intact: " + signature.IsIntact);

                // False when content was added after this signature, for example a later signature
                Console.WriteLine("  Covers the whole document: " + signature.CoversWholeDocument);

                // The trust, the validity and the revocation of the certificate are checked by the application
                byte[] certificateBytes = signature.GetCertificate();
                if (certificateBytes != null)
                {
                    X509Certificate2 certificate = new X509Certificate2(certificateBytes);
                    Console.WriteLine("  Certificate valid from {0} to {1}", certificate.NotBefore, certificate.NotAfter);
                }
            }
        }
    }
}
```
