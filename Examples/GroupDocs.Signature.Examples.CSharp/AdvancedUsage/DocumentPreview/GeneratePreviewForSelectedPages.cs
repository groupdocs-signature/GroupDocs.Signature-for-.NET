using System;
using System.IO;

namespace GroupDocs.Signature.Examples.CSharp.AdvancedUsage
{
    using GroupDocs.Signature;
    using GroupDocs.Signature.Domain;
    using GroupDocs.Signature.Options;

    public class GeneratePreviewForSelectedPages
    {
        /// <summary>
        /// Generate preview images of selected document pages with a set image size
        /// </summary>
        public static void Run()
        {
            Console.WriteLine("\n--------------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("[Example Advanced Usage] # GeneratePreviewForSelectedPages : Generate preview of selected pages with a set image size\n");

            // The path to the documents directory.
            string filePath = Constants.SAMPLE_WORDPROCESSING;

            using (Signature signature = new Signature(filePath))
            {
                PreviewOptions previewOptions = new PreviewOptions(CreatePageStream, ReleasePageStream)
                {
                    PreviewFormat = PreviewOptions.PreviewFormats.PNG,
                    // Preview the first page; page numbers start at 1.
                    // A page number below 1 throws ArgumentException.
                    PageNumbers = new int[] { 1 },
                    // Set the image width; Width and Height work for every document format.
                    // With Width only, the height follows the page proportions.
                    Width = 400
                };
                signature.GeneratePreview(previewOptions);
            }
        }

        private static Stream CreatePageStream(PreviewPageData pageData)
        {
            string imageFilePath = GetImagePath(pageData);
            Directory.CreateDirectory(Path.GetDirectoryName(imageFilePath));
            return new FileStream(imageFilePath, FileMode.Create);
        }

        private static void ReleasePageStream(PreviewPageData pageData, Stream pageStream)
        {
            pageStream.Dispose();
            Console.WriteLine($"Page {pageData.PageNumber} preview is ready: {GetImagePath(pageData)}");
        }

        private static string GetImagePath(PreviewPageData pageData)
        {
            return Path.Combine(Constants.OutputPath, "GeneratePreviewForSelectedPages",
                $"{pageData.FileName}-page-{pageData.PageNumber}.{pageData.PreviewFormat.ToString().ToLower()}");
        }
    }
}
