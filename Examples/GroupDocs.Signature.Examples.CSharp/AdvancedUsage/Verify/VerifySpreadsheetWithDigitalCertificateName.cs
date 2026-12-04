using System;
using System.IO;

namespace GroupDocs.Signature.Examples.CSharp.AdvancedUsage
{
    using GroupDocs.Signature;
    using GroupDocs.Signature.Domain;
    using GroupDocs.Signature.Options;

    public class VerifySpreadsheetWithDigitalCertificateName
    {
        /// <summary>
        /// Verify spreadsheet digital signature by certificate subject and issuer name
        /// </summary>
        public static void Run()
        {
            Console.WriteLine("\n--------------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("[Example Advanced Usage] # VerifySpreadsheetWithDigitalCertificateName : Verify spreadsheet digital signature by certificate name\n");

            // The path to the documents directory.
            string filePath = Constants.SAMPLE_SPREADSHEET;
            string fileName = Path.GetFileName(filePath);
            string signedFilePath = Path.Combine(Constants.OutputPath, "VerifySpreadsheetWithDigitalCertificateName", fileName);

            // Sign the spreadsheet with a certificate first
            using (Signature signature = new Signature(filePath))
            {
                signature.Sign(signedFilePath, new DigitalSignOptions(Constants.CertificatePfx) { Password = "1234567890" });
            }

            // Checking SubjectName and IssuerName for spreadsheets
            using (Signature signature = new Signature(signedFilePath))
            {
                VerificationResult right = signature.Verify(new DigitalVerifyOptions { SubjectName = "ProfJamesMoriarty" });
                Console.WriteLine($"Signed by ProfJamesMoriarty: {right.IsValid}");

                VerificationResult wrong = signature.Verify(new DigitalVerifyOptions { SubjectName = "John Smith" });
                Console.WriteLine($"Signed by John Smith: {wrong.IsValid}");
            }
        }
    }
}
