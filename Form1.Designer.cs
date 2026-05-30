namespace WinFormsApp4
{
    partial class frmAuto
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAuto));
            label1 = new Label();
            txtSum = new TextBox();
            label2 = new Label();
            label3 = new Label();
            cmbBenz = new ComboBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            lblLitr = new Label();
            lblPrice = new Label();
            btnCalc = new Button();
            btnExit = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(38, 27);
            label1.Name = "label1";
            label1.Size = new Size(50, 21);
            label1.TabIndex = 0;
            label1.Text = "Сума:";
            // 
            // txtSum
            // 
            txtSum.Location = new Point(94, 24);
            txtSum.Name = "txtSum";
            txtSum.Size = new Size(224, 29);
            txtSum.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(324, 27);
            label2.Name = "label2";
            label2.Size = new Size(36, 21);
            label2.TabIndex = 2;
            label2.Text = "Грн";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 72);
            label3.Name = "label3";
            label3.Size = new Size(63, 21);
            label3.TabIndex = 3;
            label3.Text = "Паливо";
            label3.Click += label3_Click;
            // 
            // cmbBenz
            // 
            cmbBenz.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBenz.FormattingEnabled = true;
            cmbBenz.Location = new Point(94, 72);
            cmbBenz.Name = "cmbBenz";
            cmbBenz.Size = new Size(121, 29);
            cmbBenz.TabIndex = 4;
            cmbBenz.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(38, 131);
            label4.Name = "label4";
            label4.Size = new Size(46, 21);
            label4.TabIndex = 5;
            label4.Text = "Ціна:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(222, 131);
            label5.Name = "label5";
            label5.Size = new Size(51, 21);
            label5.TabIndex = 6;
            label5.Text = "грн/Л";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(32, 178);
            label6.Name = "label6";
            label6.Size = new Size(56, 21);
            label6.TabIndex = 7;
            label6.Text = "Літрів:";
            // 
            // lblLitr
            // 
            lblLitr.AutoSize = true;
            lblLitr.Location = new Point(122, 178);
            lblLitr.Name = "lblLitr";
            lblLitr.Size = new Size(31, 21);
            lblLitr.TabIndex = 8;
            lblLitr.Text = "0,0";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(122, 131);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(40, 21);
            lblPrice.TabIndex = 9;
            lblPrice.Text = "0,00";
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(36, 248);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(102, 34);
            btnCalc.TabIndex = 10;
            btnCalc.Text = "Розрахунок";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(255, 325);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(97, 27);
            btnExit.TabIndex = 11;
            btnExit.Text = "Вихід";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(206, 155);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(323, 164);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // frmAuto
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(540, 364);
            Controls.Add(pictureBox1);
            Controls.Add(btnExit);
            Controls.Add(btnCalc);
            Controls.Add(lblPrice);
            Controls.Add(lblLitr);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(cmbBenz);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtSum);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Margin = new Padding(4);
            Name = "frmAuto";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Автозаправка";
            Load += frmAuto_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtSum;
        private Label label2;
        private Label label3;
        private ComboBox cmbBenz;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label lblLitr;
        private Label lblPrice;
        private Button btnCalc;
        private Button btnExit;
        private PictureBox pictureBox1;
    }
}
