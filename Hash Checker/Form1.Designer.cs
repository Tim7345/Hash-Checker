namespace Hash_Checker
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
            lblSelectFile = new Label();
            btnChooseFile = new Button();
            txtFilePath = new TextBox();
            label1 = new Label();
            txtCalculatedHash = new TextBox();
            btnCopyHash = new Button();
            label2 = new Label();
            label3 = new Label();
            txtExpectedHash = new TextBox();
            label4 = new Label();
            btnCompare = new Button();
            lblResult = new Label();
            lblResultTitle = new Label();
            SuspendLayout();
            // 
            // lblSelectFile
            // 
            lblSelectFile.AutoSize = true;
            lblSelectFile.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSelectFile.Location = new Point(30, 30);
            lblSelectFile.Name = "lblSelectFile";
            lblSelectFile.Size = new Size(105, 20);
            lblSelectFile.TabIndex = 0;
            lblSelectFile.Text = "1. Select a file";
            // 
            // btnChooseFile
            // 
            btnChooseFile.Location = new Point(30, 70);
            btnChooseFile.Name = "btnChooseFile";
            btnChooseFile.Size = new Size(150, 35);
            btnChooseFile.TabIndex = 1;
            btnChooseFile.Text = "Choose File";
            btnChooseFile.UseVisualStyleBackColor = true;
            btnChooseFile.Click += btnChooseFile_Click;
            // 
            // txtFilePath
            // 
            txtFilePath.Location = new Point(200, 73);
            txtFilePath.Name = "txtFilePath";
            txtFilePath.ReadOnly = true;
            txtFilePath.Size = new Size(630, 23);
            txtFilePath.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label1.Location = new Point(30, 135);
            label1.Name = "label1";
            label1.Size = new Size(198, 20);
            label1.TabIndex = 3;
            label1.Text = "2. Calculated SHA256 Hash";
            // 
            // txtCalculatedHash
            // 
            txtCalculatedHash.Location = new Point(30, 175);
            txtCalculatedHash.Multiline = true;
            txtCalculatedHash.Name = "txtCalculatedHash";
            txtCalculatedHash.ReadOnly = true;
            txtCalculatedHash.Size = new Size(760, 35);
            txtCalculatedHash.TabIndex = 4;
            // 
            // btnCopyHash
            // 
            btnCopyHash.Location = new Point(812, 168);
            btnCopyHash.Name = "btnCopyHash";
            btnCopyHash.Size = new Size(60, 35);
            btnCopyHash.TabIndex = 5;
            btnCopyHash.Text = "Copy";
            btnCopyHash.UseVisualStyleBackColor = true;
            btnCopyHash.Click += btnCopyHash_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 220);
            label2.Name = "label2";
            label2.Size = new Size(225, 15);
            label2.TabIndex = 6;
            label2.Text = "This the SHA256 Hash of the selected file.";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(30, 270);
            label3.Name = "label3";
            label3.Size = new Size(189, 20);
            label3.TabIndex = 7;
            label3.Text = "3. Expected SHA256 Hash";
            // 
            // txtExpectedHash
            // 
            txtExpectedHash.Location = new Point(30, 310);
            txtExpectedHash.Multiline = true;
            txtExpectedHash.Name = "txtExpectedHash";
            txtExpectedHash.Size = new Size(835, 70);
            txtExpectedHash.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(30, 390);
            label4.Name = "label4";
            label4.Size = new Size(206, 15);
            label4.TabIndex = 9;
            label4.Text = "Paste the expected SHA256 hash here.";
            // 
            // btnCompare
            // 
            btnCompare.Location = new Point(330, 430);
            btnCompare.Name = "btnCompare";
            btnCompare.Size = new Size(220, 45);
            btnCompare.TabIndex = 10;
            btnCompare.Text = "Compare Hashes";
            btnCompare.UseVisualStyleBackColor = true;
            btnCompare.Click += btnCompare_Click;
            // 
            // lblResult
            // 
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.Location = new Point(150, 500);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(710, 45);
            lblResult.TabIndex = 11;
            lblResult.Text = "Choose a file and compare hashes to see the result.";
            lblResult.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblResultTitle
            // 
            lblResultTitle.AutoSize = true;
            lblResultTitle.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultTitle.Location = new Point(30, 505);
            lblResultTitle.Name = "lblResultTitle";
            lblResultTitle.Size = new Size(53, 20);
            lblResultTitle.TabIndex = 12;
            lblResultTitle.Text = "Result";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 561);
            Controls.Add(lblResultTitle);
            Controls.Add(lblResult);
            Controls.Add(btnCompare);
            Controls.Add(label4);
            Controls.Add(txtExpectedHash);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnCopyHash);
            Controls.Add(txtCalculatedHash);
            Controls.Add(label1);
            Controls.Add(txtFilePath);
            Controls.Add(btnChooseFile);
            Controls.Add(lblSelectFile);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SHA256 Hash Checker";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSelectFile;
        private Button btnChooseFile;
        private TextBox txtFilePath;
        private Label label1;
        private TextBox txtCalculatedHash;
        private Button btnCopyHash;
        private Label label2;
        private Label label3;
        private TextBox txtExpectedHash;
        private Label label4;
        private Button btnCompare;
        private Label lblResult;
        private Label lblResultTitle;
    }
}
