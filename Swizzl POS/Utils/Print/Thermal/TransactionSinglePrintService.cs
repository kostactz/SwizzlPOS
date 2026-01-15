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
    /// Creates a simple PDF receipt for a single transaction and sends it to the configured thermal printer.
    /// </summary>
    class TransactionSinglePrintService
    {

        /// <summary>Create and print a single-transaction receipt. Returns true on success.</summary>
        public static async Task<bool> PrintSingle(Transaction transaction)
        {
            // Select Printer
            string printerURI = await GetPrinterURI();
            // Check for available printers
            if (String.IsNullOrEmpty(printerURI)) return true;
            //Console.WriteLine("Printer Found ({0})", printerURI);

            // File Name
            Random rnd = new Random();
            string fileURI = Path.GetTempPath() + Properties.Resources.TEMP_DIR + "\\" + Properties.Resources.TEMP_SINGLE_FILE_PREFIX + rnd.Next(100000000, 999999999) + ".pdf";
            //Console.WriteLine("Print File URI: {0}", fileURI);

            await CreateSinglePDF(transaction, fileURI);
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


        /// <summary>Invoke the PDF-to-printer helper to send the generated PDF to the specified printer.</summary>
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

        /// <summary>Generate a small PDF receipt for the given transaction and save it to disk.</summary>
        private static async Task<bool> CreateSinglePDF(Transaction transaction, string fileURI)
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

            Table table = new Table(2, true); //2 columns, full width


            //getTransactionData()

            if (transaction != null)
            {

                string userID = "";
                double transactionAmount = 0;
                double oldTotal = 0;
                double total = 0;

                try
                {
                    userID = transaction.CustomerId.ToString();
                    transactionAmount = (double)transaction.Credit;
                    //total += transactionAmount;  

                    oldTotal = (double)transaction.PreviousCardCredit;
                    total = oldTotal + transactionAmount;

                    Cell cell11 = new Cell(1, 1)
                    .SetBackgroundColor(ColorConstants.GRAY)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .Add(new Paragraph("Client"));
                    table.AddCell(cell11);

                    Cell tmp1 = new Cell(1, 1)
                        .SetTextAlignment(TextAlignment.CENTER)
                        .Add(new Paragraph(userID));
                    table.AddCell(tmp1);

                    Cell cell21 = new Cell(1, 1)
                    .SetBackgroundColor(ColorConstants.GRAY)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .Add(new Paragraph("Old Points"));
                    table.AddCell(cell21);

                    Cell tmp2 = new Cell(1, 1)
                        .SetTextAlignment(TextAlignment.CENTER)
                        .Add(new Paragraph(oldTotal.ToString("0.00")));
                    table.AddCell(tmp2);

                    Cell cell31 = new Cell(1, 1)
                    .SetBackgroundColor(ColorConstants.GRAY)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .Add(new Paragraph("Amount"));
                    table.AddCell(cell31);

                    Cell tmp3 = new Cell(1, 1)
                        .SetTextAlignment(TextAlignment.CENTER)
                        .Add(new Paragraph(transactionAmount.ToString("0.00")));
                    table.AddCell(tmp3);

                    Cell cell41 = new Cell(1, 1)
                    .SetBackgroundColor(ColorConstants.GRAY)
                    .SetTextAlignment(TextAlignment.CENTER)
                    .Add(new Paragraph("Total Points"));
                    table.AddCell(cell41);

                    Cell tmp4 = new Cell(1, 1)
                        .SetTextAlignment(TextAlignment.CENTER)
                        .Add(new Paragraph(total.ToString("0.00")));
                    table.AddCell(tmp4);

                }
                catch(Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }

                
            }
            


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
