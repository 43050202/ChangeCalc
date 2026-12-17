namespace WinFormsApp1
{
    public partial class ChangeCalc : Form
    {
        public ChangeCalc()
        {
            InitializeComponent();
        }


        private void btnCalc_Click(object sender, EventArgs e)
        {
            // 宣告整數變數，用來存放商品金額、客人付款、找零金額 初始直為0
            int price = 0;
            int paid = 0;
            int change = 0;

            // 【新加】宣告整數陣列，由大到小存放所有鈔票與硬幣的面額
            int[] money = { 1000, 500, 100, 50, 10, 5, 1 };
            // 【新加】宣告整數變數，用來存放每種面額需要找幾張（或幾個）
            int count = 0;

            // 【新加】每次按計算前，先清空清單框裡的舊明細
            lstDetail.Items.Clear();

            // 檢查兩個輸入框是否都有輸入文字（不是空的）
            if (txtPrice.Text != "" && txtPaid.Text != "")
            {
                // 把輸入框的文字轉成整數
                price = int.Parse(txtPrice.Text);
                paid = int.Parse(txtPaid.Text);

                // 判斷客人付的錢是否足夠
                if (paid >= price)
                {
                    // 計算找零金額
                    change = paid - price;
                    // 在標籤上顯示找零結果
                    lblChange.Text = "應找：" + change + " 元";

                    // 【新加】用 for 迴圈從陣列第 0 格（1000元）跑到最後一格（1元）
                    for (int i = 0; i < money.Length; i++)
                    {
                        // 【新加】用除法算出目前這個面額要找幾張（整數相除會自動無條件捨去小數）
                        count = change / money[i];

                        // 【新加】如果張數大於 0，才把明細加到 ListBox 裡
                        if (count > 0)
                        {
                            // 【新加】依照「面額 元 × 張數」的格式加入清單
                            lstDetail.Items.Add(money[i] + " 元 × " + count);
                        }
                        // 【新加】用餘數算出找完這個面額後，還剩下多少錢要繼續找
                        change = change % money[i];
                    }
                }
                else
                {
                    // 如果付款金額小於商品金額，顯示提示文字
                    lblChange.Text = "付款金額不足！";
                }
            }
            else
            {
                // 如果有格子沒填，顯示提醒
                lblChange.Text = "請輸入完整金額！";
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            // 清空商品金額輸入框的文字
            txtPrice.Text = "";
            // 清空客人付款輸入框的文字
            txtPaid.Text = "";
            // 讓找零金額標籤恢復顯示預設文字
            lblChange.Text = "應找：0 元";
            // 清空清單框裡的所有找零組合
            lstDetail.Items.Clear();
        }

        private void txtPaid_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
