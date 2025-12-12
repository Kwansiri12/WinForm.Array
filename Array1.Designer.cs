namespace WinForm.Array
{
    partial class Array1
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
            textBox1 = new TextBox();
            label1 = new Label();
            button1 = new Button();
            lblCount = new Label();
            lblSum = new Label();
            lblAverage = new Label();
            lblLow = new Label();
            lblHigh = new Label();
            lblArray = new Button();
            textBox2 = new TextBox();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(44, 70);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ScrollBars = ScrollBars.Vertical;
            textBox1.Size = new Size(255, 534);
            textBox1.TabIndex = 0;
            textBox1.TextAlign = HorizontalAlignment.Center;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(83, 25);
            label1.Name = "label1";
            label1.Size = new Size(148, 28);
            label1.TabIndex = 1;
            label1.Text = "กรอกข้อมูลตัวเลข";
            // 
            // button1
            // 
            button1.BackColor = Color.PaleTurquoise;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(322, 97);
            button1.Name = "button1";
            button1.Size = new Size(132, 68);
            button1.TabIndex = 2;
            button1.Text = "ประมวลผล";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCount.Location = new Point(322, 179);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(109, 28);
            lblCount.TabIndex = 3;
            lblCount.Text = "จำนวนข้อมูล";
            // 
            // lblSum
            // 
            lblSum.AutoSize = true;
            lblSum.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSum.Location = new Point(322, 232);
            lblSum.Name = "lblSum";
            lblSum.Size = new Size(64, 28);
            lblSum.TabIndex = 4;
            lblSum.Text = "ผลรวม";
            // 
            // lblAverage
            // 
            lblAverage.AutoSize = true;
            lblAverage.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAverage.Location = new Point(322, 286);
            lblAverage.Name = "lblAverage";
            lblAverage.Size = new Size(71, 28);
            lblAverage.TabIndex = 5;
            lblAverage.Text = "ค่าเฉลี่ย";
            // 
            // lblLow
            // 
            lblLow.AutoSize = true;
            lblLow.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLow.Location = new Point(322, 336);
            lblLow.Name = "lblLow";
            lblLow.Size = new Size(77, 28);
            lblLow.TabIndex = 6;
            lblLow.Text = "ค่าต่ำสุด";
            // 
            // lblHigh
            // 
            lblHigh.AutoSize = true;
            lblHigh.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHigh.Location = new Point(324, 387);
            lblHigh.Name = "lblHigh";
            lblHigh.Size = new Size(75, 28);
            lblHigh.TabIndex = 7;
            lblHigh.Text = "ค่าสูงสุด";
            // 
            // lblArray
            // 
            lblArray.BackColor = Color.FromArgb(255, 224, 192);
            lblArray.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblArray.Location = new Point(699, 64);
            lblArray.Name = "lblArray";
            lblArray.Size = new Size(189, 60);
            lblArray.TabIndex = 8;
            lblArray.Text = "ทดสอบ Array 2มิติ";
            lblArray.UseVisualStyleBackColor = false;
            lblArray.Click += lblArray_Click;
            // 
            // textBox2
            // 
            textBox2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBox2.Location = new Point(568, 130);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(437, 234);
            textBox2.TabIndex = 9;
            // 
            // Array1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 192);
            ClientSize = new Size(1017, 616);
            Controls.Add(textBox2);
            Controls.Add(lblArray);
            Controls.Add(lblHigh);
            Controls.Add(lblLow);
            Controls.Add(lblAverage);
            Controls.Add(lblSum);
            Controls.Add(lblCount);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Name = "Array1";
            Text = "ทดสอบการใช้งาน Array";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Label label1;
        private Button button1;
        private Label lblCount;
        private Label lblSum;
        private Label lblAverage;
        private Label lblLow;
        private Label lblHigh;
        private Button lblArray;
        private TextBox textBox2;
    }
}
