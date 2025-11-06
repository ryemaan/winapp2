
namespace Win1
{
    partial class frmcalc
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
            summbtn = new Button();
            num1txt = new TextBox();
            num2txt = new TextBox();
            num1lbl = new Label();
            num2lbl = new Label();
            num3txt = new TextBox();
            label1 = new Label();
            subtractionbtn = new Button();
            multiplicationbtn = new Button();
            divisionbtn = new Button();
            SuspendLayout();
            // 
            // summbtn
            // 
            summbtn.Location = new Point(345, 313);
            summbtn.Name = "summbtn";
            summbtn.Size = new Size(88, 23);
            summbtn.TabIndex = 0;
            summbtn.Text = "Сложить";
            summbtn.UseVisualStyleBackColor = true;
            summbtn.Click += summbtn_Click;
            // 
            // num1txt
            // 
            num1txt.Location = new Point(345, 210);
            num1txt.Name = "num1txt";
            num1txt.Size = new Size(100, 23);
            num1txt.TabIndex = 1;
            num1txt.TextChanged += num1txt_TextChanged;
            // 
            // num2txt
            // 
            num2txt.Location = new Point(345, 266);
            num2txt.Name = "num2txt";
            num2txt.Size = new Size(100, 23);
            num2txt.TabIndex = 2;
            num2txt.TextChanged += textBox2_TextChanged;
            // 
            // num1lbl
            // 
            num1lbl.AutoSize = true;
            num1lbl.Location = new Point(256, 213);
            num1lbl.Name = "num1lbl";
            num1lbl.Size = new Size(85, 15);
            num1lbl.TabIndex = 3;
            num1lbl.Text = "Первое число";
            num1lbl.Click += label1_Click;
            // 
            // num2lbl
            // 
            num2lbl.AutoSize = true;
            num2lbl.Location = new Point(256, 269);
            num2lbl.Name = "num2lbl";
            num2lbl.Size = new Size(83, 15);
            num2lbl.TabIndex = 4;
            num2lbl.Text = "Второе число";
            num2lbl.Click += num2lbl_Click;
            // 
            // num3txt
            // 
            num3txt.Location = new Point(596, 237);
            num3txt.Name = "num3txt";
            num3txt.Size = new Size(100, 23);
            num3txt.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(617, 210);
            label1.Name = "label1";
            label1.Size = new Size(60, 15);
            label1.TabIndex = 6;
            label1.Text = "Результат";
            // 
            // subtractionbtn
            // 
            subtractionbtn.Location = new Point(439, 313);
            subtractionbtn.Name = "subtractionbtn";
            subtractionbtn.Size = new Size(93, 23);
            subtractionbtn.TabIndex = 7;
            subtractionbtn.Text = "Вычитание";
            subtractionbtn.UseVisualStyleBackColor = true;
            subtractionbtn.Click += substractionbtn_Click;
            // 
            // multiplicationbtn
            // 
            multiplicationbtn.Location = new Point(345, 352);
            multiplicationbtn.Name = "multiplicationbtn";
            multiplicationbtn.Size = new Size(88, 23);
            multiplicationbtn.TabIndex = 8;
            multiplicationbtn.Text = "Умножение";
            multiplicationbtn.UseVisualStyleBackColor = true;
            multiplicationbtn.Click += multiplicationbtn_Click;
            // 
            // divisionbtn
            // 
            divisionbtn.Location = new Point(439, 352);
            divisionbtn.Name = "divisionbtn";
            divisionbtn.Size = new Size(93, 23);
            divisionbtn.TabIndex = 9;
            divisionbtn.Text = "Деление";
            divisionbtn.UseVisualStyleBackColor = true;
            divisionbtn.Click += divisionbtn_Click;
            // 
            // frmcalc
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(divisionbtn);
            Controls.Add(multiplicationbtn);
            Controls.Add(subtractionbtn);
            Controls.Add(label1);
            Controls.Add(num3txt);
            Controls.Add(num2lbl);
            Controls.Add(num1lbl);
            Controls.Add(num2txt);
            Controls.Add(num1txt);
            Controls.Add(summbtn);
            MdiChildrenMinimizedAnchorBottom = false;
            Name = "frmcalc";
            Text = "frmtest";
            Load += frmtest_Load;
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        private Button summbtn;
        private TextBox num1txt;
        private TextBox num2txt;
        private Label num1lbl;
        private Label num2lbl;
        private TextBox num3txt;
        private Label label1;
        private Button subtractionbtn;
        private Button multiplicationbtn;
        private Button divisionbtn;
    }
}