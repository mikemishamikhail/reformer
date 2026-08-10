using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Xsl;

namespace EmployeeReformerGUI
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    public class MainForm : Form
    {
        private Button btnRun;
        private DataGridView dgvEmployees;
        private DataGridView dgvMonths;
        private Label lblEmployees;
        private Label lblMonths;

        private readonly string xsltPath = @"C:\Users\MTochilkin\Desktop\reformer\XSLTFile1.xslt";
        private readonly string outputPath = @"C:\Users\MTochilkin\Desktop\reformer\result\Employees.xml";
        private readonly string data1Path = @"C:\Users\MTochilkin\Desktop\reformer\source\Data1.xml";
        private readonly string data2Path = @"C:\Users\MTochilkin\Desktop\reformer\source\Data2.xml";

        public MainForm()
        {
            this.Text = "GUI";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            btnRun = new Button
            {
                Text = "Start",
                Location = new Point(250, 20),
                Size = new Size(330, 40),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            btnRun.Click += BtnRun_Click;

            lblEmployees = new Label { Text = "Employees:", Location = new Point(20, 80), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };
            lblMonths = new Label { Text = "Total pay:", Location = new Point(500, 80), AutoSize = true, Font = new Font("Arial", 9, FontStyle.Bold) };

            dgvEmployees = new DataGridView
            {
                Location = new Point(20, 110),
                Size = new Size(350, 420),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true
            };

            dgvMonths = new DataGridView
            {
                Location = new Point(500, 110),
                Size = new Size(350, 420),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true
            };

            this.Controls.Add(btnRun);
            this.Controls.Add(lblEmployees);
            this.Controls.Add(lblMonths);
            this.Controls.Add(dgvEmployees);
            this.Controls.Add(dgvMonths);
        }

        private void BtnRun_Click(object sender, EventArgs e)
        {
            try
            {
                string inputPath = "";
                if (File.Exists(data1Path)) inputPath = data1Path;
                else if (File.Exists(data2Path)) inputPath = data2Path;
                else
                {
                    MessageBox.Show("files not exist", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                XslCompiledTransform xsltProcessor = new XslCompiledTransform();
                XmlWriterSettings writerSettings = new XmlWriterSettings { Indent = true, Encoding = System.Text.Encoding.UTF8 };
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
                        .Select(val => val.Replace(",", ".").Trim())
                        .Select(val => double.TryParse(val, NumberStyles.Any, CultureInfo.InvariantCulture, out double res) ? res : 0)
                        .Sum();

                    employee.SetAttributeValue("totalSalary", totalSalary.ToString(CultureInfo.InvariantCulture));
                }
                doc.Save(outputPath);

                if (inputPath == data1Path && File.Exists(data1Path))
                {
                    XDocument inputDoc = XDocument.Load(data1Path);
                    XElement rootPay = inputDoc.Element("Pay");
                    if (rootPay != null)
                    {
                        double totalPayAmount = rootPay.Descendants("item")
                            .Select(i => (string)i.Attribute("amount") ?? "")
                            .Select(val => val.Replace(",", ".").Trim())
                            .Select(val => double.TryParse(val, NumberStyles.Any, CultureInfo.InvariantCulture, out double res) ? res : 0)
                            .Sum();

                        rootPay.SetAttributeValue("totalAmount", totalPayAmount.ToString(CultureInfo.InvariantCulture));
                        inputDoc.Save(data1Path);
                    }
                }

                DisplayDataInGrid(doc);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayDataInGrid(XDocument doc)
        {
            DataTable empTable = new DataTable();
            empTable.Columns.Add("name");
            empTable.Columns.Add("surname");
            empTable.Columns.Add("total");

            var employees = doc.Descendants("Employee");
            foreach (var emp in employees)
            {
                empTable.Rows.Add(
                    (string)emp.Attribute("name") ?? "",
                    (string)emp.Attribute("surname") ?? "",
                    (string)emp.Attribute("totalSalary") ?? "0.00"
                );
            }
            dgvEmployees.DataSource = empTable;

            DataTable monthTable = new DataTable();
            monthTable.Columns.Add("mounth");
            monthTable.Columns.Add("total");

            var monthGroups = doc.Descendants("salary")
            .Select(s => 
            {
                XAttribute mountAttr = s.Attribute("mount");
                XAttribute amountAttr = s.Attribute("amount");

                string mStr = mountAttr != null ? mountAttr.Value : "";
                string aStr = amountAttr != null ? amountAttr.Value : "";

                return new
                {
                    Month = mStr,
                    Amount = double.TryParse(aStr.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out double res) ? res : 0
                };
            })
        .GroupBy(s => s.Month)
        .Select(g => new
        {
            Month = g.Key,
            TotalAmount = g.Sum(x => x.Amount)
        })
        .OrderBy(g => g.Month);

            foreach (var group in monthGroups)
            {
                monthTable.Rows.Add(group.Month, group.TotalAmount.ToString("F2", CultureInfo.InvariantCulture));
            }
            dgvMonths.DataSource = monthTable;
        }
    }
}