using System;
using System.IO;

namespace GroupDocs.Signature.Examples.CSharp.AdvancedUsage
{
    using GroupDocs.Signature;
    using GroupDocs.Signature.Domain;
    using GroupDocs.Signature.Options;

    public class SignWithJapanPostBarcode
    {
        /// <summary>
        /// Sign document with a JapanPost barcode
        /// </summary>
        public static void Run()
        {
            Console.WriteLine("\n--------------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("[Example Advanced Usage] # SignWithJapanPostBarcode : Sign document with JapanPost barcode\n");

            // The path to the documents directory.
            string filePath = Constants.SAMPLE_PDF;
            string fileName = Path.GetFileName(filePath);
            string outputFilePath = Path.Combine(Constants.OutputPath, "SignWithJapanPostBarcode", fileName);

            using (Signature signature = new Signature(filePath))
            {
                // Signing with a JapanPost postal barcode. The text has at least 7 characters:
                // the postal code, then the address numbers.
                BarcodeSignOptions options = new BarcodeSignOptions("15400233-16-4-205", BarcodeTypes.JapanPost)
                {
                    Left = 100,
                    Top = 100
                };
                SignResult result = signature.Sign(outputFilePath, options);
                Console.WriteLine($"\nSource document signed successfully with {result.Succeeded.Count} signature(s).\nFile saved at {outputFilePath}.");
            }

            using (Signature signature = new Signature(outputFilePath))
            {
                foreach (BarcodeSignature barcode in signature.Search<BarcodeSignature>(SignatureType.Barcode))
                {
                    Console.WriteLine($"Found {barcode.EncodeType.TypeName} barcode on page {barcode.PageNumber} with text '{barcode.Text}'");
                }
            }
        }
    }
}
