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
    }
}
