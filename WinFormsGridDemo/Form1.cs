using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System.ComponentModel;
using WinFormsGridDemo.Models;

namespace WinFormsGridDemo
{
    public partial class Form1 : XtraForm
    {
        private readonly List<AccountRecord> _accounts = new();


        public Form1()
        {
            InitializeComponent();
            Load += Form1_Load;
            gridView1.RowUpdated += gridView1_RowUpdated;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            AddSampleData();
        }


        private void RefreshList()
        {
            gridControl.DataSource = null;
            gridControl.DataSource = new BindingList<AccountRecord>(_accounts);

            RefreshCharts();
        }

        private void gridView1_RowUpdated(object sender, DevExpress.XtraGrid.Views.Base.RowObjectEventArgs e)
        {
            if (e.Row is not AccountRecord updated)
            {
                return;
            }

            RefreshCharts();

            XtraMessageBox.Show(
                $"{updated.Code} - {updated.Title} kaydı güncellendi.",
                "Bilgi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            AccountRecord accountRecord = new AccountRecord();
            accountRecord.Code = "120.01.999";
            accountRecord.Title = "Yeni Cari Hesap A.Ş.";
            accountRecord.Balance = 1500;
            accountRecord.IsActive = true;

            _accounts.Add(accountRecord);
            RefreshList();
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
                    RefreshList();

                    XtraMessageBox.Show(
                        "Kayıt başarıyla silindi.",
                        "Bilgi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!(gridControl.MainView is GridView view) || view.FocusedRowHandle < 0)
            {
                XtraMessageBox.Show(
                    "Lütfen güncellenecek bir kayıt seçin.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            XtraMessageBox.Show(
                "Seçili kaydı grid üzerinde düzenleyebilirsiniz. Düzenleme tamamlandığında kayıt otomatik güncellenir.",
                "Bilgi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            view.FocusedColumn = view.VisibleColumns.Count > 0 ? view.VisibleColumns[0] : view.FocusedColumn;
            view.ShowEditor();
        }

        public void AddSampleData()
        {
            _accounts.Add(new AccountRecord { Code = "A001", Title = "SümeR Gıda", Balance = 1000.00m, IsActive = true });
            _accounts.Add(new AccountRecord { Code = "A002", Title = "LC Waikiki", Balance = 5000.00m, IsActive = true });
            _accounts.Add(new AccountRecord { Code = "A003", Title = "Defacto", Balance = 2000.00m, IsActive = false });
            _accounts.Add(new AccountRecord { Code = "A004", Title = "Rmira Teknoloji", Balance = 1500.00m, IsActive = true });
            _accounts.Add(new AccountRecord { Code = "A005", Title = "Lila Kozmetik", Balance = 8000.00m, IsActive = true });

            gridControl.DataSource = new BindingList<AccountRecord>(_accounts);

            RefreshList();
        }

        private void RefreshCharts()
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

    }
}