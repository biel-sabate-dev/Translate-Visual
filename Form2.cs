using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Translate
{
    public partial class Form2 : Form
    {
        public event Action<string, string, string, string, string, string, string, string, string, string> dadesEvent;
        public Form2()
        {
            InitializeComponent();
            prepararPlaceholders();
        }

        public Form2(string dni, string nom, string cognom, string data, string matricula, string passaport, string parcela, string tamany, string estada, string quantitat)
        {
            InitializeComponent();
            prepararPlaceholders();

            if (!string.IsNullOrWhiteSpace(dni)) { richTextBox1.Text = dni; richTextBox1.ForeColor = Color.Black; }
            if (!string.IsNullOrWhiteSpace(nom)) { richTextBox2.Text = nom; richTextBox2.ForeColor = Color.Black; }
            if (!string.IsNullOrWhiteSpace(cognom)) { richTextBox3.Text = cognom; richTextBox3.ForeColor = Color.Black; }
            if (!string.IsNullOrWhiteSpace(data)) { richTextBox4.Text = data; richTextBox4.ForeColor = Color.Black; }
            if (!string.IsNullOrWhiteSpace(matricula)) { richTextBox5.Text = matricula; richTextBox5.ForeColor = Color.Black; }
            if (!string.IsNullOrWhiteSpace(passaport)) { richTextBox6.Text = passaport; richTextBox6.ForeColor = Color.Black; }
            if (!string.IsNullOrWhiteSpace(parcela)) { richTextBox7.Text = parcela; richTextBox7.ForeColor = Color.Black; }
            if (!string.IsNullOrWhiteSpace(tamany)) { richTextBox8.Text = tamany; richTextBox8.ForeColor = Color.Black; }
            if (!string.IsNullOrWhiteSpace(estada)) { richTextBox9.Text = estada; richTextBox9.ForeColor = Color.Black; }
            if (!string.IsNullOrWhiteSpace(quantitat)) { richTextBox10.Text = quantitat; richTextBox10.ForeColor = Color.Black; }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string DNI = richTextBox1.ForeColor == Color.Gray ? "" : richTextBox1.Text;
            string nom = richTextBox2.ForeColor == Color.Gray ? "" : richTextBox2.Text;
            string cognom = richTextBox3.ForeColor == Color.Gray ? "" : richTextBox3.Text;
            string data = richTextBox4.ForeColor == Color.Gray ? "" : richTextBox4.Text;
            string matricula = richTextBox5.ForeColor == Color.Gray ? "" : richTextBox5.Text;
            string pasaport = richTextBox6.ForeColor == Color.Gray ? "" : richTextBox6.Text;
            string parcela = richTextBox7.ForeColor == Color.Gray ? "" : richTextBox7.Text;
            string tamany = richTextBox8.ForeColor == Color.Gray ? "" : richTextBox8.Text;
            string estada = richTextBox9.ForeColor == Color.Gray ? "" : richTextBox9.Text;
            string quantitat = richTextBox10.ForeColor == Color.Gray ? "" : richTextBox10.Text;

            dadesEvent?.Invoke(DNI, nom, cognom, data, matricula, pasaport, parcela, tamany, estada, quantitat);
            this.Close();
        }

        private void prepararPlaceholders()
        {
            richTextBox1.Tag = "Escriu el DNI...";
            richTextBox2.Tag = "Escriu el Nom...";
            richTextBox3.Tag = "Escriu el Cognom...";
            richTextBox4.Tag = "Escriu la Data de la reserva...";
            richTextBox5.Tag = "Escriu la Matricula del vehicle...";
            richTextBox6.Tag = "Escriu el numero de Passaport...";
            richTextBox7.Tag = "Escriu el numero de Parcela...";
            richTextBox8.Tag = "Escriu el Tamany de la parcela...";
            richTextBox9.Tag = "Escriu la Estada en dies...";
            richTextBox10.Tag = "Escriu la Quantitat a pagar...";

            foreach (Control control in this.tableLayoutPanel4.Controls)
            {
                if (control is RichTextBox cajaTexto && cajaTexto.Tag != null)
                {
                    cajaTexto.Text = cajaTexto.Tag.ToString();
                    cajaTexto.ForeColor = Color.Gray;

                    cajaTexto.Enter += treurePlaceholder;
                    cajaTexto.Leave += posarPlaceholder;
                }
            }

            foreach (Control control in this.tableLayoutPanel3.Controls)
            {
                if (control is RichTextBox cajaTexto && cajaTexto.Tag != null)
                {
                    cajaTexto.Text = cajaTexto.Tag.ToString();
                    cajaTexto.ForeColor = Color.Gray;

                    cajaTexto.Enter += treurePlaceholder;
                    cajaTexto.Leave += posarPlaceholder;
                }
            }
        }

        private void treurePlaceholder(object sender, EventArgs e)
        {
            RichTextBox cajaTexto = sender as RichTextBox;
            if (cajaTexto.ForeColor == Color.Gray)
            {
                cajaTexto.Text = "";
                cajaTexto.ForeColor = Color.Black;
            }
        }

        private void posarPlaceholder(object sender, EventArgs e)
        {
            RichTextBox cajaTexto = sender as RichTextBox;

            if (string.IsNullOrWhiteSpace(cajaTexto.Text))
            {
                cajaTexto.Text = cajaTexto.Tag.ToString();
                cajaTexto.ForeColor = Color.Gray;
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = "";
            richTextBox2.Text = "";
            richTextBox3.Text = "";
            richTextBox4.Text = "";
            richTextBox5.Text = "";
            richTextBox6.Text = "";
            richTextBox7.Text = "";
            richTextBox8.Text = "";
            richTextBox9.Text = "";
            richTextBox10.Text = "";

            string DNI = richTextBox1.Text;
            string nom = richTextBox2.Text;
            string cognom = richTextBox3.Text;
            string data = richTextBox4.Text;
            string matricula = richTextBox5.Text;
            string pasaport = richTextBox6.Text;
            string parcela = richTextBox7.Text;
            string tamany = richTextBox8.Text;
            string estada = richTextBox9.Text;
            string quantitat = richTextBox10.Text;

            dadesEvent?.Invoke(DNI, nom, cognom, data, matricula, pasaport, parcela, tamany, estada, quantitat);
            this.Close();
        }
    }
}
