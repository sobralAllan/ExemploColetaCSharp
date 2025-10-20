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
    public partial class Form1 : Form
    {
        DAOUsuario dao;
        Tela_Inicial inicial;
        public int codigoConsulta;
        public Form1()
        {
            InitializeComponent();
            dao = new DAOUsuario();
            
        }//fim do construtor


        private void button1_Click(object sender, EventArgs e)
        {
            int codigo;
            string nome = textBox1.Text;
            string senha = textBox2.Text;
            if (dao.ValidarUsuarioSenha(nome, senha) != -1)
            {
                codigo = dao.ValidarUsuarioSenha(nome, senha);
                this.codigoConsulta = dao.ConsultarPorNome(nome);
                inicial = new Tela_Inicial(codigo,nome, senha);
                inicial.ShowDialog();
            }
            else
            {
                MessageBox.Show("Usuário e/ou senha inválidos!");
            }//fim do if

        }//fim do botão cadastrar
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }//fim do nome

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }//fim do senha

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }//fim do voltar
    }//fim da classe
}//fim do projeto
