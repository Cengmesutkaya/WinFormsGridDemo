using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using WinFormsGridDemo.Models;
using WinFormsGridDemo.Repositories;

namespace WinFormsGridDemo
{
    public partial class Form1 : XtraForm
    {
        private readonly CustomerRepository _customerRepository = new CustomerRepository();
        private BindingList<CustomerRecord> _customers = new BindingList<CustomerRecord>();
        private BindingList<TransactionRecord> _transactions = new BindingList<TransactionRecord>();

        public Form1()
        {
            InitializeComponent();
            Load += Form1_Load;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            try
            {
                _customerRepository.InitializeDatabase();
                ConfigureGrid();
                ConfigureTransactionsGrid();
                ConfigureLookups();
                SetDefaultDates();

                gridView1.FocusedRowChanged += GridView1_FocusedRowChanged;

                RefreshCustomers();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, $"Başlatma sırasında hata oluştu:\n{ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureGrid()
        {
            gridView1.Columns.Clear();
            gridView1.OptionsBehavior.AutoPopulateColumns = false;

            var colId = gridView1.Columns.AddVisible("Id", "ID");
            colId.FieldName = "Id";
            colId.OptionsColumn.AllowEdit = false;
            colId.Width = 50;

            var colCode = gridView1.Columns.AddVisible("Code", "Kod");
            colCode.FieldName = "Code";
            colCode.OptionsColumn.AllowEdit = false;
            colCode.Width = 100;

            var colTitle = gridView1.Columns.AddVisible("Title", "Ünvan");
            colTitle.FieldName = "Title";
            colTitle.OptionsColumn.AllowEdit = false;
            colTitle.Width = 220;

            var colInvoice = gridView1.Columns.AddVisible("TotalInvoice", "Toplam Fatura");
            colInvoice.FieldName = "TotalInvoice";
            colInvoice.OptionsColumn.AllowEdit = false;
            colInvoice.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colInvoice.DisplayFormat.FormatString = "n2";
            colInvoice.Width = 110;

            var colPayment = gridView1.Columns.AddVisible("TotalPayment", "Toplam Ödeme");
            colPayment.FieldName = "TotalPayment";
            colPayment.OptionsColumn.AllowEdit = false;
            colPayment.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colPayment.DisplayFormat.FormatString = "n2";
            colPayment.Width = 110;

            var colBalance = gridView1.Columns.AddVisible("Balance", "Bakiye");
            colBalance.FieldName = "Balance";
            colBalance.OptionsColumn.AllowEdit = false;
            colBalance.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colBalance.DisplayFormat.FormatString = "n2";
            colBalance.Width = 110;

            gridView1.BestFitColumns();
        }

        private void ConfigureTransactionsGrid()
        {
            gridViewTransactions.Columns.Clear();
            gridViewTransactions.OptionsBehavior.AutoPopulateColumns = false;

            var colDate = gridViewTransactions.Columns.AddVisible("Date", "Tarih");
            colDate.FieldName = "Date";
            colDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colDate.DisplayFormat.FormatString = "dd.MM.yyyy";
            colDate.Width = 90;

            var colType = gridViewTransactions.Columns.AddVisible("Type", "Tür");
            colType.FieldName = "Type";
            colType.Width = 80;

            var colDebt = gridViewTransactions.Columns.AddVisible("Debt", "Borç (Fatura)");
            colDebt.FieldName = "Debt";
            colDebt.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colDebt.DisplayFormat.FormatString = "n2";
            colDebt.Width = 100;

            var colCredit = gridViewTransactions.Columns.AddVisible("Credit", "Alacak (Ödeme)");
            colCredit.FieldName = "Credit";
            colCredit.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            colCredit.DisplayFormat.FormatString = "n2";
            colCredit.Width = 100;

            var colDue = gridViewTransactions.Columns.AddVisible("DueDate", "Vade");
            colDue.FieldName = "DueDate";
            colDue.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            colDue.DisplayFormat.FormatString = "dd.MM.yyyy";
            colDue.Width = 90;

            var colDesc = gridViewTransactions.Columns.AddVisible("Description", "Açıklama");
            colDesc.FieldName = "Description";
            colDesc.Width = 140;

            gridTransactions.DataSource = _transactions;
            gridViewTransactions.BestFitColumns();
        }

        private void ConfigureLookups()
        {
            ConfigureLookup(lueInvoiceCustomer);
            ConfigureLookup(luePaymentCustomer);
        }

        private void ConfigureLookup(LookUpEdit lookup)
        {
            lookup.Properties.DataSource = _customers;
            lookup.Properties.DisplayMember = "Title";
            lookup.Properties.ValueMember = "Id";
            lookup.Properties.Columns.Clear();
            lookup.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Code", "Kod", 80));
            lookup.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Title", "Ünvan", 200));
            lookup.Properties.NullText = "Müşteri seçin";
            lookup.Properties.ShowHeader = true;
            lookup.Properties.ShowFooter = false;
        }

        private void SetDefaultDates()
        {
            dtInvoiceDate.DateTime = DateTime.Today;
            dtDueDate.DateTime = DateTime.Today.AddDays(30);
            dtPaymentDate.DateTime = DateTime.Today;
        }

        private void RefreshCustomers(int? preferredCustomerId = null)
        {
            int? selectedId = preferredCustomerId ?? GetSelectedCustomerId();

            var list = _customerRepository.GetAllCustomers();
            _customers = new BindingList<CustomerRecord>(list);
            gridControl.DataSource = _customers;

            // Lookup'lar aynı liste referansını kullansın
            lueInvoiceCustomer.Properties.DataSource = _customers;
            luePaymentCustomer.Properties.DataSource = _customers;

            if (selectedId.HasValue)
            {
                SelectCustomerInGrid(selectedId.Value);
                // Eğer lookup boşsa seçimi doldurmak kullanıcıya kolaylık sağlar
                if (lueInvoiceCustomer.EditValue == null) lueInvoiceCustomer.EditValue = selectedId.Value;
                if (luePaymentCustomer.EditValue == null) luePaymentCustomer.EditValue = selectedId.Value;
            }

            LoadTransactionsForSelectedCustomer();
        }

        private int? GetSelectedCustomerId()
        {
            var row = gridView1.GetFocusedRow() as CustomerRecord;
            return row?.Id;
        }

        private void SelectCustomerInGrid(int customerId)
        {
            int rowHandle = gridView1.LocateByValue("Id", customerId);
            if (rowHandle >= 0)
            {
                gridView1.FocusedRowHandle = rowHandle;
            }
        }

        private void GridView1_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            LoadTransactionsForSelectedCustomer();
        }

        private void LoadTransactionsForSelectedCustomer()
        {
            var customer = gridView1.GetFocusedRow() as CustomerRecord;
            if (customer == null)
            {
                _transactions = new BindingList<TransactionRecord>();
                gridTransactions.DataSource = _transactions;
                lblTransactionsTitle.Text = "Seçili müşteri: (yok)";
                return;
            }

            try
            {
                var tx = _customerRepository.GetCustomerTransactions(customer.Id);
                _transactions = new BindingList<TransactionRecord>(tx);
                gridTransactions.DataSource = _transactions;
                lblTransactionsTitle.Text = $"Seçili müşteri: {customer.Code} - {customer.Title} | Bakiye: {customer.Balance:n2}";
                gridViewTransactions.BestFitColumns();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, $"Hareketler yüklenemedi:\n{ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                string code = txtCustomerCode.Text?.Trim() ?? string.Empty;
                string title = txtCustomerTitle.Text?.Trim() ?? string.Empty;

                if (string.IsNullOrWhiteSpace(code))
                {
                    XtraMessageBox.Show(this, "Müşteri kodu zorunludur.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCustomerCode.Focus();
                    return;
                }
                if (string.IsNullOrWhiteSpace(title))
                {
                    XtraMessageBox.Show(this, "Müşteri ünvanı zorunludur.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCustomerTitle.Focus();
                    return;
                }

                int newId = _customerRepository.InsertCustomer(code, title);
                txtCustomerCode.Text = string.Empty;
                txtCustomerTitle.Text = string.Empty;
                RefreshCustomers(newId);
                XtraMessageBox.Show(this, "Müşteri eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, $"Müşteri eklenemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddInvoice_Click(object sender, EventArgs e)
        {
            try
            {
                if (!TryGetSelectedCustomerId(lueInvoiceCustomer, out int customerId))
                    return;

                if (!TryParseAmount(txtInvoiceAmount.Text, out decimal amount))
                {
                    XtraMessageBox.Show(this, "Geçerli bir fatura tutarı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtInvoiceAmount.Focus();
                    return;
                }

                DateTime invoiceDate = dtInvoiceDate.DateTime.Date;
                DateTime dueDate = dtDueDate.DateTime.Date;

                if (invoiceDate == DateTime.MinValue.Date)
                {
                    XtraMessageBox.Show(this, "Fatura tarihi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dtInvoiceDate.Focus();
                    return;
                }
                if (dueDate == DateTime.MinValue.Date)
                {
                    XtraMessageBox.Show(this, "Vade tarihi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dtDueDate.Focus();
                    return;
                }

                var invoice = new InvoiceRecord
                {
                    CustomerId = customerId,
                    InvoiceDate = invoiceDate,
                    Amount = amount,
                    DueDate = dueDate
                };

                _customerRepository.InsertInvoice(invoice);
                txtInvoiceAmount.Text = string.Empty;
                SetDefaultDates();
                RefreshCustomers(customerId);

                // Seçimi koru
                lueInvoiceCustomer.EditValue = customerId;

                XtraMessageBox.Show(this, "Fatura eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (DuplicateInvoiceException dex)
            {
                XtraMessageBox.Show(this, dex.Message, "Mükerrer Fatura", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, $"Fatura eklenemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddPayment_Click(object sender, EventArgs e)
        {
            try
            {
                if (!TryGetSelectedCustomerId(luePaymentCustomer, out int customerId))
                    return;

                if (!TryParseAmount(txtPaymentAmount.Text, out decimal amount))
                {
                    XtraMessageBox.Show(this, "Geçerli bir ödeme tutarı girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPaymentAmount.Focus();
                    return;
                }

                DateTime paymentDate = dtPaymentDate.DateTime.Date;
                if (paymentDate == DateTime.MinValue.Date)
                {
                    XtraMessageBox.Show(this, "Ödeme tarihi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dtPaymentDate.Focus();
                    return;
                }

                var payment = new PaymentRecord
                {
                    CustomerId = customerId,
                    PaymentDate = paymentDate,
                    Amount = amount
                };

                _customerRepository.InsertPayment(payment);
                txtPaymentAmount.Text = string.Empty;
                dtPaymentDate.DateTime = DateTime.Today;
                RefreshCustomers(customerId);

                // Seçimi koru
                luePaymentCustomer.EditValue = customerId;

                XtraMessageBox.Show(this, "Ödeme eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(this, $"Ödeme eklenemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool TryGetSelectedCustomerId(LookUpEdit lookup, out int customerId)
        {
            customerId = 0;
            if (lookup.EditValue == null || lookup.EditValue == DBNull.Value)
            {
                XtraMessageBox.Show(this, "Lütfen bir müşteri seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lookup.Focus();
                return false;
            }

            try
            {
                customerId = Convert.ToInt32(lookup.EditValue);
                if (customerId <= 0)
                {
                    XtraMessageBox.Show(this, "Lütfen geçerli bir müşteri seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    lookup.Focus();
                    return false;
                }
                return true;
            }
            catch
            {
                XtraMessageBox.Show(this, "Lütfen geçerli bir müşteri seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lookup.Focus();
                return false;
            }
        }

        private static bool TryParseAmount(string? text, out decimal amount)
        {
            amount = 0m;
            if (string.IsNullOrWhiteSpace(text)) return false;

            string normalized = text.Trim().Replace(" ", "");
            // Hem TR (virgül) hem EN (nokta) girişlerini destekle
            if (decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.CurrentCulture, out amount))
                return amount > 0;
            if (decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out amount))
                return amount > 0;
            if (decimal.TryParse(normalized.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out amount))
                return amount > 0;

            return false;
        }
    }
}
