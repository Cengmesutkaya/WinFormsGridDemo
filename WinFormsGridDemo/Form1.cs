using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System.ComponentModel;

namespace WinFormsGridDemo
{
    public partial class Form1 : XtraForm
    {
        private readonly List<AccountRecord> _accounts = new();


        public Form1()
        {
            InitializeComponent();
            Load += Form1_Load;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            AddSampleData();
        }




        private void ListeyiYenile()
        {
            gridControl.DataSource = null;
            gridControl.DataSource = new BindingList<AccountRecord>(_accounts);

            GrafikleriYenile();
        }   



        private void btnAdd_Click(object sender, EventArgs e)
        {
            AccountRecord accountRecord = new AccountRecord();
            accountRecord.Code = "120.01.999";
            accountRecord.Title = "Yeni Cari Hesap A.Ş.";
            accountRecord.Balance = 1500;
            accountRecord.IsActive = true;

            _accounts.Add(accountRecord);
            ListeyiYenile();



        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!(gridControl.MainView is GridView view) || view.FocusedRowHandle < 0)
            {
                XtraMessageBox.Show(
                    "Lütfen silinecek bir kayıt seçin.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (view.GetFocusedRow() is AccountRecord selected)
            {
                var confirm = XtraMessageBox.Show(
                    $"{selected.Code} - {selected.Title} kaydını silmek istiyor musunuz?",
                    "Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    _accounts.Remove(selected);
                    ListeyiYenile();

                    XtraMessageBox.Show(
                        "Kayıt başarıyla silindi.",
                        "Bilgi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }

        public void AddSampleData()
        {
            _accounts.Add(new AccountRecord { Code = "A001", Title = "SümeR Gıda", Balance = 1000.00m, IsActive = true });
            _accounts.Add(new AccountRecord { Code = "A002", Title = "LC Waikiki", Balance = 5000.00m, IsActive = true });
            _accounts.Add(new AccountRecord { Code = "A003", Title = "Defacto", Balance = 2000.00m, IsActive = false });
            _accounts.Add(new AccountRecord { Code = "A004", Title = "Rmira Teknoloji", Balance = 1500.00m, IsActive = true });
            _accounts.Add(new AccountRecord { Code = "A005", Title = "Lila Kozmetik", Balance = 8000.00m, IsActive = true });

            gridControl.DataSource = new BindingList<AccountRecord>(_accounts);

            ListeyiYenile();
        }
        private void GrafikleriYenile()
        {
            chartControl.Series.Clear();

            Series seri = new Series("Bakiye", ViewType.Pie);
            seri.Label.TextPattern = "{A}: {V:N2} TL";

            foreach (AccountRecord hesap in _accounts)
            {
                seri.Points.Add(new SeriesPoint(hesap.Title, hesap.Balance));
            }

            chartControl.Series.Add(seri);
        }

        private sealed class AccountRecord
        {
            public string Code { get; set; } = string.Empty;
            public string Title { get; set; } = string.Empty;
            public decimal Balance { get; set; }
            public bool IsActive { get; set; }
        }
    }
}