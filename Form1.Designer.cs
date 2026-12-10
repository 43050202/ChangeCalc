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
            SuspendLayout();
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(133, 97);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(100, 23);
            txtPrice.TabIndex = 0;
            txtPrice.Text = "（空白）";
            // 
            // txtPaid
            // 
            txtPaid.Location = new Point(133, 153);
            txtPaid.Name = "txtPaid";
            txtPaid.Size = new Size(100, 23);
            txtPaid.TabIndex = 1;
            txtPaid.Text = "（空白）";
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(276, 136);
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
            lblChange.Location = new Point(418, 197);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(65, 15);
            lblChange.TabIndex = 3;
            lblChange.Text = "應找：0 元";
            // 
            // lstDetail
            // 
            lstDetail.FormattingEnabled = true;
            lstDetail.Location = new Point(398, 82);
            lstDetail.Name = "lstDetail";
            lstDetail.Size = new Size(120, 94);
            lstDetail.TabIndex = 4;
            // 
            // btnclear
            // 
            btnclear.Location = new Point(594, 210);
            btnclear.Name = "btnclear";
            btnclear.Size = new Size(75, 23);
            btnclear.TabIndex = 5;
            btnclear.Text = "清除";
            btnclear.UseVisualStyleBackColor = true;
            // 
            // ChangeCalc
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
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
    }
}
