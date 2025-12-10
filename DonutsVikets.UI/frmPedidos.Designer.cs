namespace DonutsVikets.UI
{
    partial class frmPedidos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPedidos));
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pictureBox1 = new PictureBox();
            txtDataPedido = new DateTimePicker();
            dgPedidos = new Guna.UI2.WinForms.Guna2DataGridView();
            guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtStatus = new Guna.UI2.WinForms.Guna2TextBox();
            guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2CircleButton1 = new Guna.UI2.WinForms.Guna2CircleButton();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgPedidos).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-5, 1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1024, 532);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // txtDataPedido
            // 
            txtDataPedido.Location = new Point(747, 57);
            txtDataPedido.Name = "txtDataPedido";
            txtDataPedido.Size = new Size(200, 23);
            txtDataPedido.TabIndex = 1;
            // 
            // dgPedidos
            // 
            dataGridViewCellStyle4.BackColor = Color.White;
            dgPedidos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(100, 88, 255);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgPedidos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgPedidos.ColumnHeadersHeight = 4;
            dgPedidos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgPedidos.DefaultCellStyle = dataGridViewCellStyle6;
            dgPedidos.GridColor = Color.FromArgb(231, 229, 255);
            dgPedidos.Location = new Point(12, 80);
            dgPedidos.Name = "dgPedidos";
            dgPedidos.RowHeadersVisible = false;
            dgPedidos.Size = new Size(411, 384);
            dgPedidos.TabIndex = 2;
            dgPedidos.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgPedidos.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgPedidos.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            dgPedidos.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            dgPedidos.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            dgPedidos.ThemeStyle.BackColor = Color.White;
            dgPedidos.ThemeStyle.GridColor = Color.FromArgb(231, 229, 255);
            dgPedidos.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(100, 88, 255);
            dgPedidos.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            dgPedidos.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            dgPedidos.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgPedidos.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgPedidos.ThemeStyle.HeaderStyle.Height = 4;
            dgPedidos.ThemeStyle.ReadOnly = false;
            dgPedidos.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgPedidos.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgPedidos.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgPedidos.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            dgPedidos.ThemeStyle.RowsStyle.Height = 25;
            dgPedidos.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dgPedidos.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dgPedidos.CellClick += dgPedidos_CellClick;
            dgPedidos.CellContentClick += dgPedidos_CellContentClick;
            // 
            // guna2HtmlLabel1
            // 
            guna2HtmlLabel1.BackColor = Color.FromArgb(255, 188, 217);
            guna2HtmlLabel1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            guna2HtmlLabel1.Location = new Point(747, 28);
            guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            guna2HtmlLabel1.Size = new Size(83, 23);
            guna2HtmlLabel1.TabIndex = 3;
            guna2HtmlLabel1.Text = "DataPedido";
            // 
            // txtStatus
            // 
            txtStatus.CustomizableEdges = customizableEdges3;
            txtStatus.DefaultText = "";
            txtStatus.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtStatus.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtStatus.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtStatus.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtStatus.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtStatus.Font = new Font("Segoe UI", 9F);
            txtStatus.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtStatus.Location = new Point(747, 126);
            txtStatus.Name = "txtStatus";
            txtStatus.PlaceholderText = "";
            txtStatus.SelectedText = "";
            txtStatus.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtStatus.Size = new Size(200, 36);
            txtStatus.TabIndex = 4;
            txtStatus.TextChanged += txtStatus_TextChanged;
            // 
            // guna2HtmlLabel2
            // 
            guna2HtmlLabel2.BackColor = Color.FromArgb(255, 188, 217);
            guna2HtmlLabel2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            guna2HtmlLabel2.Location = new Point(747, 86);
            guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            guna2HtmlLabel2.Size = new Size(53, 23);
            guna2HtmlLabel2.TabIndex = 3;
            guna2HtmlLabel2.Text = "Status :";
            // 
            // guna2CircleButton1
            // 
            guna2CircleButton1.BackColor = Color.FromArgb(250, 181, 211);
            guna2CircleButton1.DisabledState.BorderColor = Color.DarkGray;
            guna2CircleButton1.DisabledState.CustomBorderColor = Color.DarkGray;
            guna2CircleButton1.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            guna2CircleButton1.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            guna2CircleButton1.FillColor = Color.Red;
            guna2CircleButton1.Font = new Font("Segoe UI", 9F);
            guna2CircleButton1.ForeColor = Color.White;
            guna2CircleButton1.Location = new Point(982, 1);
            guna2CircleButton1.Name = "guna2CircleButton1";
            guna2CircleButton1.ShadowDecoration.CustomizableEdges = customizableEdges5;
            guna2CircleButton1.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            guna2CircleButton1.Size = new Size(37, 27);
            guna2CircleButton1.TabIndex = 5;
            guna2CircleButton1.Text = "X";
            guna2CircleButton1.Click += guna2CircleButton1_Click;
            // 
            // frmPedidos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1016, 532);
            Controls.Add(guna2CircleButton1);
            Controls.Add(txtStatus);
            Controls.Add(guna2HtmlLabel2);
            Controls.Add(guna2HtmlLabel1);
            Controls.Add(dgPedidos);
            Controls.Add(txtDataPedido);
            Controls.Add(pictureBox1);
            Name = "frmPedidos";
            Text = "frmPedidos";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgPedidos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private DateTimePicker txtDataPedido;
        private Guna.UI2.WinForms.Guna2DataGridView dgPedidos;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2TextBox txtStatus;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2CircleButton guna2CircleButton1;
    }
}