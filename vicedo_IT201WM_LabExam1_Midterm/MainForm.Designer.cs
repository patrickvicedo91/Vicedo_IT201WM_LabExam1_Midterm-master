namespace vicedo_IT201WM_LabExam1_Midterm
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.mainMenu = new System.Windows.Forms.MenuStrip();
            this.pOSCashierToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.jeeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.jeeToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.simplePOSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pOSAdministratorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.jeePOSIncToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.jeePOSOrderingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.userToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.userAccountPageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.payrollToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.payrollApplicationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.employeeInformationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.employeeInformationPageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salesReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.productReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.employeeReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.payrollToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.userReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.windowsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tileVerticalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tileHorizontalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cascadeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.actionBar = new System.Windows.Forms.ToolStrip();
            this.btnPOS = new System.Windows.Forms.ToolStripButton();
            this.btnOrdering = new System.Windows.Forms.ToolStripButton();
            this.mainMenu.SuspendLayout();
            this.actionBar.SuspendLayout();
            this.SuspendLayout();

            this.mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.pOSCashierToolStripMenuItem,
            this.pOSAdministratorToolStripMenuItem,
            this.userToolStripMenuItem,
            this.payrollToolStripMenuItem,
            this.employeeInformationToolStripMenuItem,
            this.reportsToolStripMenuItem,
            this.windowsToolStripMenuItem});
            this.mainMenu.Location = new System.Drawing.Point(0, 0);
            this.mainMenu.Name = "mainMenu";
            this.mainMenu.Size = new System.Drawing.Size(770, 24);
            this.mainMenu.TabIndex = 0;
            this.mainMenu.Text = "mainMenu";

            this.pOSCashierToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.jeeToolStripMenuItem,
            this.jeeToolStripMenuItem1,
            this.simplePOSToolStripMenuItem,
            this.logoutToolStripMenuItem});
            this.pOSCashierToolStripMenuItem.Name = "pOSCashierToolStripMenuItem";
            this.pOSCashierToolStripMenuItem.Size = new System.Drawing.Size(83, 20);
            this.pOSCashierToolStripMenuItem.Text = "POS Cashier";

            this.jeeToolStripMenuItem.Name = "jeeToolStripMenuItem";
            this.jeeToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this.jeeToolStripMenuItem.Text = "POS Inc. (Cashier)";
            this.jeeToolStripMenuItem.Click += new System.EventHandler(this.jeeToolStripMenuItem_Click);

            this.jeeToolStripMenuItem1.Name = "jeeToolStripMenuItem1";
            this.jeeToolStripMenuItem1.Size = new System.Drawing.Size(170, 22);
            this.jeeToolStripMenuItem1.Text = "POS Ordering (Cashier)";
            this.jeeToolStripMenuItem1.Click += new System.EventHandler(this.jeeToolStripMenuItem1_Click);

            this.simplePOSToolStripMenuItem.Name = "simplePOSToolStripMenuItem";
            this.simplePOSToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this.simplePOSToolStripMenuItem.Text = "Simple POS";
            this.simplePOSToolStripMenuItem.Click += new System.EventHandler(this.simplePOSToolStripMenuItem_Click);

            this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            this.logoutToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this.logoutToolStripMenuItem.Text = "Logout";
            this.logoutToolStripMenuItem.Click += new System.EventHandler(this.logoutToolStripMenuItem_Click);

            this.pOSAdministratorToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.jeePOSIncToolStripMenuItem,
            this.jeePOSOrderingToolStripMenuItem});
            this.pOSAdministratorToolStripMenuItem.Name = "pOSAdministratorToolStripMenuItem";
            this.pOSAdministratorToolStripMenuItem.Size = new System.Drawing.Size(117, 20);
            this.pOSAdministratorToolStripMenuItem.Text = "POS Administrator";

            this.jeePOSIncToolStripMenuItem.Name = "jeePOSIncToolStripMenuItem";
            this.jeePOSIncToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this.jeePOSIncToolStripMenuItem.Text = "POS Inc. (Admin)";
            this.jeePOSIncToolStripMenuItem.Click += new System.EventHandler(this.jeePOSIncToolStripMenuItem_Click);

            this.jeePOSOrderingToolStripMenuItem.Name = "jeePOSOrderingToolStripMenuItem";
            this.jeePOSOrderingToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this.jeePOSOrderingToolStripMenuItem.Text = "POS Ordering (Admin)";
            this.jeePOSOrderingToolStripMenuItem.Click += new System.EventHandler(this.jeePOSOrderingToolStripMenuItem_Click);

            this.userToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.userAccountPageToolStripMenuItem});
            this.userToolStripMenuItem.Name = "userToolStripMenuItem";
            this.userToolStripMenuItem.Size = new System.Drawing.Size(90, 20);
            this.userToolStripMenuItem.Text = "User Account";
            this.userToolStripMenuItem.Click += new System.EventHandler(this.userToolStripMenuItem_Click);

            this.userAccountPageToolStripMenuItem.Name = "userAccountPageToolStripMenuItem";
            this.userAccountPageToolStripMenuItem.Size = new System.Drawing.Size(174, 22);
            this.userAccountPageToolStripMenuItem.Text = "User Account Page";
            this.userAccountPageToolStripMenuItem.Click += new System.EventHandler(this.userAccountPageToolStripMenuItem_Click);

            this.payrollToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.payrollApplicationToolStripMenuItem});
            this.payrollToolStripMenuItem.Name = "payrollToolStripMenuItem";
            this.payrollToolStripMenuItem.Size = new System.Drawing.Size(55, 20);
            this.payrollToolStripMenuItem.Text = "Payroll";

            this.payrollApplicationToolStripMenuItem.Name = "payrollApplicationToolStripMenuItem";
            this.payrollApplicationToolStripMenuItem.Size = new System.Drawing.Size(174, 22);
            this.payrollApplicationToolStripMenuItem.Text = "Payroll Application";
            this.payrollApplicationToolStripMenuItem.Click += new System.EventHandler(this.payrollApplicationToolStripMenuItem_Click);

            this.employeeInformationToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.employeeInformationPageToolStripMenuItem});
            this.employeeInformationToolStripMenuItem.Name = "employeeInformationToolStripMenuItem";
            this.employeeInformationToolStripMenuItem.Size = new System.Drawing.Size(137, 20);
            this.employeeInformationToolStripMenuItem.Text = "Employee Information";

            this.employeeInformationPageToolStripMenuItem.Name = "employeeInformationPageToolStripMenuItem";
            this.employeeInformationPageToolStripMenuItem.Size = new System.Drawing.Size(221, 22);
            this.employeeInformationPageToolStripMenuItem.Text = "Employee Information Page";

            this.reportsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.salesReportsToolStripMenuItem,
            this.productReportsToolStripMenuItem,
            this.employeeReportsToolStripMenuItem,
            this.payrollToolStripMenuItem1,
            this.userReportsToolStripMenuItem});
            this.reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            this.reportsToolStripMenuItem.Size = new System.Drawing.Size(59, 20);
            this.reportsToolStripMenuItem.Text = "Reports";

            this.salesReportsToolStripMenuItem.Name = "salesReportsToolStripMenuItem";
            this.salesReportsToolStripMenuItem.Size = new System.Drawing.Size(169, 22);
            this.salesReportsToolStripMenuItem.Text = "Sales Reports";

            this.productReportsToolStripMenuItem.Name = "productReportsToolStripMenuItem";
            this.productReportsToolStripMenuItem.Size = new System.Drawing.Size(169, 22);
            this.productReportsToolStripMenuItem.Text = "Product Reports";

            this.employeeReportsToolStripMenuItem.Name = "employeeReportsToolStripMenuItem";
            this.employeeReportsToolStripMenuItem.Size = new System.Drawing.Size(169, 22);
            this.employeeReportsToolStripMenuItem.Text = "Employee Reports";

            this.payrollToolStripMenuItem1.Name = "payrollToolStripMenuItem1";
            this.payrollToolStripMenuItem1.Size = new System.Drawing.Size(169, 22);
            this.payrollToolStripMenuItem1.Text = "Payroll Reports";

            this.userReportsToolStripMenuItem.Name = "userReportsToolStripMenuItem";
            this.userReportsToolStripMenuItem.Size = new System.Drawing.Size(169, 22);
            this.userReportsToolStripMenuItem.Text = "User Reports";

            this.windowsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tileVerticalToolStripMenuItem,
            this.tileHorizontalToolStripMenuItem,
            this.cascadeToolStripMenuItem});
            this.windowsToolStripMenuItem.Name = "windowsToolStripMenuItem";
            this.windowsToolStripMenuItem.Size = new System.Drawing.Size(68, 20);
            this.windowsToolStripMenuItem.Text = "Windows";

            this.tileVerticalToolStripMenuItem.Name = "tileVerticalToolStripMenuItem";
            this.tileVerticalToolStripMenuItem.Size = new System.Drawing.Size(151, 22);
            this.tileVerticalToolStripMenuItem.Text = "Tile Vertical";
            this.tileVerticalToolStripMenuItem.Click += new System.EventHandler(this.tileVerticalToolStripMenuItem_Click);

            this.tileHorizontalToolStripMenuItem.Name = "tileHorizontalToolStripMenuItem";
            this.tileHorizontalToolStripMenuItem.Size = new System.Drawing.Size(151, 22);
            this.tileHorizontalToolStripMenuItem.Text = "Tile Horizontal";
            this.tileHorizontalToolStripMenuItem.Click += new System.EventHandler(this.tileHorizontalToolStripMenuItem_Click);

            this.cascadeToolStripMenuItem.Name = "cascadeToolStripMenuItem";
            this.cascadeToolStripMenuItem.Size = new System.Drawing.Size(151, 22);
            this.cascadeToolStripMenuItem.Text = "Cascade";
            this.cascadeToolStripMenuItem.Click += new System.EventHandler(this.cascadeToolStripMenuItem_Click);

            this.actionBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnPOS,
            this.btnOrdering});
            this.actionBar.Location = new System.Drawing.Point(0, 24);
            this.actionBar.Name = "actionBar";
            this.actionBar.Size = new System.Drawing.Size(770, 28);
            this.actionBar.TabIndex = 1;
            this.actionBar.Text = "actionBar";

            this.btnPOS.Image = ((System.Drawing.Image)(resources.GetObject("btnPOS.Image")));
            this.btnPOS.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnPOS.Name = "btnPOS";
            this.btnPOS.Size = new System.Drawing.Size(60, 25);
            this.btnPOS.Text = "Open POS";
            this.btnPOS.Click += new System.EventHandler(this.toolStripButton1_Click);

            this.btnOrdering.Image = ((System.Drawing.Image)(resources.GetObject("btnOrdering.Image")));
            this.btnOrdering.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnOrdering.Name = "btnOrdering";
            this.btnOrdering.Size = new System.Drawing.Size(110, 25);
            this.btnOrdering.Text = "Open Ordering";
            this.btnOrdering.Click += new System.EventHandler(this.toolStripButton2_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(770, 520);
            this.Controls.Add(this.actionBar);
            this.Controls.Add(this.mainMenu);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.mainMenu;
            this.Name = "ControlHub";
            this.Text = "Control Center";
            this.mainMenu.ResumeLayout(false);
            this.mainMenu.PerformLayout();
            this.actionBar.ResumeLayout(false);
            this.actionBar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.MenuStrip mainMenu;
        private System.Windows.Forms.ToolStrip actionBar;
        private System.Windows.Forms.ToolStripButton btnPOS;
        private System.Windows.Forms.ToolStripMenuItem pOSCashierToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pOSAdministratorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem userToolStripMenuItem;
        private System.Windows.Forms.ToolStripButton btnOrdering;
        private System.Windows.Forms.ToolStripMenuItem jeeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem jeeToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem simplePOSToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem jeePOSIncToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem jeePOSOrderingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem userAccountPageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem payrollToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem payrollApplicationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem employeeInformationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem employeeInformationPageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salesReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem windowsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem productReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem employeeReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem payrollToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem userReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tileVerticalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tileHorizontalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cascadeToolStripMenuItem;
    }
}


