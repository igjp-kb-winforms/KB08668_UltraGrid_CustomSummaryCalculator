using Infragistics.Win;
using Infragistics.Win.UltraWinGrid;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UltraGrid_CustomSummaryCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            ultraGrid1.DataSource = getTable();

            ultraGrid1.DisplayLayout.Bands[0].Columns["Quantity"].Width = 200;
        }

        private DataTable getTable()
        {
            DataTable table = new DataTable();

            table.Columns.Add("Order ID", typeof(Int32));
            table.Columns.Add("Unit Price", typeof(Int32));
            table.Columns.Add("Quantity", typeof(Int32));

            table.Rows.Add(new object[] { 11111, 30, 5 });
            table.Rows.Add(new object[] { 22222, 70, 2 });
            table.Rows.Add(new object[] { 33333, 10, 5 });
            table.Rows.Add(new object[] { 44444, 50, 5 });
            table.Rows.Add(new object[] { 55555, 60, 8 });

            return table;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            UltraGridBand band = this.ultraGrid1.DisplayLayout.Bands[0];

            // Add the OrderTotals custom summary.
            SummarySettings summary = band.Summaries.Add(
                "OrderTotals",                  // Give an identifier (key) for this summary
                SummaryType.Custom,             // Summary type is custom
                new OrderTotalsSummary(),       // Our custom summary calculator
                band.Columns["Unit Price"],     // Column being summarized. Just use Unit Price column.
                SummaryPosition.Left,           // Position the summary on the left of summary footer
                null                            // Since SummaryPosition is Left, pass in null
                );

            // Set the format with which to format the calculated summary when displaying
            // in the summary footer.
            summary.DisplayFormat = "Sales Total = {0:######.00}";

            // Set the horizontal text align to right so that the text summary text is aligned
            // right in the summary element.
            summary.Appearance.TextHAlign = HAlign.Right;

            // Set the summary position to Left so that it shows up on the left of the
            // summary footer area.
            summary.SummaryPosition = SummaryPosition.Right;

            // Set the appearance of the summary.
            summary.Appearance.FontData.Bold = DefaultableBoolean.True;
            summary.Appearance.ForeColor = Color.Maroon;
            summary.Appearance.BackColor = Color.LightGray;

            // Set the text that shows up in the caption of the summary footer.
            band.SummaryFooterCaption = "Total Sales";

            // Set the appearance of the summary footer area.
            this.ultraGrid1.DisplayLayout.Override.SummaryFooterAppearance.FontData.Bold = DefaultableBoolean.True;
            this.ultraGrid1.DisplayLayout.Override.SummaryFooterAppearance.BackColor = Color.White;
            this.ultraGrid1.DisplayLayout.Override.SummaryFooterAppearance.ForeColor = Color.Black;

            // Set the appearance for the caption on top of the summary area.
            this.ultraGrid1.DisplayLayout.Override.SummaryFooterCaptionVisible = DefaultableBoolean.True;
            this.ultraGrid1.DisplayLayout.Override.SummaryFooterCaptionAppearance.BackColor = Color.DarkBlue;
            this.ultraGrid1.DisplayLayout.Override.SummaryFooterCaptionAppearance.ForeColor = Color.LightYellow;
        }

        private class OrderTotalsSummary : ICustomSummaryCalculator
        {
            private decimal totals = 0;

            internal OrderTotalsSummary()
            {
            }

            public void BeginCustomSummary(SummarySettings summarySettings, RowsCollection rows)
            {

                // Begins the summary for the SummarySettings object passed in. Implementation of 
                // this method should reset any state variables used for calculating the summary.
                this.totals = 0;

            }

            public void AggregateCustomSummary(SummarySettings summarySettings, UltraGridRow row)
            {

                // Here is where we process each row that gets passed in.

                object unitPrice = row.GetCellValue(summarySettings.SourceColumn.Band.Columns["Unit Price"]);
                object quantity = row.GetCellValue(summarySettings.SourceColumn.Band.Columns["Quantity"]);

                // Handle null values
                if (unitPrice is DBNull || quantity is DBNull)
                {
                    return;
                }

                // Convert to decimal.
                try
                {
                    decimal nUnitPrice = Convert.ToDecimal(unitPrice);
                    decimal nQuantity = Convert.ToDecimal(quantity);

                    this.totals += nQuantity * nUnitPrice;
                }
                catch (Exception)
                {
                    // This should not happen if the columns are numeric.
                    Debug.Assert(false, "Exception thrown while trying to convert cell's value to decimal !");
                }

            }


            public object EndCustomSummary(SummarySettings summarySettings, RowsCollection rows)
            {

                // This gets called when the every row has been processed so here is where we
                // would return the calculated summary value.
                return this.totals;

            }
        }

    }

    //public class SummaryCalculator : ICustomSummaryCalculator
    //{
    //    private double total = 0;


    //    public void AggregateCustomSummary(SummarySettings settings, UltraGridRow row)
    //    {
    //        int col2Value = (int)row.Cells["col2"].Value;
    //        int col3Value = (int)row.Cells["col3"].Value;

    //        this.total += col2Value * col3Value;
    //    }

    //    public void BeginCustomSummary(SummarySettings settings, RowsCollection rows)
    //    {
    //        this.total = 0;
    //    }

    //    public object EndCustomSummary(SummarySettings settings, RowsCollection rows)
    //    {
    //        return this.total;
    //    }

    //}
}
