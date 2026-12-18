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
