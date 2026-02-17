namespace Lab03_OOP
{
    partial class Form1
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
            groupBox1 = new GroupBox();
            rbFuzzy = new RadioButton();
            rbComplex = new RadioButton();
            lblFirstA = new Label();
            lblFirstB = new Label();
            txtA1 = new TextBox();
            txtB1 = new TextBox();
            txtB2 = new TextBox();
            txtA2 = new TextBox();
            lblSecondB = new Label();
            lblSecondA = new Label();
            cmbOperation = new ComboBox();
            btnCalc = new Button();
            lblResult = new Label();
            btnClear = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbFuzzy);
            groupBox1.Controls.Add(rbComplex);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(250, 95);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // rbFuzzy
            // 
            rbFuzzy.AutoSize = true;
            rbFuzzy.Location = new Point(6, 56);
            rbFuzzy.Name = "rbFuzzy";
            rbFuzzy.Size = new Size(122, 24);
            rbFuzzy.TabIndex = 1;
            rbFuzzy.Text = "Нечіткі числа";
            rbFuzzy.UseVisualStyleBackColor = true;
            rbFuzzy.CheckedChanged += rbFuzzy_CheckedChanged;
            // 
            // rbComplex
            // 
            rbComplex.AutoSize = true;
            rbComplex.Checked = true;
            rbComplex.Location = new Point(6, 26);
            rbComplex.Name = "rbComplex";
            rbComplex.Size = new Size(155, 24);
            rbComplex.TabIndex = 1;
            rbComplex.TabStop = true;
            rbComplex.Text = "Комплексні числа";
            rbComplex.UseVisualStyleBackColor = true;
            rbComplex.CheckedChanged += rbComplex_CheckedChanged;
            // 
            // lblFirstA
            // 
            lblFirstA.AutoSize = true;
            lblFirstA.Location = new Point(12, 122);
            lblFirstA.Name = "lblFirstA";
            lblFirstA.Size = new Size(92, 20);
            lblFirstA.TabIndex = 1;
            lblFirstA.Text = "Дійсна част.";
            // 
            // lblFirstB
            // 
            lblFirstB.AutoSize = true;
            lblFirstB.Location = new Point(12, 156);
            lblFirstB.Name = "lblFirstB";
            lblFirstB.Size = new Size(87, 20);
            lblFirstB.TabIndex = 2;
            lblFirstB.Text = "Уявна част.";
            // 
            // txtA1
            // 
            txtA1.Location = new Point(137, 119);
            txtA1.Name = "txtA1";
            txtA1.Size = new Size(125, 27);
            txtA1.TabIndex = 3;
            // 
            // txtB1
            // 
            txtB1.Location = new Point(137, 153);
            txtB1.Name = "txtB1";
            txtB1.Size = new Size(125, 27);
            txtB1.TabIndex = 4;
            // 
            // txtB2
            // 
            txtB2.Location = new Point(474, 156);
            txtB2.Name = "txtB2";
            txtB2.Size = new Size(125, 27);
            txtB2.TabIndex = 8;
            // 
            // txtA2
            // 
            txtA2.Location = new Point(474, 122);
            txtA2.Name = "txtA2";
            txtA2.Size = new Size(125, 27);
            txtA2.TabIndex = 7;
            // 
            // lblSecondB
            // 
            lblSecondB.AutoSize = true;
            lblSecondB.Location = new Point(349, 159);
            lblSecondB.Name = "lblSecondB";
            lblSecondB.Size = new Size(87, 20);
            lblSecondB.TabIndex = 6;
            lblSecondB.Text = "Уявна част.";
            // 
            // lblSecondA
            // 
            lblSecondA.AutoSize = true;
            lblSecondA.Location = new Point(349, 125);
            lblSecondA.Name = "lblSecondA";
            lblSecondA.Size = new Size(92, 20);
            lblSecondA.TabIndex = 5;
            lblSecondA.Text = "Дійсна част.";
            // 
            // cmbOperation
            // 
            cmbOperation.FormattingEnabled = true;
            cmbOperation.Items.AddRange(new object[] { "+", "-", "*", "/" });
            cmbOperation.Location = new Point(12, 205);
            cmbOperation.Name = "cmbOperation";
            cmbOperation.Size = new Size(151, 28);
            cmbOperation.TabIndex = 9;
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(12, 285);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(94, 29);
            btnCalc.TabIndex = 10;
            btnCalc.Text = "Обчислити";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(221, 289);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(78, 20);
            lblResult.TabIndex = 11;
            lblResult.Text = "Результат:";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(112, 285);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 12;
            btnClear.Text = "Очистити";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnClear);
            Controls.Add(lblResult);
            Controls.Add(btnCalc);
            Controls.Add(cmbOperation);
            Controls.Add(txtB2);
            Controls.Add(txtA2);
            Controls.Add(lblSecondB);
            Controls.Add(lblSecondA);
            Controls.Add(txtB1);
            Controls.Add(txtA1);
            Controls.Add(lblFirstB);
            Controls.Add(lblFirstA);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private RadioButton rbFuzzy;
        private RadioButton rbComplex;
        private Label lblFirstA;
        private Label lblFirstB;
        private TextBox txtA1;
        private TextBox txtB1;
        private TextBox txtB2;
        private TextBox txtA2;
        private Label lblSecondB;
        private Label lblSecondA;
        private ComboBox cmbOperation;
        private Button btnCalc;
        private Label lblResult;
        private Button btnClear;
    }
}