using System;
using System.IO;

namespace GroupDocs.Signature.Examples.CSharp.AdvancedUsage
{
    using GroupDocs.Signature;
    using GroupDocs.Signature.Domain;
    using GroupDocs.Signature.Options;

    public class UpdatePdfStampSignature
    {
        /// <summary>
        /// Resize a text signature in a PDF document with Update
        /// </summary>
        public static void Run()
        {
            Console.WriteLine("\n--------------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("[Example Advanced Usage] # UpdatePdfStampSignature : Resize a PDF text signature with Update\n");

            // The path to the documents directory.
            string filePath = Constants.SAMPLE_PDF;
            string fileName = Path.GetFileName(filePath);
            string outputFilePath = Path.Combine(Constants.OutputPath, "UpdatePdfStampSignature", fileName);

            // Sign the document with a text signature first. Update changes this signed file.
            using (Signature signature = new Signature(filePath))
            {
                signature.Sign(outputFilePath, new TextSignOptions("John Smith") { Left = 100, Top = 100, Width = 200, Height = 50 });
            }

            using (Signature signature = new Signature(outputFilePath))
            {
                foreach (TextSignature textSignature in signature.Search<TextSignature>(SignatureType.Text))
                {
                    // Resizing the PDF signature; Update applies the new size to text, image, barcode and QR code signatures.
                    textSignature.Width += 100;
                    textSignature.Height += 20;
                    bool resized = signature.Update(textSignature);
                    Console.WriteLine($"Signature resized to {textSignature.Width}x{textSignature.Height}: {resized}");

                    // The text of a PDF text signature cannot be changed: Update returns false.
                    // Delete the signature and sign again with the new text instead.
                    textSignature.Text = "Tom Sawyer";
                    bool textChanged = signature.Update(textSignature);
                    Console.WriteLine($"Text changed: {textChanged}");
                }
            }
        }
    }
}
