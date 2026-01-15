using System;
using System.Diagnostics;
using System.Printing;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using iText.Kernel.Colors;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Draw;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using Swizzl_POS.Models;
using iText.Layout.Borders;
using PDFtoPrinter;
using System.Threading;

namespace Swizzl_POS.Utils.Print.Thermal
{
    /// <summary>
    /// Generate a Zeta (batch) PDF report for multiple transactions and send it to the configured thermal printer.
    /// </summary>
    class TransactionZetaPrintService
    {

        /// <summary>Create and print a transactions report. Returns true on success.</summary>
        public static async Task<bool> PrintZeta(List<Transaction> transactions)
        {
            // Select Printer
            string printerURI = await GetPrinterURI();
            // Check for available printers
            if (String.IsNullOrEmpty(printerURI)) return true;
            //Console.WriteLine("Printer Found ({0})", printerURI);

            // File Name
            Random rnd = new Random();
            string fileURI = Path.GetTempPath() + Properties.Resources.TEMP_DIR + "\\" + Properties.Resources.TEMP_ZETA_FILE_PREFIX + rnd.Next(100000000, 999999999) + ".pdf";
            //Console.WriteLine("Print File URI: {0}", fileURI);

            await CreatePDF(transactions, fileURI);
            await PrintPDF(fileURI, printerURI);

            //Console.WriteLine("Printed");

            return true;
        }


        /// <summary>Return the configured printer name if installed, otherwise null.</summary>
        private static async Task<string> GetPrinterURI()
        {
            foreach (string printer in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
            {
                if (printer == Settings.ThermalPrinterURI)
                    return printer;
            }
            Console.WriteLine("Printer not found!");
            return null;
        }


        /// <summary>Send the generated PDF to the specified printer using the PDF-to-printer helper.</summary>
        private static async Task<bool> PrintPDF(string fileURI, string printerURI)
        {

            if (string.IsNullOrEmpty(fileURI) || string.IsNullOrEmpty(printerURI))
            {
                return true;
            }

            Console.WriteLine("\"" + fileURI + "\" \"" + printerURI + "\"");

            string printerEXE = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) + "\\PDFtoPrinter.exe";
            //Console.WriteLine("printerEXE: {0}", printerEXE);
            Process p = new Process();
            p.StartInfo = new ProcessStartInfo();
            p.StartInfo.FileName = printerEXE;
            p.StartInfo.Verb = "";
            p.StartInfo.Arguments = "\"" + fileURI + "\" \"" + printerURI + "\"";
            p.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
            p.StartInfo.CreateNoWindow = true;
            //p.StartInfo.UseShellExecute = false;

            try
            {
                AddPrinterConnection(printerURI);
                SetDefaultPrinter(printerURI);

                p.Start();

                await Task.Run(() => Thread.Sleep(3000));

                //Console.WriteLine("Closing Printing Process");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.StackTrace);
            }
            finally
            {
                p.Close();
            }

            return true;

        }

        /// <summary>Build the PDF report for the provided transactions and save it to disk.</summary>
        private static async Task<bool> CreatePDF(List<Transaction> transactions, string fileURI)
        {
            PdfDocument pdfDocument = new PdfDocument(new PdfWriter(new FileStream(fileURI, FileMode.Create, FileAccess.Write)));
            Document document = new Document(pdfDocument);


            Paragraph header = new Paragraph("Swizzl POS")
                .SetTextAlignment(TextAlignment.CENTER)
                .SetFontSize(20);
            document.Add(header);

            string report_date = DateTime.Now.ToString("yyyy-MM-dd");
            Paragraph subheader = new Paragraph(report_date)
               .SetTextAlignment(TextAlignment.CENTER)
               .SetFontSize(15);
            document.Add(subheader);

            LineSeparator ls = new LineSeparator(new SolidLine());
            ls.SetStrokeColor(ColorConstants.WHITE);
            ls.SetFontColor(ColorConstants.WHITE);
            document.Add(ls);

            Paragraph newline = new Paragraph(new Text("\n"));
            document.Add(newline);

            Table table = new Table(3, true); //3 columns, full width


            //Header Cells
            Cell cell11 = new Cell(1, 1)
               .SetBackgroundColor(ColorConstants.WHITE)
               .SetTextAlignment(TextAlignment.CENTER)
               .Add(new Paragraph(Properties.Strings.TXT_REPORT_TIME));
            table.AddCell(cell11);

            Cell cell12 = new Cell(1, 1)
               .SetBackgroundColor(ColorConstants.WHITE)
               .SetTextAlignment(TextAlignment.CENTER)
               .Add(new Paragraph(Properties.Strings.TXT_REPORT_CLIENT));
            table.AddCell(cell12);

            Cell cell13 = new Cell(1, 1)
               .SetBackgroundColor(ColorConstants.WHITE)
               .SetTextAlignment(TextAlignment.CENTER)
               .Add(new Paragraph(Properties.Strings.TXT_REPORT_AMOUNT));
            table.AddCell(cell13);



            //Transactions Cells
            int i;
            double total = 0;
            if (transactions != null)
            {
                //Console.WriteLine("Transactions Found: {0}", transactions.Count);

                for (i = 0; i < transactions.Count; i++)
                {
                    string transactionTime = "";
                    string userID = "";
                    double transactionAmount = 0;

                    try
                    {
                        transactionTime = transactions.ElementAt(i).RequestTime;
                        userID = transactions.ElementAt(i).CustomerId.ToString();
                        transactionAmount = (double)transactions.ElementAt(i).Credit;
                        total += transactionAmount;                        
                    }
                    catch(Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    Cell tmp1 = new Cell(1, 1)
                       .SetTextAlignment(TextAlignment.LEFT)
                       .Add(new Paragraph(transactionTime));
                    table.AddCell(tmp1);

                    Cell tmp2 = new Cell(1, 1)
                       .SetTextAlignment(TextAlignment.RIGHT)
                       .Add(new Paragraph(userID));
                    table.AddCell(tmp2);

                    Cell tmp3 = new Cell(1, 1)
                       .SetTextAlignment(TextAlignment.RIGHT)
                       .Add(new Paragraph(transactionAmount.ToString("0.00")));
                    table.AddCell(tmp3);
                }
            }


            //Summary Cells
            Cell celltot1 = new Cell(1, 2)
               .SetBackgroundColor(ColorConstants.WHITE)
               .SetTextAlignment(TextAlignment.RIGHT)
               .Add(new Paragraph(Properties.Strings.TXT_REPORT_TOTAL));
            table.AddCell(celltot1);


            Cell celltot3 = new Cell(1, 1)
               .SetBackgroundColor(ColorConstants.WHITE)
               .SetTextAlignment(TextAlignment.RIGHT)
               .Add(new Paragraph(total.ToString("0.00")));
            table.AddCell(celltot3);

            document.Add(table);

            document.Close();

            return true;
        }

        [DllImport("winspool.drv")]
        private static extern bool AddPrinterConnection(string pName);

        [DllImport("winspool.drv", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool SetDefaultPrinter(string Name);

    }
}
