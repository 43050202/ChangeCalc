namespace WinFormsApp1
{
    partial class ChangeCalc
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
            txtPrice = new TextBox();
            txtPaid = new TextBox();
            btnCalc = new Button();
            lblChange = new Label();
            lstDetail = new ListBox();
            btnclear = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(12, 21);
            txtPrice.Name = "txtPrice";
            txtPrice.PlaceholderText = "輸入商品金額";
            txtPrice.Size = new Size(100, 23);
            txtPrice.TabIndex = 0;
            // 
            // txtPaid
            // 
            txtPaid.Location = new Point(12, 73);
            txtPaid.Name = "txtPaid";
            txtPaid.PlaceholderText = "輸入客人付款金額";
            txtPaid.Size = new Size(100, 23);
            txtPaid.TabIndex = 1;
            txtPaid.TextChanged += txtPaid_TextChanged;
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(22, 112);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(75, 23);
            btnCalc.TabIndex = 2;
            btnCalc.Text = "計算";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // lblChange
            // 
            lblChange.AutoSize = true;
            lblChange.Location = new Point(141, 134);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(65, 15);
            lblChange.TabIndex = 3;
            lblChange.Text = "應找：0 元";
            // 
            // lstDetail
            // 
            lstDetail.FormattingEnabled = true;
            lstDetail.Location = new Point(141, 30);
            lstDetail.Name = "lstDetail";
            lstDetail.Size = new Size(120, 94);
            lstDetail.TabIndex = 4;
            // 
            // btnclear
            // 
            btnclear.Location = new Point(283, 112);
            btnclear.Name = "btnclear";
            btnclear.Size = new Size(75, 23);
            btnclear.TabIndex = 5;
            btnclear.Text = "清除";
            btnclear.UseVisualStyleBackColor = true;
            btnclear.Click += btnclear_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(140, 16);
            label1.Name = "label1";
            label1.Size = new Size(79, 15);
            label1.TabIndex = 6;
            label1.Text = "顯示面額張數";
            // 
            // ChangeCalc
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(385, 206);
            Controls.Add(label1);
            Controls.Add(btnclear);
            Controls.Add(lstDetail);
            Controls.Add(lblChange);
            Controls.Add(btnCalc);
            Controls.Add(txtPaid);
            Controls.Add(txtPrice);
            Name = "ChangeCalc";
            Text = "ChangeCalc";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPrice;
        private TextBox txtPaid;
        private Button btnCalc;
        private Label lblChange;
        private ListBox lstDetail;
        private Button btnclear;
        private Label label1;
    }
}
