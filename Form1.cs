using System.Globalization;
using System.Resources;

namespace Translate
{
    public partial class Form1 : Form
    {

        //RAMA DE TRADUCCIONS:
        //Exercici per traduir text amb ResxManager.

        ResourceManager recursIdiomes = new ResourceManager("Translate.Form1", typeof(Program).Assembly);


        public Form1()
        {
            InitializeComponent();
        }

        private void catalaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("ca-ES");

            this.Hide();
            Form1 f1 = new Form1();
            f1.Show();
        }

        private void castellaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("es");

            this.Hide();
            Form1 f1 = new Form1();
            f1.Show();
        }

        private void yorubaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("yo");

            this.Hide();
            Form1 f1 = new Form1();
            f1.Show();
        }

        private void rumaniToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("ro-RO");

            this.Hide();
            Form1 f1 = new Form1();
            f1.Show();
        }

        private void grecToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("el-GR");

            this.Hide();
            Form1 f1 = new Form1();
            f1.Show();
        }

        private void maoriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("mi");

            this.Hide();
            Form1 f1 = new Form1();
            f1.Show();
        }

        //
        // Exercici ajuda
        //

        private string dadesDNI = "", dadesNom = "", dadesCognom = "", dadesData = "", dadesMatricula = "";
        private string dadesPassaport = "", dadesParcela = "", dadesTamany = "", dadesEstada = "", dadesQuantitat = "";

        private void Form1_Load(object sender, EventArgs e)
        {
            // Help Provider HTML
            helpProvider1.HelpNamespace = "HelpProvider.html";
            helpProvider1.SetShowHelp(this, true);

            // Crear
            helpProvider2.HelpNamespace = "CrearHelpProvider.html";
            helpProvider3.HelpNamespace = "ModificarHelpProvider.html";
            helpProvider4.HelpNamespace = "ReiniciarHelpProvider.html";
            helpProvider5.HelpNamespace = "EsborrarHelpProvider.html";
            helpProvider6.HelpNamespace = "DefecteHelpProvider.html";

            toolTip1.AutoPopDelay = 2500;
            toolTip1.InitialDelay = 1000;
        }

        private void ajudaGeneralToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Help.ShowHelp(this, helpProvider1.HelpNamespace);
        }

        private void crearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Help.ShowHelp(this, helpProvider2.HelpNamespace);
        }

        private void modificarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Help.ShowHelp(this, helpProvider3.HelpNamespace);
        }

        private void reiniciarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Help.ShowHelp(this, helpProvider4.HelpNamespace);
        }

        private void esborrarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Help.ShowHelp(this, helpProvider5.HelpNamespace);
        }

        private void defecteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Help.ShowHelp(this, helpProvider6.HelpNamespace);
        }

        private void fAQFrequentAskedQuestionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Help.ShowHelp(this, "FAQHelpProvider.html");
        }

        private void obrirFormulari(object fdatos)
        {
            this.tableLayoutPanel4.Visible = false;

            Form2 fd = fdatos as Form2;
            if (fd != null)
            {
                fd.dadesEvent += formdades_event;
                fd.TopLevel = false;
                fd.Dock = DockStyle.Fill;
                fd.FormBorderStyle = FormBorderStyle.None;
                this.Controls.Add(fd);
                fd.BringToFront();
                fd.Show();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            obrirFormulari(new Form2());
        }

        private void formdades_event(string dni, string nom, string cognom, string data, string matricula, string passaport, string parcela, string tamany, string estada, string quantitat)
        {
            dadesDNI = dni;
            dadesNom = nom;
            dadesCognom = cognom;
            dadesData = data;
            dadesMatricula = matricula;
            dadesPassaport = passaport;
            dadesParcela = parcela;
            dadesTamany = tamany;
            dadesEstada = estada;
            dadesQuantitat = quantitat;

            this.label1.Text = "DNI: " + dni;
            this.label2.Text = "Nom: " + nom;
            this.label3.Text = "Cognom: " + cognom;
            this.label4.Text = "Data: " + data;
            this.label5.Text = "Matricula: " + matricula;
            this.label6.Text = "Passaport: " + passaport;
            this.label7.Text = "Parcela: " + parcela;
            this.label8.Text = "Tamany: " + tamany;
            this.label9.Text = "Estada: " + estada + " dies";
            this.label10.Text = "Quantitat: " + quantitat + "$";

            this.tableLayoutPanel4.Visible = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form2 formModificar = new Form2(dadesDNI, dadesNom, dadesCognom, dadesData, dadesMatricula, dadesPassaport, dadesParcela, dadesTamany, dadesEstada, dadesQuantitat);
            obrirFormulari(formModificar);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            obrirFormulari(new Form2());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.label1.Text = "DNI: ";
            this.label2.Text = "Nom: ";
            this.label3.Text = "Cognom: ";
            this.label4.Text = "Data: ";
            this.label5.Text = "Matricula: ";
            this.label6.Text = "Passaport: ";
            this.label7.Text = "Parcela: ";
            this.label8.Text = "Tamany: ";
            this.label9.Text = "Estada: ";
            this.label10.Text = "Quantitat: ";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.label1.Text = "DNI: 11111111A";
            this.label2.Text = "Nom: Jose";
            this.label3.Text = "Cognom: Alberto";
            this.label4.Text = "Data: 12/08/2026";
            this.label5.Text = "Matricula: 1234-ABC";
            this.label6.Text = "Passaport: AZ12345";
            this.label7.Text = "Parcela: 01A";
            this.label8.Text = "Tamany: Mitjana";
            this.label9.Text = "Estada: 15 dies";
            this.label10.Text = "Quantitat: 750 $";
        }
    }
}
