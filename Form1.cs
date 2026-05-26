using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing; // Adaugat pentru Size si Point
using System.Windows.Forms;
using System.Configuration;

namespace SGBD // Acelasi nume ca proiectul tau
{
    public partial class Form1 : Form
    {
        SqlConnection connection;
        SqlDataAdapter daParent, daChild;
        DataSet ds;
        BindingSource bsParent, bsChild;

        // Declararea controalelor vizuale
        Button btnConnect;
        DataGridView dgvParent;
        DataGridView dgvChild;

        // Atentie: Aici folosim un fallback in caz ca cheile lipsesc
        string parentTable = ConfigurationManager.AppSettings["ParentTableName"] ?? "Clienti";
        string childTable = ConfigurationManager.AppSettings["ChildTableName"] ?? "Comenzi";
        string parentPK = ConfigurationManager.AppSettings["ParentPK"] ?? "IdC";
        string childFK = ConfigurationManager.AppSettings["ChildFK"] ?? "IdC";
        string connString = ConfigurationManager.AppSettings["ConnectionString"] ?? "Data Source=.\\SQLEXPRESS;Initial Catalog=Lab1C;Integrated Security=True";

        public Form1()
        {
            InitializeComponent();
            ConfigurareInterfata(); // Construim butoanele si tabelele la pornire
        }

        private void ConfigurareInterfata()
        {
            this.Size = new Size(800, 600);
            this.Text = "Laborator SGBD - Cristian";

            // Butonul de conectare
            btnConnect = new Button();
            btnConnect.Text = "Incarca Datele";
            btnConnect.Location = new Point(20, 20);
            btnConnect.Size = new Size(150, 30);
            btnConnect.Click += new EventHandler(btnConnect_Click);
            this.Controls.Add(btnConnect);

            // Tabelul pentru parinte
            dgvParent = new DataGridView();
            dgvParent.Location = new Point(20, 60);
            dgvParent.Size = new Size(740, 200);
            this.Controls.Add(dgvParent);

            // Tabelul pentru copil
            dgvChild = new DataGridView();
            dgvChild.Location = new Point(20, 280);
            dgvChild.Size = new Size(740, 250);
            this.Controls.Add(dgvChild);
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                connection = new SqlConnection(connString);
                ds = new DataSet();

                string parentQuery = "SELECT * FROM " + parentTable;
                string childQuery = "SELECT * FROM " + childTable;

                daParent = new SqlDataAdapter(parentQuery, connection);
                daChild = new SqlDataAdapter(childQuery, connection);

                daParent.Fill(ds, parentTable);
                daChild.Fill(ds, childTable);

                DataRelation relation = new DataRelation("FK_Parent_Child",
                    ds.Tables[parentTable].Columns[parentPK],
                    ds.Tables[childTable].Columns[childFK]);

                ds.Relations.Add(relation);

                bsParent = new BindingSource();
                bsChild = new BindingSource();

                bsParent.DataSource = ds;
                bsParent.DataMember = parentTable;

                bsChild.DataSource = bsParent;
                bsChild.DataMember = "FK_Parent_Child";

                dgvParent.DataSource = bsParent;
                dgvChild.DataSource = bsChild;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la conectare: " + ex.Message);
            }
        }
    }
}