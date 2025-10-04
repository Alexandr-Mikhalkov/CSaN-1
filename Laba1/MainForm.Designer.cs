namespace Laba1
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            panel1 = new Panel();
            SubnetLabel = new Label();
            IPLabel = new Label();
            StatusBox = new RichTextBox();
            MACLabel = new Label();
            ScanBtn = new Button();
            InfoListView = new ListView();
            loadPictureBox = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)loadPictureBox).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(SubnetLabel);
            panel1.Controls.Add(IPLabel);
            panel1.Controls.Add(StatusBox);
            panel1.Controls.Add(MACLabel);
            panel1.Controls.Add(ScanBtn);
            panel1.Location = new Point(12, 328);
            panel1.Name = "panel1";
            panel1.Size = new Size(850, 270);
            panel1.TabIndex = 0;
            // 
            // SubnetLabel
            // 
            SubnetLabel.AutoSize = true;
            SubnetLabel.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            SubnetLabel.Location = new Point(13, 95);
            SubnetLabel.Name = "SubnetLabel";
            SubnetLabel.Size = new Size(143, 22);
            SubnetLabel.TabIndex = 6;
            SubnetLabel.Text = "Маска подсети:";
            // 
            // IPLabel
            // 
            IPLabel.AutoSize = true;
            IPLabel.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            IPLabel.Location = new Point(13, 55);
            IPLabel.Name = "IPLabel";
            IPLabel.Size = new Size(87, 22);
            IPLabel.TabIndex = 5;
            IPLabel.Text = "IP-адрес:";
            // 
            // StatusBox
            // 
            StatusBox.BackColor = SystemColors.Control;
            StatusBox.BorderStyle = BorderStyle.None;
            StatusBox.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            StatusBox.Location = new Point(13, 236);
            StatusBox.Name = "StatusBox";
            StatusBox.ReadOnly = true;
            StatusBox.Size = new Size(271, 34);
            StatusBox.TabIndex = 4;
            StatusBox.Text = "Состояние:";
            // 
            // MACLabel
            // 
            MACLabel.AutoSize = true;
            MACLabel.Font = new Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            MACLabel.Location = new Point(13, 15);
            MACLabel.Name = "MACLabel";
            MACLabel.Size = new Size(114, 22);
            MACLabel.TabIndex = 3;
            MACLabel.Text = "MAC-адрес:";
            // 
            // ScanBtn
            // 
            ScanBtn.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ScanBtn.Location = new Point(627, 196);
            ScanBtn.Name = "ScanBtn";
            ScanBtn.Size = new Size(220, 71);
            ScanBtn.TabIndex = 0;
            ScanBtn.Text = "Сканировать";
            ScanBtn.UseVisualStyleBackColor = true;
            ScanBtn.Click += ScanBtn_Click;
            // 
            // InfoListView
            // 
            InfoListView.Location = new Point(9, 12);
            InfoListView.Name = "InfoListView";
            InfoListView.Size = new Size(850, 310);
            InfoListView.TabIndex = 1;
            InfoListView.UseCompatibleStateImageBehavior = false;
            // 
            // loadPictureBox
            // 
            loadPictureBox.BackColor = SystemColors.Control;
            loadPictureBox.Image = (Image)resources.GetObject("loadPictureBox.Image");
            loadPictureBox.Location = new Point(388, 144);
            loadPictureBox.Name = "loadPictureBox";
            loadPictureBox.Size = new Size(75, 75);
            loadPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            loadPictureBox.TabIndex = 2;
            loadPictureBox.TabStop = false;
            loadPictureBox.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(874, 610);
            Controls.Add(loadPictureBox);
            Controls.Add(InfoListView);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Scanner";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)loadPictureBox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private ListView InfoListView;
        private Label MACLabel;
        private Button ScanBtn;
        private RichTextBox StatusBox;
        private PictureBox loadPictureBox;
        private Label SubnetLabel;
        private Label IPLabel;
    }
}
