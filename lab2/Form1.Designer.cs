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
            SuspendLayout();
            // 
            // txtInput
            // 
            txtInput.Location = new Point(85, 90);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(125, 27);
            txtInput.TabIndex = 0;
            // 
            // btnCalculateFactorial
            // 
            btnCalculateFactorial.Location = new Point(85, 123);
            btnCalculateFactorial.Name = "btnCalculateFactorial";
            btnCalculateFactorial.Size = new Size(125, 26);
            btnCalculateFactorial.TabIndex = 1;
            btnCalculateFactorial.Text = "button1";
            btnCalculateFactorial.UseVisualStyleBackColor = true;
            btnCalculateFactorial.Click += btnCalculateFactorial_Click;
            // 
            // lblFactorialResult
            // 
            lblFactorialResult.AutoSize = true;
            lblFactorialResult.Location = new Point(85, 167);
            lblFactorialResult.Name = "lblFactorialResult";
            lblFactorialResult.Size = new Size(50, 20);
            lblFactorialResult.TabIndex = 2;
            lblFactorialResult.Text = "label1";
            lblFactorialResult.Click += lblFactorialResult_Click;
            // 
            // txtInput2
            // 
            txtInput2.Location = new Point(327, 90);
            txtInput2.Name = "txtInput2";
            txtInput2.Size = new Size(125, 27);
            txtInput2.TabIndex = 3;
            // 
            // btnCalculateSum
            // 
            btnCalculateSum.Location = new Point(327, 122);
            btnCalculateSum.Name = "btnCalculateSum";
            btnCalculateSum.Size = new Size(125, 29);
            btnCalculateSum.TabIndex = 4;
            btnCalculateSum.Text = "button2";
            btnCalculateSum.UseVisualStyleBackColor = true;
            btnCalculateSum.Click += btnCalculateSum_Click;
            // 
            // lblSumResult
            // 
            lblSumResult.AutoSize = true;
            lblSumResult.Location = new Point(327, 167);
            lblSumResult.Name = "lblSumResult";
            lblSumResult.Size = new Size(50, 20);
            lblSumResult.TabIndex = 5;
            lblSumResult.Text = "label2\r\n";
            lblSumResult.Click += lblFactorialResult_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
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
    }
}
