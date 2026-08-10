using System;
using System.IO;
using System.Xml;
using System.Xml.Xsl;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string xsltPath = @"C:\Users\MTochilkin\Desktop\reformer\XSLTFile1.xslt";
            string outputPath = @"C:\Users\MTochilkin\Desktop\reformer\result\Employees.xml";
            string inputPath = "";

            if (File.Exists(@"C:\Users\MTochilkin\Desktop\reformer\source\Data1.xml"))
            {
                inputPath = @"C:\Users\MTochilkin\Desktop\reformer\source\Data1.xml";
            }
            else if (File.Exists(@"C:\Users\MTochilkin\Desktop\reformer\source\Data2.xml"))
            {
                inputPath = @"C:\Users\MTochilkin\Desktop\reformer\source\Data2.xml";
            }
            else
            {
                Console.WriteLine("files not exist");
                return;
            }

            XslCompiledTransform xsltProcessor = new XslCompiledTransform();

            XmlWriterSettings writerSettings = new XmlWriterSettings
            {
                Indent = true,
                Encoding = System.Text.Encoding.UTF8
            };

            xsltProcessor.Load(xsltPath);

            using (XmlWriter writer = XmlWriter.Create(outputPath, writerSettings))
            {
                xsltProcessor.Transform(inputPath, writer);
            }
        }
        catch (XsltException ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"syntax error (lone {ex.LineNumber}, position {ex.LinePosition}): {ex.Message}");
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}