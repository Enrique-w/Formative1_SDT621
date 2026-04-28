namespace Formative_SecBQuestion2
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            txtName = new TextBox();
            txtID = new TextBox();
            cmbCitizenship = new ComboBox();
            btnValidate = new Button();
            btnGenerate = new Button();
            txtOutput = new TextBox();
            lblValidate = new Label();
            txtEnter = new TextBox();
            txtChoose = new TextBox();
            txtENTERID = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.DarkSalmon;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(2, -1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(321, 492);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(392, 37);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(437, 53);
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // txtName
            // 
            txtName.Location = new Point(532, 136);
            txtName.Name = "txtName";
            txtName.Size = new Size(297, 27);
            txtName.TabIndex = 2;
            // 
            // txtID
            // 
            txtID.Location = new Point(535, 200);
            txtID.Name = "txtID";
            txtID.Size = new Size(294, 27);
            txtID.TabIndex = 3;
            // 
            // cmbCitizenship
            // 
            cmbCitizenship.FormattingEnabled = true;
            cmbCitizenship.Items.AddRange(new object[] { "Citizen", "Permanent Resident", "Visitor" });
            cmbCitizenship.Location = new Point(532, 267);
            cmbCitizenship.Name = "cmbCitizenship";
            cmbCitizenship.Size = new Size(297, 28);
            cmbCitizenship.TabIndex = 4;
            // 
            // btnValidate
            // 
            btnValidate.BackColor = Color.Lime;
            btnValidate.Location = new Point(619, 321);
            btnValidate.Name = "btnValidate";
            btnValidate.Size = new Size(149, 29);
            btnValidate.TabIndex = 5;
            btnValidate.Text = "Validate ID";
            btnValidate.UseVisualStyleBackColor = false;
            btnValidate.Click += btnValidate_Click;
            // 
            // btnGenerate
            // 
            btnGenerate.BackColor = Color.Lime;
            btnGenerate.Location = new Point(619, 606);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(149, 29);
            btnGenerate.TabIndex = 6;
            btnGenerate.Text = "Generate Profile";
            btnGenerate.UseVisualStyleBackColor = false;
            btnGenerate.Click += btnGenerateProfile_Click;
            // 
            // txtOutput
            // 
            txtOutput.BorderStyle = BorderStyle.None;
            txtOutput.Location = new Point(560, 407);
            txtOutput.Multiline = true;
            txtOutput.Name = "txtOutput";
            txtOutput.Size = new Size(259, 130);
            txtOutput.TabIndex = 7;
            // 
            // lblValidate
            // 
            lblValidate.AutoSize = true;
            lblValidate.Location = new Point(560, 365);
            lblValidate.Name = "lblValidate";
            lblValidate.Size = new Size(50, 20);
            lblValidate.TabIndex = 8;
            lblValidate.Text = "label1";
            // 
            // txtEnter
            // 
            txtEnter.BackColor = Color.LightSalmon;
            txtEnter.BorderStyle = BorderStyle.None;
            txtEnter.Location = new Point(350, 143);
            txtEnter.Name = "txtEnter";
            txtEnter.Size = new Size(166, 20);
            txtEnter.TabIndex = 9;
            txtEnter.Text = "Enter Your Name:";
            // 
            // txtChoose
            // 
            txtChoose.BackColor = Color.LightSalmon;
            txtChoose.BorderStyle = BorderStyle.None;
            txtChoose.Location = new Point(350, 275);
            txtChoose.Name = "txtChoose";
            txtChoose.Size = new Size(166, 20);
            txtChoose.TabIndex = 10;
            txtChoose.Text = "Choose Your Citizenship:";
            // 
            // txtENTERID
            // 
            txtENTERID.BackColor = Color.LightSalmon;
            txtENTERID.BorderStyle = BorderStyle.None;
            txtENTERID.Location = new Point(350, 207);
            txtENTERID.Name = "txtENTERID";
            txtENTERID.Size = new Size(166, 20);
            txtENTERID.TabIndex = 11;
            txtENTERID.Text = "Enter Your ID:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSalmon;
            ClientSize = new Size(938, 658);
            Controls.Add(txtENTERID);
            Controls.Add(txtChoose);
            Controls.Add(txtEnter);
            Controls.Add(lblValidate);
            Controls.Add(txtOutput);
            Controls.Add(btnGenerate);
            Controls.Add(btnValidate);
            Controls.Add(cmbCitizenship);
            Controls.Add(txtID);
            Controls.Add(txtName);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private TextBox txtName;
        private TextBox txtID;
        private ComboBox cmbCitizenship;
        private Button btnValidate;
        private Button btnGenerate;
        private TextBox txtOutput;
        private Label lblValidate;
        private TextBox txtEnter;
        private TextBox txtChoose;
        private TextBox txtENTERID;
    }
}
