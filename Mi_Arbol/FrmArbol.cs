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
    public partial class FrmArbol : Form
    {
        public FrmArbol()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            if(tvArbol.SelectedNode != null)
            {
                tvArbol.SelectedNode.Nodes.Add(tbNodo.Text);
            }
            if(tvArbol.Nodes.Count == 0)  
            {
                tvArbol.Nodes.Add(tbNodo.Text);
            }
            tvArbol.ExpandAll();


        }

        private void FrmArbol_Load(object sender, EventArgs e)
        {
            
        }

        private void tvArbol_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }

        private void tvArbol_DrawNode(object sender, DrawTreeNodeEventArgs e)
        {
            if(e.Node == tvArbol.SelectedNode)
            {
                e.Graphics.FillRectangle(Brushes.BlueViolet, e.Bounds);
                TextRenderer.DrawText(e.Graphics, e.Node.Text, tvArbol.Font, e.Bounds, Color.White, TextFormatFlags.Default);
            }
            else
            {
                e.DrawDefault = true;
            }
        }
    }
}
