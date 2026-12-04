using System;
using System.IO;
using System.Linq;

namespace GroupDocs.Signature.Examples.CSharp.AdvancedUsage
{
    using GroupDocs.Signature;
    using GroupDocs.Signature.Domain;
    using GroupDocs.Signature.Options;

    public class SignImageWithMetadataResultAnalysis
    {
        /// <summary>
        /// Sign image with metadata signatures and check which of them were written
        /// </summary>
        public static void Run()
        {
            Console.WriteLine("\n--------------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("[Example Advanced Usage] # SignImageWithMetadataResultAnalysis : Sign image with metadata and check SignResult.Failed\n");

            // The path to the documents directory.
            string filePath = Constants.SAMPLE_IMAGE;

            MetadataSignOptions options = new MetadataSignOptions();
            options
                .Add(new ImageMetadataSignature(41996, "Mr.Scherlock Holmes"))
                .Add(new ImageMetadataSignature(41997, DateTime.Now));

            // Checking SignResult.Failed for BMP output: BMP and GIF files cannot hold metadata signatures,
            // so they are listed in SignResult.Failed, and the image is saved without them.
            string bmpOutput = Path.Combine(Constants.OutputPath, "SignImageWithMetadataResultAnalysis", "signed.bmp");
            using (Signature signature = new Signature(filePath))
            {
                ImageSaveOptions saveOptions = new ImageSaveOptions { FileFormat = ImageSaveFileFormat.Bmp };
                SignResult result = signature.Sign(bmpOutput, options, saveOptions);
                Console.WriteLine($"BMP output: {result.Succeeded.Count} signature(s) written, {result.Failed.Count} failed.");
                foreach (ImageMetadataSignature failed in result.Failed.OfType<ImageMetadataSignature>())
                {
                    Console.WriteLine($"  Not written: metadata signature {failed.Id} with value '{failed.Value}'");
                }
            }

            // JPEG and TIFF output keep metadata signatures
            string jpegOutput = Path.Combine(Constants.OutputPath, "SignImageWithMetadataResultAnalysis", "signed.jpg");
            using (Signature signature = new Signature(filePath))
            {
                ImageSaveOptions saveOptions = new ImageSaveOptions { FileFormat = ImageSaveFileFormat.Jpg };
                SignResult result = signature.Sign(jpegOutput, options, saveOptions);
                Console.WriteLine($"JPEG output: {result.Succeeded.Count} signature(s) written, {result.Failed.Count} failed.\nFile saved at {jpegOutput}.");
            }
        }
    }
}
