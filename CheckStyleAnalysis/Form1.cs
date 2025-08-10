namespace CheckStyleAnalysis
{
    using iTextSharp.text;
    using iTextSharp.text.pdf;
    using Microsoft.CodeAnalysis.Sarif;
    using Microsoft.CodeAnalysis.Sarif.Baseline.DefaultBaseline;
    using Microsoft.CodeAnalysis.Sarif.Processors;
    using System.Collections;
    using System.IO;
    using System.Text.Json;
    using System.Text.Json.Serialization;

    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

           
        }

      
        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void loadSARIFToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog a = new OpenFileDialog();

            a.DefaultExt = "";

            a.DereferenceLinks = true;

            if (a.ShowDialog() == DialogResult.OK)
            {
                contentTxt.Text = File.ReadAllText(a.FileName);
                SarifLog log = SarifLog.Load(a.FileName);

                FailureLevel level;
               
                Message ms;




                int i = 0;
                int catOne = 0;
                int catTwo = 0;

                ArrayList list= new ArrayList();


                foreach (Result result in log.Results())
                {
                    level = result.Level;
                    ResultKind kind = result.Kind;
                    

                    //MessageBox.Show(kind.ToString());

                    ms = result.Message;
                    string mm= result.Message.Text;
                    int startLine = result.Locations[0].PhysicalLocation.Region.StartLine;
                    string snippets = result.Locations[0].PhysicalLocation.Region.Snippet.Text;

                    if (level.ToString() == "Error" & kind.ToString() == "Fail")
                    {
                            catOne++;

                        DataGridViewRow row = new DataGridViewRow();
                        row.CreateCells(dataGridView1);


                        row.Cells[0].Value = i +1;
                        row.Cells[1].Value =startLine;
                        row.Cells[2].Value = mm;
                        row.Cells[3].Value = snippets;
                        
                        dataGridView1.Rows.Add(row);




                    }
                    //else if (level.ToString() == "Error" & kind.ToString() != "Fail")
                    //{ 
                    //    catTwo++;
                    
                    //}

                    //MessageBox.Show(cc.ToString());

                    //MessageBox.Show(snippets.ToString());




                    //MessageBox.Show(level.ToString());
                    //MessageBox.Show(kind.ToString());
                   // MessageBox.Show(ms.Text);


                    i ++;

                }
                // MessageBox.Show(i.ToString());
                totalTxt.Text = i.ToString();
                catOneTxt.Text = catOne.ToString();
                cattwoTxt.Text = catTwo.ToString();


            }
            
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void exportReportAsPDFToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PDF (*.pdf)|*.pdf";
            sfd.FileName = "Output.pdf";
            

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                PdfPTable pdfTable = new PdfPTable(dataGridView1.Columns.Count);
                pdfTable.DefaultCell.Padding = 3;
                pdfTable.WidthPercentage = 100;
                pdfTable.HorizontalAlignment = Element.ALIGN_LEFT;

                foreach (DataGridViewColumn column in dataGridView1.Columns)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText));
                    pdfTable.AddCell(cell);
                }

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        try
                        {
                            pdfTable.AddCell(cell.Value?.ToString());
                        }
                        catch 
                        { }
                    }
                }

                using (FileStream stream = new FileStream(sfd.FileName, FileMode.Create))
                {
                    Document pdfDoc = new Document(PageSize.A4, 10f, 20f, 20f, 10f);
                    PdfWriter.GetInstance(pdfDoc, stream);
                    pdfDoc.Open();
                    pdfDoc.Add(pdfTable);
                    pdfDoc.Close();
                    stream.Close();
                }

                MessageBox.Show("Data Exported Successfully !!!", "Info");

            }
            }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}

    //public class Results 
    //{
    //public string result { get; set; }

    //    [JsonExtensionData]
    //    public Dictionary<string, JsonElement>? ExtensionData { get; set; }

    //}
    //}