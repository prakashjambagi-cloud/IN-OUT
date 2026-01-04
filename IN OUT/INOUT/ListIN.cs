using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IN_OUT.INOUT
{
    public partial class ListIN : Form
    {

        string dbFolder = @"C:\JobWorkData\";
        string dbPath;
        string conStr;
        public ListIN()
        {
            InitializeComponent();
            // Create folder if missing
            if (!Directory.Exists(dbFolder))
                Directory.CreateDirectory(dbFolder);

            dbPath = Path.Combine(dbFolder, "database.db");
            conStr = $@"Data Source={dbPath};Version=3;";
        }

        private void button1_Click(object sender, EventArgs e)
        {


            // Clear previous data
            //reportViewer1.Reset();

            //// Load RDLC
            //reportViewer1.LocalReport.ReportPath = "C:\\Users\\HP\\Downloads\\IN OUT\\IN OUT\\IN OUT\\Report1.rdlc";

            // Get parameters from UI
            string jobName = ""; // or wherever you get JobName
            DateTime fromDate = DateTime.Now;
            DateTime toDate = DateTime.Now;
            int openingQty = (int)1; // example for numeric control

            // Fetch data from SQLite
            DataTable dt = new DataTable();
            using (SQLiteConnection con = new SQLiteConnection(conStr))
            {
                con.Open();

                // Get Job Id, if not exists insert into Job table
                int jobId;
                string checkJob = "SELECT Id FROM Job WHERE Job_Name = @JobName";
                using (SQLiteCommand cmd = new SQLiteCommand(checkJob, con))
                {
                    cmd.Parameters.AddWithValue("@JobName", jobName);
                    object result = cmd.ExecuteScalar();

                    if (result == null) // Job doesn't exist, insert
                    {
                        string insertJob = "INSERT INTO Job (Job_Name) VALUES (@JobName); SELECT last_insert_rowid();";
                        using (SQLiteCommand cmd2 = new SQLiteCommand(insertJob, con))
                        {
                            cmd2.Parameters.AddWithValue("@JobName", jobName);
                            jobId = Convert.ToInt32(cmd2.ExecuteScalar());
                        }
                    }
                    else
                    {
                        jobId = Convert.ToInt32(result);
                    }
                }

                // Insert into Inward table
                    string insertInward = @"
                INSERT INTO Inward(Job_Id, Party_Id, ChallanNo, Qty, Date)
            VALUES(@JobId, NULL, @ChallanNo, @Qty, @Date)";
                using (SQLiteCommand cmd = new SQLiteCommand(insertInward, con))
                {
                    cmd.Parameters.AddWithValue("@JobId", jobId);
                    cmd.Parameters.AddWithValue("@ChallanNo", "1");
                    cmd.Parameters.AddWithValue("@Qty", 1);
                    cmd.Parameters.AddWithValue("@Date", DateTime.Now);
                    cmd.ExecuteNonQuery();
                }

                // --- Fetch inserted data to show in grid ---

                string selectQuery = @"
            SELECT ROW_NUMBER() OVER (ORDER BY Date) AS SrNo,
                   Date,
                   ChallanNo,
                   Qty
            FROM Inward
            WHERE Job_Id = @JobId
            ORDER BY Date";
                using (SQLiteCommand cmd = new SQLiteCommand(selectQuery, con))
                {
                    cmd.Parameters.AddWithValue("@JobId", jobId);
                    SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
                    da.Fill(dt);
                }

                dataGridView1.DataSource = dt;  // Bind to grid
                con.Close();
            }

            //MessageBox.Show("Data inserted successfully!");

            //    // Set dataset for report
            //    ReportDataSource rds = new ReportDataSource("InwardDataSet", dt);
            //    reportViewer1.LocalReport.DataSources.Clear();
            //    reportViewer1.LocalReport.DataSources.Add(rds);

            //    // Set report parameters
            //    ReportParameter[] parameters = new ReportParameter[]
            //    {
            //new ReportParameter("JobName", jobName),
            //new ReportParameter("FromDate", fromDate.ToShortDateString()),
            //new ReportParameter("ToDate", toDate.ToShortDateString()),
            //new ReportParameter("OpeningQty", openingQty.ToString())
            //    };
            //    reportViewer1.LocalReport.SetParameters(parameters);

            //    // Refresh report
            //    reportViewer1.RefreshReport();


            //dataGridView2.DataSource = dt;

            //// Optional: adjust column headers
            //dataGridView2.Columns["SrNo"].HeaderText = "Sr No";
            //dataGridView2.Columns["Date"].HeaderText = "Date";
            //dataGridView2.Columns["ChallanNo"].HeaderText = "Challan No";
            //dataGridView2.Columns["Qty"].HeaderText = "Quantity";


        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("No data to export!");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var workbook = new ClosedXML.Excel.XLWorkbook())
                        {
                            var worksheet = workbook.Worksheets.Add("Inward Report");

                            // Add column headers
                            for (int i = 0; i < dataGridView1.Columns.Count; i++)
                            {
                                worksheet.Cell(1, i + 1).Value = dataGridView1.Columns[i].HeaderText;
                                worksheet.Cell(1, i + 1).Style.Font.Bold = true;
                            }

                            // Add rows
                            for (int i = 0; i < dataGridView1.Rows.Count; i++)
                            {
                                for (int j = 0; j < dataGridView1.Columns.Count; j++)
                                {
                                    worksheet.Cell(i + 2, j + 1).Value = dataGridView1.Rows[i].Cells[j].Value?.ToString();
                                }
                            }

                            workbook.SaveAs(sfd.FileName);
                        }

                        MessageBox.Show("Data exported successfully!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }
    }
}
