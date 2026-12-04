using System;
using System.IO;
using System.Linq;

namespace GroupDocs.Signature.Examples.CSharp.BasicUsage
{
    using GroupDocs.Signature;
    using GroupDocs.Signature.Domain;
    using GroupDocs.Signature.Options;

    public class ListBarcodeAndQrCodeTypes
    {
        /// <summary>
        /// List barcode and QR code types with their names and indexes
        /// </summary>
        public static void Run()
        {
            Console.WriteLine("\n--------------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("[Example Basic Usage] # ListBarcodeAndQrCodeTypes : List barcode and QR code types\n");

            // Listing every type with its TypeName and TypeIndex;
            // store a type by its name to find it again.
            Console.WriteLine($"QR code types: {QrCodeTypes.AllTypes.Count()}");
            foreach (QrCodeType type in QrCodeTypes.AllTypes)
            {
                Console.WriteLine($"  {type.TypeIndex,2}: {type.TypeName}");
            }

            // Parse returns the type for its name, for example RectMicroQR
            QrCodeType rectMicroQr = QrCodeTypes.Parse("RectMicroQR");
            Console.WriteLine($"QrCodeTypes.Parse(\"RectMicroQR\") returns {rectMicroQr.TypeName}, index {rectMicroQr.TypeIndex}");

            Console.WriteLine($"Barcode types: {BarcodeTypes.AllTypes.Count()}");
            foreach (BarcodeType type in BarcodeTypes.AllTypes)
            {
                Console.WriteLine($"  {type.TypeIndex,2}: {type.TypeName}");
            }
        }
    }
}
