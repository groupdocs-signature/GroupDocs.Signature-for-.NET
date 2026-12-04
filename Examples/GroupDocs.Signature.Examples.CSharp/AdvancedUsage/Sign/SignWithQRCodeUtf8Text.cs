using System;
using System.IO;

namespace GroupDocs.Signature.Examples.CSharp.AdvancedUsage
{
    using GroupDocs.Signature;
    using GroupDocs.Signature.Domain;
    using GroupDocs.Signature.Options;

    public class SignWithQRCodeUtf8Text
    {
        /// <summary>
        /// Sign document with a QR code whose text has non-Latin characters, encoded as UTF-8
        /// </summary>
        public static void Run()
        {
            Console.WriteLine("\n--------------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("[Example Advanced Usage] # SignWithQRCodeUtf8Text : Sign document with QR code text encoded as UTF-8\n");

            // The path to the documents directory.
            string filePath = Constants.SAMPLE_PDF;
            string fileName = Path.GetFileName(filePath);
            string outputFilePath = Path.Combine(Constants.OutputPath, "SignWithQRCodeUtf8Text", fileName);

            // Cyrillic and Japanese text with symbols: "Ivan N 7, Tokyo"
            string text = "\u0418\u0432\u0430\u043D \u2116 7, \u6771\u4EAC";

            using (Signature signature = new Signature(filePath))
            {
                QrCodeSignOptions options = new QrCodeSignOptions(text, QrCodeTypes.QR)
                {
                    // Writing the QR code text as UTF-8: Utf8 writes text with any non-ASCII character with an ECI header,
                    // so every QR code reader gets the same text back. The default, Auto, uses the most compact encoding.
                    TextEncoding = QrCodeTextEncoding.Utf8,
                    Left = 100,
                    Top = 100,
                    Width = 200,
                    Height = 200
                };
                SignResult result = signature.Sign(outputFilePath, options);
                Console.WriteLine($"\nSource document signed successfully with {result.Succeeded.Count} signature(s).\nFile saved at {outputFilePath}.");
            }

            // Read the QR code back and compare its text
            using (Signature signature = new Signature(outputFilePath))
            {
                foreach (QrCodeSignature qrCode in signature.Search<QrCodeSignature>(SignatureType.QrCode))
                {
                    Console.WriteLine($"Found {qrCode.EncodeType.TypeName} QR code on page {qrCode.PageNumber}; the text is the same: {qrCode.Text == text}");
                }
            }
        }
    }
}
