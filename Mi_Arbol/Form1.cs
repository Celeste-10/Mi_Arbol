using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mi_Arbol
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            TreeNode nodoRaiz = new TreeNode("UAM");
            TreeNode nodoHijo1 = new TreeNode("FIA");
            TreeNode nodoHijo2 = new TreeNode("FCAE");
            TreeNode isi = new TreeNode("Ingeniería en Sistemas");
            TreeNode ii = new TreeNode("Ingeniería Industrial");
            TreeNode cont = new TreeNode("Licenciatura en Contabilidad");

            nodoHijo1.Nodes.Add(isi);
            nodoHijo1.Nodes.Add(ii);
            nodoHijo2.Nodes.Add(cont);

            nodoRaiz.Nodes.Add(nodoHijo1);
            nodoRaiz.Nodes.Add(nodoHijo2);
            tvArbol.Nodes.Add(nodoRaiz);
            tvArbol.ExpandAll();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmArbol frmArbol = new FrmArbol();
            frmArbol.Show();
        }
    }
}
