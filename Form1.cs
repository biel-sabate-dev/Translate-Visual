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

        // Exercici ajuda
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
    }
}
