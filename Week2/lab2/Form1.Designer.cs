namespace lab2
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
            txtInput = new TextBox();
            btnCalculateFactorial = new Button();
            lblFactorialResult = new Label();
            txtInput2 = new TextBox();
            btnCalculateSum = new Button();
            lblSumResult = new Label();
            txtFibInput = new TextBox();
            btnCalculateFibonacci = new Button();
            lblFibResult = new Label();
            txtBase = new TextBox();
            txtExponent = new TextBox();
            btnCalculatePower = new Button();
            lblPowerResult = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // txtInput
            // 
            txtInput.Location = new Point(63, 76);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(265, 27);
            txtInput.TabIndex = 0;
            // 
            // btnCalculateFactorial
            // 
            btnCalculateFactorial.Location = new Point(125, 109);
            btnCalculateFactorial.Name = "btnCalculateFactorial";
            btnCalculateFactorial.Size = new Size(125, 26);
            btnCalculateFactorial.TabIndex = 1;
            btnCalculateFactorial.Text = "Click";
            btnCalculateFactorial.UseVisualStyleBackColor = true;
            btnCalculateFactorial.Click += btnCalculateFactorial_Click;
            // 
            // lblFactorialResult
            // 
            lblFactorialResult.AutoSize = true;
            lblFactorialResult.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblFactorialResult.Location = new Point(63, 146);
            lblFactorialResult.Name = "lblFactorialResult";
            lblFactorialResult.Size = new Size(63, 23);
            lblFactorialResult.TabIndex = 2;
            lblFactorialResult.Text = "Result:";
            lblFactorialResult.Click += lblFactorialResult_Click;
            // 
            // txtInput2
            // 
            txtInput2.Location = new Point(440, 73);
            txtInput2.Name = "txtInput2";
            txtInput2.Size = new Size(265, 27);
            txtInput2.TabIndex = 3;
            txtInput2.TextChanged += txtInput2_TextChanged;
            // 
            // btnCalculateSum
            // 
            btnCalculateSum.Location = new Point(517, 106);
            btnCalculateSum.Name = "btnCalculateSum";
            btnCalculateSum.Size = new Size(125, 29);
            btnCalculateSum.TabIndex = 4;
            btnCalculateSum.Text = "Click";
            btnCalculateSum.UseVisualStyleBackColor = true;
            btnCalculateSum.Click += btnCalculateSum_Click;
            // 
            // lblSumResult
            // 
            lblSumResult.AutoSize = true;
            lblSumResult.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSumResult.Location = new Point(440, 146);
            lblSumResult.Name = "lblSumResult";
            lblSumResult.Size = new Size(63, 23);
            lblSumResult.TabIndex = 5;
            lblSumResult.Text = "Result:";
            lblSumResult.Click += lblFactorialResult_Click;
            // 
            // txtFibInput
            // 
            txtFibInput.Location = new Point(63, 262);
            txtFibInput.Name = "txtFibInput";
            txtFibInput.Size = new Size(265, 27);
            txtFibInput.TabIndex = 6;
            // 
            // btnCalculateFibonacci
            // 
            btnCalculateFibonacci.Location = new Point(125, 295);
            btnCalculateFibonacci.Name = "btnCalculateFibonacci";
            btnCalculateFibonacci.Size = new Size(125, 29);
            btnCalculateFibonacci.TabIndex = 7;
            btnCalculateFibonacci.Text = "Click";
            btnCalculateFibonacci.UseVisualStyleBackColor = true;
            btnCalculateFibonacci.Click += btnCalculateFibonacci_Click;
            // 
            // lblFibResult
            // 
            lblFibResult.AutoSize = true;
            lblFibResult.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblFibResult.Location = new Point(63, 338);
            lblFibResult.Name = "lblFibResult";
            lblFibResult.Size = new Size(63, 23);
            lblFibResult.TabIndex = 8;
            lblFibResult.Text = "Result:";
            // 
            // txtBase
            // 
            txtBase.Location = new Point(440, 262);
            txtBase.Name = "txtBase";
            txtBase.Size = new Size(125, 27);
            txtBase.TabIndex = 9;
            // 
            // txtExponent
            // 
            txtExponent.Location = new Point(580, 262);
            txtExponent.Name = "txtExponent";
            txtExponent.Size = new Size(125, 27);
            txtExponent.TabIndex = 10;
            // 
            // btnCalculatePower
            // 
            btnCalculatePower.Location = new Point(517, 295);
            btnCalculatePower.Name = "btnCalculatePower";
            btnCalculatePower.Size = new Size(94, 29);
            btnCalculatePower.TabIndex = 11;
            btnCalculatePower.Text = "Click";
            btnCalculatePower.UseVisualStyleBackColor = true;
            btnCalculatePower.Click += btnCalculatePower_Click;
            // 
            // lblPowerResult
            // 
            lblPowerResult.AutoSize = true;
            lblPowerResult.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblPowerResult.Location = new Point(440, 338);
            lblPowerResult.Name = "lblPowerResult";
            lblPowerResult.Size = new Size(58, 20);
            lblPowerResult.TabIndex = 12;
            lblPowerResult.Text = "Result:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(63, 39);
            label1.Name = "label1";
            label1.Size = new Size(106, 31);
            label1.TabIndex = 13;
            label1.Text = "Factorial";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(440, 39);
            label2.Name = "label2";
            label2.Size = new Size(62, 31);
            label2.TabIndex = 14;
            label2.Text = "Sum";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(63, 228);
            label3.Name = "label3";
            label3.Size = new Size(116, 31);
            label3.TabIndex = 15;
            label3.Text = "Fibonacci";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(440, 228);
            label4.Name = "label4";
            label4.Size = new Size(80, 31);
            label4.TabIndex = 16;
            label4.Text = "Power";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblPowerResult);
            Controls.Add(btnCalculatePower);
            Controls.Add(txtExponent);
            Controls.Add(txtBase);
            Controls.Add(lblFibResult);
            Controls.Add(btnCalculateFibonacci);
            Controls.Add(txtFibInput);
            Controls.Add(lblSumResult);
            Controls.Add(btnCalculateSum);
            Controls.Add(txtInput2);
            Controls.Add(lblFactorialResult);
            Controls.Add(btnCalculateFactorial);
            Controls.Add(txtInput);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtInput;
        private Button btnCalculateFactorial;
        private Label lblFactorialResult;
        private TextBox txtInput2;
        private Button btnCalculateSum;
        private Label lblSumResult;
        private TextBox txtFibInput;
        private Button btnCalculateFibonacci;
        private Label lblFibResult;
        private TextBox txtBase;
        private TextBox txtExponent;
        private Button btnCalculatePower;
        private Label lblPowerResult;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}
