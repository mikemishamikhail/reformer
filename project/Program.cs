using System;
using System.IO;
using System.Xml;
using System.Xml.Xsl;
using System.Xml.Linq;
using System.Linq;
using System.Globalization;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string xsltPath = @"C:\Users\MTochilkin\Desktop\reformer\XSLTFile1.xslt";
            string outputPath = @"C:\Users\MTochilkin\Desktop\reformer\result\Employees.xml";
            string inputPath = "";
            string data1Path = @"C:\Users\MTochilkin\Desktop\reformer\source\Data1.xml";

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

            XDocument doc = XDocument.Load(outputPath);

            var employees = doc.Descendants("Employee");

            foreach (var employee in employees)
            {
                double totalSalary = employee.Elements("salary")
                    .Select(s => (string)s.Attribute("amount") ?? "")
                    .Select(val => val?.Replace(",", ".").Trim())
                    .Select(val => double.TryParse(val, NumberStyles.Any, CultureInfo.InvariantCulture, out double res) ? res : 0)
                    .Sum();

                employee.SetAttributeValue("totalSalary", totalSalary.ToString(CultureInfo.InvariantCulture));
            }

            doc.Save(outputPath);

            XDocument inputDoc = XDocument.Load(data1Path);
            XElement rootPay = inputDoc.Element("Pay");

            if (rootPay != null)
            {
                double totalPayAmount = rootPay.Descendants("item")
                    .Select(i => (string?)i.Attribute("amount") ?? "")
                    .Select(val => val.Replace(",", ".").Trim())
                    .Select(val => double.TryParse(val, NumberStyles.Any, CultureInfo.InvariantCulture, out double res) ? res : 0)
                    .Sum();

                rootPay.SetAttributeValue("totalAmount", totalPayAmount.ToString(CultureInfo.InvariantCulture));

                inputDoc.Save(data1Path);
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