using System;
using System.IO;

namespace GroupDocs.Signature.Examples.CSharp.AdvancedUsage
{
    using GroupDocs.Signature;
    using GroupDocs.Signature.Domain;
    using GroupDocs.Signature.Options;

    public class VerifyPdfWithFailedList
    {
        /// <summary>
        /// Verify PDF document and list the signatures that did not match
        /// </summary>
        public static void Run()
        {
            Console.WriteLine("\n--------------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("[Example Advanced Usage] # VerifyPdfWithFailedList : Verify PDF document and list signatures that did not match\n");

            // The path to the documents directory.
            string filePath = Constants.SAMPLE_PDF;
            string fileName = Path.GetFileName(filePath);
            string signedFilePath = Path.Combine(Constants.OutputPath, "VerifyPdfWithFailedList", fileName);

            // Sign the document with a text signature first
            using (Signature signature = new Signature(filePath))
            {
                signature.Sign(signedFilePath, new TextSignOptions("John Smith") { Left = 100, Top = 100 });
            }

            using (Signature signature = new Signature(signedFilePath))
            {
                // Listing the PDF signatures that were checked and did not match
                // (VerificationResult.Failed), with their page and position.
                VerificationResult result = signature.Verify(new TextVerifyOptions("Tom Sawyer"));
                Console.WriteLine($"Document {fileName} is valid: {result.IsValid}");
                foreach (BaseSignature failed in result.Failed)
                {
                    Console.WriteLine($"  Did not match: {failed.SignatureType} signature on page {failed.PageNumber} at {failed.Left},{failed.Top}");
                }
            }
        }
    }
}
