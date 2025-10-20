using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace exemploColeta
{
    public partial class Tela_Inicial : Form
    {
        Form1 formulario;
        public Tela_Inicial(int codigo, string nome,string senha)
        {
            InitializeComponent();

            textBox1.Text = nome;
            textBox2.Text = senha;
            label3.Text = "" + codigo;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }//Nome

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }//Senha

        private void Tela_Inicial_Load(object sender, EventArgs e)
        {
            

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }//fim da classe
}//fim do projeto
