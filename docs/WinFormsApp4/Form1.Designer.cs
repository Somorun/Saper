namespace WinFormsApp4
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.ComboBox cmbDifficulty;
        private System.Windows.Forms.Label lblMines;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.TableLayoutPanel field;
        private System.Windows.Forms.Timer timer1;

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
            this.components = new System.ComponentModel.Container();
            this.topPanel = new System.Windows.Forms.Panel();
            this.btnNew = new System.Windows.Forms.Button();
            this.cmbDifficulty = new System.Windows.Forms.ComboBox();
            this.lblMines = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.field = new System.Windows.Forms.TableLayoutPanel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.topPanel.SuspendLayout();
            this.SuspendLayout();

            // topPanel
            this.topPanel.BackColor = System.Drawing.Color.LightGray;
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel.Height = 40;
            this.topPanel.Controls.Add(this.btnNew);
            this.topPanel.Controls.Add(this.cmbDifficulty);
            this.topPanel.Controls.Add(this.lblMines);
            this.topPanel.Controls.Add(this.lblTime);

            // btnNew
            this.btnNew.Location = new System.Drawing.Point(10, 8);
            this.btnNew.Size = new System.Drawing.Size(100, 23);
            this.btnNew.Text = "Новая игра";
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);

            // cmbDifficulty
            this.cmbDifficulty.Location = new System.Drawing.Point(120, 8);
            this.cmbDifficulty.Size = new System.Drawing.Size(120, 23);
            this.cmbDifficulty.Items.AddRange(new object[] {
                "Лёгкий",
                "Средний",
                "Сложный"});
            this.cmbDifficulty.SelectedIndex = 1;
            this.cmbDifficulty.SelectedIndexChanged += new System.EventHandler(this.cmbDifficulty_SelectedIndexChanged);

            // lblMines
            this.lblMines.Location = new System.Drawing.Point(260, 10);
            this.lblMines.AutoSize = true;
            this.lblMines.Text = "Мины: 0";

            // lblTime
            this.lblTime.Location = new System.Drawing.Point(360, 10);
            this.lblTime.AutoSize = true;
            this.lblTime.Text = "Время: 0";

            // field
            this.field.Dock = System.Windows.Forms.DockStyle.Fill;
            this.field.BackColor = System.Drawing.Color.White;

            // timer1
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);

            // Form1
            this.ClientSize = new System.Drawing.Size(500, 500);
            this.Controls.Add(this.field);
            this.Controls.Add(this.topPanel);
            this.Text = "Сапёр";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            this.topPanel.ResumeLayout(false);
            this.topPanel.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}