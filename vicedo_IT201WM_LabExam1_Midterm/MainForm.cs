using vicedo_IT201WM_LabExam1_Midterm.NewFolder1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace vicedo_IT201WM_LabExam1_Midterm
{
    public partial class MainForm : Form
    {
        private void ShowUniqueChild<T>() where T : Form, new()
        {
            foreach (Form f in MdiChildren)
            {
                if (f is T)
                {
                    f.Activate();
                    return;
                }
            }

            T instance = new T();
            instance.MdiParent = this;
            instance.Show();
        }
        public MainForm()
        {
            InitializeComponent();
        }

        private void userToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            ShowUniqueChild<POS_Inc>();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            ShowUniqueChild<POS_Ordering>();
        }

        private void jeeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowUniqueChild<POS_Inc>();
        }

        private void jeeToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ShowUniqueChild<POS_Ordering>();
        }

        private void simplePOSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowUniqueChild<SimplePOS>();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void jeePOSIncToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowUniqueChild<POS_Admin>();
        }

        private void jeePOSOrderingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowUniqueChild<OrderingPOS_Admin>();
        }

        private void userAccountPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowUniqueChild<User_AccountFrm>();
        }

        private void payrollApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }
    }
}

