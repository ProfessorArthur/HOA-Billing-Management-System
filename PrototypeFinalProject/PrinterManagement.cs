using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PrototypeFinalProject
{
    internal class PrinterManagement
    {
        private readonly string _printerName;

        public PrinterManagement(string printerName)
        {
            _printerName = printerName;
        }

        public void Print(string message)
        {
            // Create the print document
            PrintDocument printDoc = new PrintDocument();
            printDoc.PrintPage += (sender, e) =>
            {
                e.Graphics.DrawString(message, new Font("Arial", 20), Brushes.Black, new PointF(100, 100));
            };

            // Set printer
            printDoc.PrinterSettings.PrinterName = _printerName;

            if (printDoc.PrinterSettings.IsValid)
            {
                Console.WriteLine($"Printing to {_printerName}...");
                printDoc.Print(); // Trigger the print job
            }
            else
            {
                MessageBox.Show("Print Error - Printer not found");
            }
        }

    }
}
