/****************************************************************************
 *
 * File:            Program.cs
 *
 * Usage:           PdfToolsBarcodes <inputPath> <outputPath> <barcodesPath>
 *                  
 * Title:           Extract barcodes from a PDF
 *                  
 * Description:     Detect barcodes in a PDF document and write them as XML.
 *                  The processed PDF is written to the output path; the
 *                  recognized barcodes (value, type, page, and bounding box)
 *                  are written to a separate XML file.
 *                  
 * Author:          PDF Tools AG
 *
 * Copyright:       Copyright (C) 2026 PDF Tools AG, Switzerland
 *                  Permission to use, copy, modify, and distribute this
 *                  software and its documentation for any purpose and without
 *                  fee is hereby granted, provided that the above copyright
 *                  notice appear in all copies and that both that copyright
 *                  notice and this permission notice appear in supporting
 *                  documentation. This software is provided "as is" without
 *                  express or implied warranty.
 *
 ***************************************************************************/

using System;
using System.IO;
using PdfTools;
using PdfTools.Pdf;
using PdfTools.Ocr;

namespace PdfToolsBarcodes
{
    class Program
    {
        static void Usage()
        {
            Console.WriteLine("Usage: PdfToolsBarcodes <inputPath> <outputPath> <barcodesPath>");
        }

        static void Main(string[] args)
        {
            // Check command line parameters
            if (args.Length < 3 || args.Length > 3)
            {
                Usage();
                return;
            }

            try
            {
                // By default, a test license key is active. In this case, a watermark is added to the output. 
                // If you have a license key, please uncomment the following call and set the license key.
                // Sdk.Initialize("<-- insert license key -->");

                Barcodes(args[0], args[1], args[2]);
                Console.WriteLine("Execution successful.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private static void Barcodes(string inPath, string outPath, string barcodesPath)
        {
            // Create the barcode reader OCR engine
            using var engine = Engine.Create("barcodes");

            // Open input document
            using var inStr = File.OpenRead(inPath);
            using var inDoc = Document.Open(inStr);

            // Configure OCR options for barcode extraction
            var options = new OcrOptions();

            // Configure barcode handling: extract detected barcodes as XML
            using var barcodesStr = File.Create(barcodesPath);
            options.BarcodeOptions.Mode = BarcodeHandling.Extract;
            options.BarcodeOptions.XmlOutputStream = barcodesStr;

            // Configure page OCR: process all non-empty pages so the barcode engine runs on each
            options.PageOptions.Mode = PageProcessingMode.All;

            // Create the OCR processor and add a warning handler
            var processor = new Processor();
            processor.Warning += (s, e) =>
            {
                Console.WriteLine("- {0}: {1} ({2}{3})",
                    e.Category, e.Message, e.Context, e.PageNo > 0 ? " page " + e.PageNo : "");
            };

            // Create stream for output PDF
            using var outStr = File.Create(outPath);

            // Process the document: detect barcodes and write them to barcodesPath as XML
            using var outDoc = processor.Process(inDoc, engine, outStr, options);
        }
    }
}
