using System;
using System.IO;

namespace GroupDocs.Signature.Examples.CSharp.AdvancedUsage
{
    using GroupDocs.Signature;
    using GroupDocs.Signature.Domain;
    using GroupDocs.Signature.Options;

    public class SaveDigitallySignedPdfWithPassword
    {
        /// <summary>
        /// Sign PDF document with a digital signature and protect it with passwords
        /// </summary>
        public static void Run()
        {
            Console.WriteLine("\n--------------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("[Example Advanced Usage] # SaveDigitallySignedPdfWithPassword : Sign PDF digitally and protect it with passwords\n");

            // The path to the documents directory.
            string filePath = Constants.SAMPLE_PDF;
            string fileName = Path.GetFileName(filePath);
            string outputFilePath = Path.Combine(Constants.OutputPath, "SaveDigitallySignedPdfWithPassword", fileName);

            using (Signature signature = new Signature(filePath))
            {
                DigitalSignOptions signOptions = new DigitalSignOptions(Constants.CertificatePfx) { Password = "1234567890" };

                // Protecting a digitally signed PDF with both passwords
                PdfSaveOptions saveOptions = new PdfSaveOptions
                {
                    // the password to open the document
                    Password = "1234567890",
                    UseOriginalPassword = false,
                    // the password that protects the permissions; when it is not set,
                    // a random one is used, so nobody can change the permissions
                    PermissionsPassword = "0987654321"
                };
                SignResult result = signature.Sign(outputFilePath, signOptions, saveOptions);
                Console.WriteLine($"\nSource document signed successfully with {result.Succeeded.Count} signature(s).\nFile saved at {outputFilePath}.");
            }

            // Open the protected document with its password and check the signature
            LoadOptions loadOptions = new LoadOptions { Password = "1234567890" };
            using (Signature signature = new Signature(outputFilePath, loadOptions))
            {
                foreach (DigitalSignature digital in signature.Search<DigitalSignature>(SignatureType.Digital))
                {
                    Console.WriteLine($"Found digital signature, valid: {digital.IsValid}");
                }
            }
        }
    }
}
