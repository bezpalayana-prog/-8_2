namespace ЛАБ8_2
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
            cmdEnd_Click = new Button();
            button2 = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label1 = new Label();
            txtx = new TextBox();
            txta = new TextBox();
            txtc = new TextBox();
            SuspendLayout();
            // 
            // cmdEnd_Click
            // 
            cmdEnd_Click.Location = new Point(450, 273);
            cmdEnd_Click.Name = "cmdEnd_Click";
            cmdEnd_Click.Size = new Size(171, 61);
            cmdEnd_Click.TabIndex = 1;
            cmdEnd_Click.Text = " Завершити";
            cmdEnd_Click.UseVisualStyleBackColor = true;
            cmdEnd_Click.Click += cmdEnd_Click_Click;
            // 
            // button2
            // 
            button2.Location = new Point(193, 273);
            button2.Name = "button2";
            button2.Size = new Size(171, 61);
            button2.TabIndex = 2;
            button2.Text = "Обчислити";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label2
            // 
            label2.Location = new Point(183, 77);
            label2.Name = "label2";
            label2.Size = new Size(111, 41);
            label2.TabIndex = 3;
            label2.Text = "x =";
            // 
            // label3
            // 
            label3.Location = new Point(361, 77);
            label3.Name = "label3";
            label3.Size = new Size(111, 41);
            label3.TabIndex = 4;
            label3.Text = "a =";
            // 
            // label4
            // 
            label4.Location = new Point(536, 77);
            label4.Name = "label4";
            label4.Size = new Size(111, 41);
            label4.TabIndex = 5;
            label4.Text = "c =";
            // 
            // label1
            // 
            label1.BackColor = SystemColors.ControlDark;
            label1.Location = new Point(106, 41);
            label1.Name = "label1";
            label1.Size = new Size(585, 334);
            label1.TabIndex = 0;
            // 
            // txtx
            // 
            txtx.Location = new Point(183, 168);
            txtx.Multiline = true;
            txtx.Name = "txtx";
            txtx.Size = new Size(111, 34);
            txtx.TabIndex = 6;
            // 
            // txta
            // 
            txta.Location = new Point(361, 168);
            txta.Multiline = true;
            txta.Name = "txta";
            txta.Size = new Size(111, 34);
            txta.TabIndex = 7;
            // 
            // txtc
            // 
            txtc.Location = new Point(536, 168);
            txtc.Multiline = true;
            txtc.Name = "txtc";
            txtc.Size = new Size(111, 34);
            txtc.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtc);
            Controls.Add(txta);
            Controls.Add(txtx);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(button2);
            Controls.Add(cmdEnd_Click);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button cmdEnd_Click;
        private Button button2;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label1;
        private TextBox txtx;
        private TextBox txta;
        private TextBox txtc;
    }
}
