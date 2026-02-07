namespace Calculator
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
            flowLayoutPanel1 = new FlowLayoutPanel();
            btnClear = new Button();
            btnBack = new Button();
            button19 = new Button();
            button20 = new Button();
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btnMultiply = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btnMinus = new Button();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btnAdd = new Button();
            btnChangeSign = new Button();
            btn0 = new Button();
            btnDot = new Button();
            btnDivide = new Button();
            btnEqual = new Button();
            tbResults = new TextBox();
            tbCalculate = new TextBox();
            tbHistory = new TextBox();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(btnClear);
            flowLayoutPanel1.Controls.Add(btnBack);
            flowLayoutPanel1.Controls.Add(button19);
            flowLayoutPanel1.Controls.Add(button20);
            flowLayoutPanel1.Controls.Add(btn7);
            flowLayoutPanel1.Controls.Add(btn8);
            flowLayoutPanel1.Controls.Add(btn9);
            flowLayoutPanel1.Controls.Add(btnMultiply);
            flowLayoutPanel1.Controls.Add(btn4);
            flowLayoutPanel1.Controls.Add(btn5);
            flowLayoutPanel1.Controls.Add(btn6);
            flowLayoutPanel1.Controls.Add(btnMinus);
            flowLayoutPanel1.Controls.Add(btn1);
            flowLayoutPanel1.Controls.Add(btn2);
            flowLayoutPanel1.Controls.Add(btn3);
            flowLayoutPanel1.Controls.Add(btnAdd);
            flowLayoutPanel1.Controls.Add(btnChangeSign);
            flowLayoutPanel1.Controls.Add(btn0);
            flowLayoutPanel1.Controls.Add(btnDot);
            flowLayoutPanel1.Controls.Add(btnDivide);
            flowLayoutPanel1.Controls.Add(btnEqual);
            flowLayoutPanel1.Location = new Point(12, 189);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(449, 480);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Crimson;
            btnClear.Location = new Point(3, 3);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(104, 72);
            btnClear.TabIndex = 16;
            btnClear.Text = "C";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(113, 3);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(104, 72);
            btnBack.TabIndex = 17;
            btnBack.Text = "BACK";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // button19
            // 
            button19.BackColor = SystemColors.ControlDarkDark;
            button19.FlatStyle = FlatStyle.Flat;
            button19.ForeColor = SystemColors.ControlDarkDark;
            button19.Location = new Point(223, 3);
            button19.Name = "button19";
            button19.Size = new Size(104, 72);
            button19.TabIndex = 18;
            button19.Text = "(";
            button19.UseVisualStyleBackColor = false;
            // 
            // button20
            // 
            button20.BackColor = SystemColors.ControlDarkDark;
            button20.FlatStyle = FlatStyle.Flat;
            button20.ForeColor = SystemColors.ControlDarkDark;
            button20.Location = new Point(333, 3);
            button20.Name = "button20";
            button20.Size = new Size(104, 72);
            button20.TabIndex = 19;
            button20.Text = ")";
            button20.UseVisualStyleBackColor = false;
            // 
            // btn7
            // 
            btn7.Location = new Point(3, 81);
            btn7.Name = "btn7";
            btn7.Size = new Size(104, 72);
            btn7.TabIndex = 20;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            btn7.Click += NumberButton_Click;
            // 
            // btn8
            // 
            btn8.Location = new Point(113, 81);
            btn8.Name = "btn8";
            btn8.Size = new Size(104, 72);
            btn8.TabIndex = 21;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            btn8.Click += NumberButton_Click;
            // 
            // btn9
            // 
            btn9.Location = new Point(223, 81);
            btn9.Name = "btn9";
            btn9.Size = new Size(104, 72);
            btn9.TabIndex = 0;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            btn9.Click += NumberButton_Click;
            // 
            // btnMultiply
            // 
            btnMultiply.BackColor = SystemColors.HotTrack;
            btnMultiply.Location = new Point(333, 81);
            btnMultiply.Name = "btnMultiply";
            btnMultiply.Size = new Size(104, 72);
            btnMultiply.TabIndex = 1;
            btnMultiply.Text = "X";
            btnMultiply.UseVisualStyleBackColor = false;
            btnMultiply.Click += OperatorBtn_Click;
            btnMultiply.Validating += button19_Validating;
            // 
            // btn4
            // 
            btn4.Location = new Point(3, 159);
            btn4.Name = "btn4";
            btn4.Size = new Size(104, 72);
            btn4.TabIndex = 2;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            btn4.Click += NumberButton_Click;
            // 
            // btn5
            // 
            btn5.Location = new Point(113, 159);
            btn5.Name = "btn5";
            btn5.Size = new Size(104, 72);
            btn5.TabIndex = 3;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            btn5.Click += NumberButton_Click;
            // 
            // btn6
            // 
            btn6.Location = new Point(223, 159);
            btn6.Name = "btn6";
            btn6.Size = new Size(104, 72);
            btn6.TabIndex = 4;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            btn6.Click += NumberButton_Click;
            // 
            // btnMinus
            // 
            btnMinus.BackColor = SystemColors.HotTrack;
            btnMinus.Location = new Point(333, 159);
            btnMinus.Name = "btnMinus";
            btnMinus.Size = new Size(104, 72);
            btnMinus.TabIndex = 5;
            btnMinus.Text = "-";
            btnMinus.UseVisualStyleBackColor = false;
            btnMinus.Click += OperatorBtn_Click;
            // 
            // btn1
            // 
            btn1.Location = new Point(3, 237);
            btn1.Name = "btn1";
            btn1.Size = new Size(104, 72);
            btn1.TabIndex = 6;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += NumberButton_Click;
            // 
            // btn2
            // 
            btn2.Location = new Point(113, 237);
            btn2.Name = "btn2";
            btn2.Size = new Size(104, 72);
            btn2.TabIndex = 2;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += NumberButton_Click;
            // 
            // btn3
            // 
            btn3.Location = new Point(223, 237);
            btn3.Name = "btn3";
            btn3.Size = new Size(104, 72);
            btn3.TabIndex = 8;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += NumberButton_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.HotTrack;
            btnAdd.Location = new Point(333, 237);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(104, 72);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += OperatorBtn_Click;
            btnAdd.Validating += button19_Validating;
            // 
            // btnChangeSign
            // 
            btnChangeSign.BackColor = SystemColors.ActiveCaptionText;
            btnChangeSign.ForeColor = SystemColors.ControlLight;
            btnChangeSign.Location = new Point(3, 315);
            btnChangeSign.Name = "btnChangeSign";
            btnChangeSign.Size = new Size(104, 72);
            btnChangeSign.TabIndex = 10;
            btnChangeSign.Text = "+/-";
            btnChangeSign.UseVisualStyleBackColor = false;
            // 
            // btn0
            // 
            btn0.Location = new Point(113, 315);
            btn0.Name = "btn0";
            btn0.Size = new Size(104, 72);
            btn0.TabIndex = 11;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            btn0.Click += NumberButton_Click;
            // 
            // btnDot
            // 
            btnDot.BackColor = SystemColors.ActiveCaptionText;
            btnDot.ForeColor = SystemColors.ControlLight;
            btnDot.Location = new Point(223, 315);
            btnDot.Name = "btnDot";
            btnDot.Size = new Size(104, 72);
            btnDot.TabIndex = 12;
            btnDot.Text = ".";
            btnDot.UseVisualStyleBackColor = false;
            btnDot.Click += NumberButton_Click;
            // 
            // btnDivide
            // 
            btnDivide.BackColor = SystemColors.HotTrack;
            btnDivide.Location = new Point(333, 315);
            btnDivide.Name = "btnDivide";
            btnDivide.Size = new Size(104, 72);
            btnDivide.TabIndex = 22;
            btnDivide.Text = "\\";
            btnDivide.UseVisualStyleBackColor = false;
            btnDivide.Click += OperatorBtn_Click;
            // 
            // btnEqual
            // 
            btnEqual.BackColor = SystemColors.HotTrack;
            btnEqual.Location = new Point(3, 393);
            btnEqual.Name = "btnEqual";
            btnEqual.Size = new Size(104, 72);
            btnEqual.TabIndex = 13;
            btnEqual.Text = "=";
            btnEqual.UseVisualStyleBackColor = false;
            btnEqual.Click += EqualBtn_Clicked;
            // 
            // tbResults
            // 
            tbResults.BackColor = Color.DimGray;
            tbResults.BorderStyle = BorderStyle.None;
            tbResults.Font = new Font("Showcard Gothic", 15.75F);
            tbResults.Location = new Point(15, 123);
            tbResults.Name = "tbResults";
            tbResults.ReadOnly = true;
            tbResults.Size = new Size(434, 26);
            tbResults.TabIndex = 1;
            tbResults.Text = "0";
            tbResults.TextAlign = HorizontalAlignment.Right;
            // 
            // tbCalculate
            // 
            tbCalculate.BackColor = Color.DimGray;
            tbCalculate.BorderStyle = BorderStyle.None;
            tbCalculate.Font = new Font("Showcard Gothic", 15.75F);
            tbCalculate.Location = new Point(15, 42);
            tbCalculate.Name = "tbCalculate";
            tbCalculate.ReadOnly = true;
            tbCalculate.Size = new Size(434, 26);
            tbCalculate.TabIndex = 2;
            tbCalculate.TextAlign = HorizontalAlignment.Right;
            tbCalculate.TextChanged += tbCalculate_TextChanged;
            // 
            // tbHistory
            // 
            tbHistory.BackColor = SystemColors.ControlDarkDark;
            tbHistory.BorderStyle = BorderStyle.None;
            tbHistory.Location = new Point(15, 11);
            tbHistory.Name = "tbHistory";
            tbHistory.ReadOnly = true;
            tbHistory.Size = new Size(434, 15);
            tbHistory.TabIndex = 3;
            tbHistory.TextAlign = HorizontalAlignment.Right;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(473, 681);
            Controls.Add(tbHistory);
            Controls.Add(tbCalculate);
            Controls.Add(tbResults);
            Controls.Add(flowLayoutPanel1);
            Font = new Font("Showcard Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Name = "Form1";
            Text = "Calculator";
            TransparencyKey = Color.FromArgb(255, 192, 128);
            flowLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
        private Button btn9;
        private Button btnMultiply;
        private Button btn4;
        private Button btn5;
        private Button btn6;
        private Button btnMinus;
        private Button btn1;
        private Button btnClear;
        private Button btnBack;
        private Button btn2;
        private Button btn3;
        private Button btnAdd;
        private Button btnChangeSign;
        private Button btn0;
        private Button btnDot;
        private Button btnEqual;
        private Button btn7;
        private Button btn8;
        private TextBox tbResults;
        private TextBox tbCalculate;
        private Button btnDivide;
        private TextBox tbHistory;
        private Button button19;
        private Button button20;
    }
}
