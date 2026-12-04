using System;
using System.IO;

namespace GroupDocs.Signature.Examples.CSharp.AdvancedUsage
{
    using GroupDocs.Signature;
    using GroupDocs.Signature.Domain;
    using GroupDocs.Signature.Options;

    public class SignWithDigitalWithoutCertificate
    {
        /// <summary>
        /// Try to sign PDF document with digital options that have no certificate
        /// </summary>
        public static void Run()
        {
            Console.WriteLine("\n--------------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("[Example Advanced Usage] # SignWithDigitalWithoutCertificate : Sign PDF with digital options without a certificate\n");

            // The path to the documents directory.
            string filePath = Constants.SAMPLE_PDF;
            string fileName = Path.GetFileName(filePath);
            string outputFilePath = Path.Combine(Constants.OutputPath, "SignWithDigitalWithoutCertificate", fileName);

            using (Signature signature = new Signature(filePath))
            {
                // No certificate file, stream or DigitalSignature.Certificate is set
                DigitalSignOptions options = new DigitalSignOptions();
                try
                {
                    signature.Sign(outputFilePath, options);
                }
                catch (GroupDocsSignatureException ex)
                {
                    // Checking the error for a PDF signed without a certificate
                    // ("Digital Signature requires Certificate"), thrown before the document is processed.
                    Helper.WriteError("The document was not signed: " + ex.Message);
                }
            }
        }
    }
}
