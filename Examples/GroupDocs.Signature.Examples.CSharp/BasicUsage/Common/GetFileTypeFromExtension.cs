using System;
using System.IO;
using System.Linq;

namespace GroupDocs.Signature.Examples.CSharp.BasicUsage
{
    using GroupDocs.Signature;
    using GroupDocs.Signature.Domain;
    using GroupDocs.Signature.Options;

    public class GetFileTypeFromExtension
    {
        /// <summary>
        /// Get the file type for a file extension
        /// </summary>
        public static void Run()
        {
            Console.WriteLine("\n--------------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("[Example Basic Usage] # GetFileTypeFromExtension : Get the file type for a file extension\n");

            // Getting the file type for XLTX (Excel Open XML Template)
            // and the CorelDRAW formats CDR and CMX, and checking that they are supported.
            foreach (string extension in new[] { ".xltx", ".cdr", ".cmx", ".pdf" })
            {
                FileType fileType = FileType.FromExtension(extension);
                bool supported = FileType.GetSupportedFileTypes().Contains(fileType);
                Console.WriteLine($"{extension}: {fileType.FileFormat} ({fileType.Extension}), supported: {supported}");
            }
        }
    }
}
