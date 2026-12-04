using System;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using HashAlgorithm = GroupDocs.Signature.Domain.HashAlgorithm;

namespace GroupDocs.Signature.Examples.CSharp.AdvancedUsage
{
    using GroupDocs.Signature;
    using GroupDocs.Signature.Domain;
    using GroupDocs.Signature.Options;

    public class SignPdfWithCustomHashPublicCertificate
    {
        /// <summary>
        /// Sign PDF document with a certificate file without a private key and an external signer
        /// </summary>
        public static void Run()
        {
            Console.WriteLine("\n--------------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("[Example Advanced Usage] # SignPdfWithCustomHashPublicCertificate : Sign PDF with a public certificate and CustomSignHash\n");

            // The path to the documents directory.
            string filePath = Constants.SAMPLE_PDF;
            string fileName = Path.GetFileName(filePath);
            string outputFolder = Path.Combine(Constants.OutputPath, "SignPdfWithCustomHashPublicCertificate");
            string outputFilePath = Path.Combine(outputFolder, fileName);

            // In a real application the private key stays in an HSM or a key vault, and only the public
            // certificate (.cer) is on disk. Here the public part is exported from the sample PFX.
            Directory.CreateDirectory(outputFolder);
            string publicCertificatePath = Path.Combine(outputFolder, "public.cer");
            using (X509Certificate2 certificate = new X509Certificate2(Constants.CertificatePfx, "1234567890"))
            {
                File.WriteAllBytes(publicCertificatePath, certificate.Export(X509ContentType.Cert));
            }

            using (Signature signature = new Signature(filePath))
            {
                // Signing a PDF with a certificate without a private key:
                // CustomSignHash signs the hash with the key kept outside.
                DigitalSignOptions options = new DigitalSignOptions(publicCertificatePath)
                {
                    CustomSignHash = new ExternalSigner()
                };
                SignResult result = signature.Sign(outputFilePath, options);
                Console.WriteLine($"\nSource document signed successfully with {result.Succeeded.Count} signature(s).\nFile saved at {outputFilePath}.");
            }
        }

        /// <summary>
        /// Stands for an HSM or a key vault: signs the hash with the private key of the sample PFX.
        /// </summary>
        private class ExternalSigner : ICustomSignHash
        {
            public byte[] CustomSignHash(byte[] signableHash, HashAlgorithm hashAlgorithm, SignatureContext signatureContext)
            {
                using (X509Certificate2 certificate = new X509Certificate2(Constants.CertificatePfx, "1234567890"))
                using (RSA rsa = certificate.GetRSAPrivateKey())
                {
                    HashAlgorithmName name;
                    switch (signableHash.Length)
                    {
                        case 48: name = HashAlgorithmName.SHA384; break;
                        case 64: name = HashAlgorithmName.SHA512; break;
                        default: name = HashAlgorithmName.SHA256; break;
                    }
                    return rsa.SignHash(signableHash, name, RSASignaturePadding.Pkcs1);
                }
            }
        }
    }
}
