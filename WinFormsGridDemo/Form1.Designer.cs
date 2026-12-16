namespace WinFormsGridDemo
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            grpPayment = new DevExpress.XtraEditors.GroupControl();
            btnAddPayment = new DevExpress.XtraEditors.SimpleButton();
            dtPaymentDate = new DevExpress.XtraEditors.DateEdit();
            txtPaymentAmount = new DevExpress.XtraEditors.TextEdit();
            lblPaymentAmount = new DevExpress.XtraEditors.LabelControl();
            lblPaymentDate = new DevExpress.XtraEditors.LabelControl();
            luePaymentCustomer = new DevExpress.XtraEditors.LookUpEdit();
            lblPaymentCustomer = new DevExpress.XtraEditors.LabelControl();
            grpInvoice = new DevExpress.XtraEditors.GroupControl();
            btnAddInvoice = new DevExpress.XtraEditors.SimpleButton();
            dtDueDate = new DevExpress.XtraEditors.DateEdit();
            lblDueDate = new DevExpress.XtraEditors.LabelControl();
            txtInvoiceAmount = new DevExpress.XtraEditors.TextEdit();
            lblInvoiceAmount = new DevExpress.XtraEditors.LabelControl();
            dtInvoiceDate = new DevExpress.XtraEditors.DateEdit();
            lblInvoiceDate = new DevExpress.XtraEditors.LabelControl();
            lueInvoiceCustomer = new DevExpress.XtraEditors.LookUpEdit();
            lblInvoiceCustomer = new DevExpress.XtraEditors.LabelControl();
            grpCustomer = new DevExpress.XtraEditors.GroupControl();
            btnAddCustomer = new DevExpress.XtraEditors.SimpleButton();
            txtCustomerTitle = new DevExpress.XtraEditors.TextEdit();
            lblCustomerTitle = new DevExpress.XtraEditors.LabelControl();
            txtCustomerCode = new DevExpress.XtraEditors.TextEdit();
            lblCustomerCode = new DevExpress.XtraEditors.LabelControl();
            splitContainerControl2 = new DevExpress.XtraEditors.SplitContainerControl();
            gridControl = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            grpTransactions = new DevExpress.XtraEditors.GroupControl();
            lblTransactionsTitle = new DevExpress.XtraEditors.LabelControl();
            gridTransactions = new DevExpress.XtraGrid.GridControl();
            gridViewTransactions = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)splitContainerControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainerControl1.Panel1).BeginInit();
            splitContainerControl1.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerControl1.Panel2).BeginInit();
            splitContainerControl1.Panel2.SuspendLayout();
            splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grpPayment).BeginInit();
            grpPayment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtPaymentDate.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtPaymentDate.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtPaymentAmount.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)luePaymentCustomer.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpInvoice).BeginInit();
            grpInvoice.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtDueDate.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtDueDate.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtInvoiceAmount.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtInvoiceDate.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtInvoiceDate.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lueInvoiceCustomer.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpCustomer).BeginInit();
            grpCustomer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txtCustomerTitle.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtCustomerCode.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainerControl2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainerControl2.Panel1).BeginInit();
            splitContainerControl2.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerControl2.Panel2).BeginInit();
            splitContainerControl2.Panel2.SuspendLayout();
            splitContainerControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridControl).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grpTransactions).BeginInit();
            grpTransactions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridTransactions).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridViewTransactions).BeginInit();
            SuspendLayout();
            // 
            // splitContainerControl1
            // 
            splitContainerControl1.Dock = DockStyle.Fill;
            splitContainerControl1.Horizontal = false;
            splitContainerControl1.Location = new Point(0, 0);
            splitContainerControl1.Name = "splitContainerControl1";
            // 
            // splitContainerControl1.Panel1
            // 
            splitContainerControl1.Panel1.Controls.Add(grpPayment);
            splitContainerControl1.Panel1.Controls.Add(grpInvoice);
            splitContainerControl1.Panel1.Controls.Add(grpCustomer);
            splitContainerControl1.Panel1.Text = "Panel1";
            // 
            // splitContainerControl1.Panel2
            // 
            splitContainerControl1.Panel2.Controls.Add(splitContainerControl2);
            splitContainerControl1.Panel2.Text = "Panel2";
            splitContainerControl1.Size = new Size(1384, 761);
            splitContainerControl1.SplitterPosition = 260;
            splitContainerControl1.TabIndex = 0;
            // 
            // grpPayment
            // 
            grpPayment.Controls.Add(btnAddPayment);
            grpPayment.Controls.Add(dtPaymentDate);
            grpPayment.Controls.Add(txtPaymentAmount);
            grpPayment.Controls.Add(lblPaymentAmount);
            grpPayment.Controls.Add(lblPaymentDate);
            grpPayment.Controls.Add(luePaymentCustomer);
            grpPayment.Controls.Add(lblPaymentCustomer);
            grpPayment.Location = new Point(790, 12);
            grpPayment.Name = "grpPayment";
            grpPayment.Size = new Size(380, 235);
            grpPayment.TabIndex = 2;
            grpPayment.Text = "Ödeme Ekle";
            // 
            // btnAddPayment
            // 
            btnAddPayment.Location = new Point(120, 165);
            btnAddPayment.Name = "btnAddPayment";
            btnAddPayment.Size = new Size(230, 30);
            btnAddPayment.TabIndex = 6;
            btnAddPayment.Text = "Ödeme Ekle";
            btnAddPayment.Click += btnAddPayment_Click;
            // 
            // dtPaymentDate
            // 
            dtPaymentDate.EditValue = null;
            dtPaymentDate.Location = new Point(120, 75);
            dtPaymentDate.Name = "dtPaymentDate";
            dtPaymentDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtPaymentDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtPaymentDate.Size = new Size(230, 20);
            dtPaymentDate.TabIndex = 4;
            // 
            // txtPaymentAmount
            // 
            txtPaymentAmount.Location = new Point(120, 115);
            txtPaymentAmount.Name = "txtPaymentAmount";
            txtPaymentAmount.Size = new Size(230, 20);
            txtPaymentAmount.TabIndex = 5;
            // 
            // lblPaymentAmount
            // 
            lblPaymentAmount.Location = new Point(20, 118);
            lblPaymentAmount.Name = "lblPaymentAmount";
            lblPaymentAmount.Size = new Size(29, 13);
            lblPaymentAmount.TabIndex = 3;
            lblPaymentAmount.Text = "Tutar";
            // 
            // lblPaymentDate
            // 
            lblPaymentDate.Location = new Point(20, 78);
            lblPaymentDate.Name = "lblPaymentDate";
            lblPaymentDate.Size = new Size(24, 13);
            lblPaymentDate.TabIndex = 2;
            lblPaymentDate.Text = "Tarih";
            // 
            // luePaymentCustomer
            // 
            luePaymentCustomer.Location = new Point(120, 35);
            luePaymentCustomer.Name = "luePaymentCustomer";
            luePaymentCustomer.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            luePaymentCustomer.Properties.NullText = "Müşteri seçin";
            luePaymentCustomer.Size = new Size(230, 20);
            luePaymentCustomer.TabIndex = 1;
            // 
            // lblPaymentCustomer
            // 
            lblPaymentCustomer.Location = new Point(20, 38);
            lblPaymentCustomer.Name = "lblPaymentCustomer";
            lblPaymentCustomer.Size = new Size(38, 13);
            lblPaymentCustomer.TabIndex = 0;
            lblPaymentCustomer.Text = "Müşteri";
            // 
            // grpInvoice
            // 
            grpInvoice.Controls.Add(btnAddInvoice);
            grpInvoice.Controls.Add(dtDueDate);
            grpInvoice.Controls.Add(lblDueDate);
            grpInvoice.Controls.Add(txtInvoiceAmount);
            grpInvoice.Controls.Add(lblInvoiceAmount);
            grpInvoice.Controls.Add(dtInvoiceDate);
            grpInvoice.Controls.Add(lblInvoiceDate);
            grpInvoice.Controls.Add(lueInvoiceCustomer);
            grpInvoice.Controls.Add(lblInvoiceCustomer);
            grpInvoice.Location = new Point(400, 12);
            grpInvoice.Name = "grpInvoice";
            grpInvoice.Size = new Size(380, 235);
            grpInvoice.TabIndex = 1;
            grpInvoice.Text = "Fatura Ekle";
            // 
            // btnAddInvoice
            // 
            btnAddInvoice.Location = new Point(120, 195);
            btnAddInvoice.Name = "btnAddInvoice";
            btnAddInvoice.Size = new Size(230, 30);
            btnAddInvoice.TabIndex = 8;
            btnAddInvoice.Text = "Fatura Ekle";
            btnAddInvoice.Click += btnAddInvoice_Click;
            // 
            // dtDueDate
            // 
            dtDueDate.EditValue = null;
            dtDueDate.Location = new Point(120, 155);
            dtDueDate.Name = "dtDueDate";
            dtDueDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtDueDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtDueDate.Size = new Size(230, 20);
            dtDueDate.TabIndex = 7;
            // 
            // lblDueDate
            // 
            lblDueDate.Location = new Point(20, 158);
            lblDueDate.Name = "lblDueDate";
            lblDueDate.Size = new Size(24, 13);
            lblDueDate.TabIndex = 6;
            lblDueDate.Text = "Vade";
            // 
            // txtInvoiceAmount
            // 
            txtInvoiceAmount.Location = new Point(120, 115);
            txtInvoiceAmount.Name = "txtInvoiceAmount";
            txtInvoiceAmount.Size = new Size(230, 20);
            txtInvoiceAmount.TabIndex = 5;
            // 
            // lblInvoiceAmount
            // 
            lblInvoiceAmount.Location = new Point(20, 118);
            lblInvoiceAmount.Name = "lblInvoiceAmount";
            lblInvoiceAmount.Size = new Size(29, 13);
            lblInvoiceAmount.TabIndex = 4;
            lblInvoiceAmount.Text = "Tutar";
            // 
            // dtInvoiceDate
            // 
            dtInvoiceDate.EditValue = null;
            dtInvoiceDate.Location = new Point(120, 75);
            dtInvoiceDate.Name = "dtInvoiceDate";
            dtInvoiceDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtInvoiceDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtInvoiceDate.Size = new Size(230, 20);
            dtInvoiceDate.TabIndex = 3;
            // 
            // lblInvoiceDate
            // 
            lblInvoiceDate.Location = new Point(20, 78);
            lblInvoiceDate.Name = "lblInvoiceDate";
            lblInvoiceDate.Size = new Size(24, 13);
            lblInvoiceDate.TabIndex = 2;
            lblInvoiceDate.Text = "Tarih";
            // 
            // lueInvoiceCustomer
            // 
            lueInvoiceCustomer.Location = new Point(120, 35);
            lueInvoiceCustomer.Name = "lueInvoiceCustomer";
            lueInvoiceCustomer.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lueInvoiceCustomer.Properties.NullText = "Müşteri seçin";
            lueInvoiceCustomer.Size = new Size(230, 20);
            lueInvoiceCustomer.TabIndex = 1;
            // 
            // lblInvoiceCustomer
            // 
            lblInvoiceCustomer.Location = new Point(20, 38);
            lblInvoiceCustomer.Name = "lblInvoiceCustomer";
            lblInvoiceCustomer.Size = new Size(38, 13);
            lblInvoiceCustomer.TabIndex = 0;
            lblInvoiceCustomer.Text = "Müşteri";
            // 
            // grpCustomer
            // 
            grpCustomer.Controls.Add(btnAddCustomer);
            grpCustomer.Controls.Add(txtCustomerTitle);
            grpCustomer.Controls.Add(lblCustomerTitle);
            grpCustomer.Controls.Add(txtCustomerCode);
            grpCustomer.Controls.Add(lblCustomerCode);
            grpCustomer.Location = new Point(12, 12);
            grpCustomer.Name = "grpCustomer";
            grpCustomer.Size = new Size(380, 235);
            grpCustomer.TabIndex = 0;
            grpCustomer.Text = "Müşteri Ekle";
            // 
            // btnAddCustomer
            // 
            btnAddCustomer.Location = new Point(120, 125);
            btnAddCustomer.Name = "btnAddCustomer";
            btnAddCustomer.Size = new Size(230, 30);
            btnAddCustomer.TabIndex = 4;
            btnAddCustomer.Text = "Müşteri Ekle";
            btnAddCustomer.Click += btnAddCustomer_Click;
            // 
            // txtCustomerTitle
            // 
            txtCustomerTitle.Location = new Point(120, 75);
            txtCustomerTitle.Name = "txtCustomerTitle";
            txtCustomerTitle.Size = new Size(230, 20);
            txtCustomerTitle.TabIndex = 3;
            // 
            // lblCustomerTitle
            // 
            lblCustomerTitle.Location = new Point(20, 78);
            lblCustomerTitle.Name = "lblCustomerTitle";
            lblCustomerTitle.Size = new Size(34, 13);
            lblCustomerTitle.TabIndex = 2;
            lblCustomerTitle.Text = "Ünvan";
            // 
            // txtCustomerCode
            // 
            txtCustomerCode.Location = new Point(120, 35);
            txtCustomerCode.Name = "txtCustomerCode";
            txtCustomerCode.Size = new Size(230, 20);
            txtCustomerCode.TabIndex = 1;
            // 
            // lblCustomerCode
            // 
            lblCustomerCode.Location = new Point(20, 38);
            lblCustomerCode.Name = "lblCustomerCode";
            lblCustomerCode.Size = new Size(24, 13);
            lblCustomerCode.TabIndex = 0;
            lblCustomerCode.Text = "Kod";
            // 
            // splitContainerControl2
            // 
            splitContainerControl2.Dock = DockStyle.Fill;
            splitContainerControl2.Location = new Point(0, 0);
            splitContainerControl2.Name = "splitContainerControl2";
            // 
            // splitContainerControl2.Panel1
            // 
            splitContainerControl2.Panel1.Controls.Add(gridControl);
            splitContainerControl2.Panel1.Text = "Panel1";
            // 
            // splitContainerControl2.Panel2
            // 
            splitContainerControl2.Panel2.Controls.Add(grpTransactions);
            splitContainerControl2.Panel2.Text = "Panel2";
            splitContainerControl2.Size = new Size(1384, 491);
            splitContainerControl2.SplitterPosition = 760;
            splitContainerControl2.TabIndex = 0;
            // 
            // gridControl
            // 
            gridControl.Dock = DockStyle.Fill;
            gridControl.Location = new Point(0, 0);
            gridControl.MainView = gridView1;
            gridControl.Name = "gridControl";
            gridControl.Size = new Size(760, 491);
            gridControl.TabIndex = 0;
            gridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.GridControl = gridControl;
            gridView1.Name = "gridView1";
            gridView1.OptionsBehavior.Editable = false;
            gridView1.OptionsView.ShowGroupPanel = false;
            // 
            // grpTransactions
            // 
            grpTransactions.Controls.Add(gridTransactions);
            grpTransactions.Controls.Add(lblTransactionsTitle);
            grpTransactions.Dock = DockStyle.Fill;
            grpTransactions.Location = new Point(0, 0);
            grpTransactions.Name = "grpTransactions";
            grpTransactions.Size = new Size(614, 491);
            grpTransactions.TabIndex = 0;
            grpTransactions.Text = "Müşteri Hareketleri";
            // 
            // lblTransactionsTitle
            // 
            lblTransactionsTitle.Appearance.Font = new Font("Tahoma", 8.25F, FontStyle.Bold);
            lblTransactionsTitle.Appearance.Options.UseFont = true;
            lblTransactionsTitle.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            lblTransactionsTitle.Dock = DockStyle.Top;
            lblTransactionsTitle.Location = new Point(2, 23);
            lblTransactionsTitle.Name = "lblTransactionsTitle";
            lblTransactionsTitle.Padding = new Padding(8, 6, 8, 6);
            lblTransactionsTitle.Size = new Size(610, 28);
            lblTransactionsTitle.TabIndex = 0;
            lblTransactionsTitle.Text = "Seçili müşteri: (yok)";
            // 
            // gridTransactions
            // 
            gridTransactions.Dock = DockStyle.Fill;
            gridTransactions.Location = new Point(2, 51);
            gridTransactions.MainView = gridViewTransactions;
            gridTransactions.Name = "gridTransactions";
            gridTransactions.Size = new Size(610, 438);
            gridTransactions.TabIndex = 1;
            gridTransactions.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridViewTransactions });
            // 
            // gridViewTransactions
            // 
            gridViewTransactions.GridControl = gridTransactions;
            gridViewTransactions.Name = "gridViewTransactions";
            gridViewTransactions.OptionsBehavior.Editable = false;
            gridViewTransactions.OptionsView.ShowGroupPanel = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1384, 761);
            Controls.Add(splitContainerControl1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cari Hesap Takip";
            ((System.ComponentModel.ISupportInitialize)splitContainerControl1.Panel1).EndInit();
            splitContainerControl1.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerControl1.Panel2).EndInit();
            splitContainerControl1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerControl1).EndInit();
            splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grpPayment).EndInit();
            grpPayment.ResumeLayout(false);
            grpPayment.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dtPaymentDate.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtPaymentDate.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtPaymentAmount.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)luePaymentCustomer.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpInvoice).EndInit();
            grpInvoice.ResumeLayout(false);
            grpInvoice.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dtDueDate.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtDueDate.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtInvoiceAmount.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtInvoiceDate.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtInvoiceDate.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lueInvoiceCustomer.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpCustomer).EndInit();
            grpCustomer.ResumeLayout(false);
            grpCustomer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txtCustomerTitle.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtCustomerCode.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)splitContainerControl2.Panel1).EndInit();
            splitContainerControl2.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerControl2.Panel2).EndInit();
            splitContainerControl2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerControl2).EndInit();
            splitContainerControl2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridControl).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)grpTransactions).EndInit();
            grpTransactions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridTransactions).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridViewTransactions).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private DevExpress.XtraEditors.GroupControl grpCustomer;
        private DevExpress.XtraEditors.SimpleButton btnAddCustomer;
        private DevExpress.XtraEditors.TextEdit txtCustomerTitle;
        private DevExpress.XtraEditors.LabelControl lblCustomerTitle;
        private DevExpress.XtraEditors.TextEdit txtCustomerCode;
        private DevExpress.XtraEditors.LabelControl lblCustomerCode;
        private DevExpress.XtraEditors.GroupControl grpInvoice;
        private DevExpress.XtraEditors.SimpleButton btnAddInvoice;
        private DevExpress.XtraEditors.DateEdit dtDueDate;
        private DevExpress.XtraEditors.LabelControl lblDueDate;
        private DevExpress.XtraEditors.TextEdit txtInvoiceAmount;
        private DevExpress.XtraEditors.LabelControl lblInvoiceAmount;
        private DevExpress.XtraEditors.DateEdit dtInvoiceDate;
        private DevExpress.XtraEditors.LabelControl lblInvoiceDate;
        private DevExpress.XtraEditors.LookUpEdit lueInvoiceCustomer;
        private DevExpress.XtraEditors.LabelControl lblInvoiceCustomer;
        private DevExpress.XtraEditors.GroupControl grpPayment;
        private DevExpress.XtraEditors.SimpleButton btnAddPayment;
        private DevExpress.XtraEditors.DateEdit dtPaymentDate;
        private DevExpress.XtraEditors.TextEdit txtPaymentAmount;
        private DevExpress.XtraEditors.LabelControl lblPaymentAmount;
        private DevExpress.XtraEditors.LabelControl lblPaymentDate;
        private DevExpress.XtraEditors.LookUpEdit luePaymentCustomer;
        private DevExpress.XtraEditors.LabelControl lblPaymentCustomer;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl2;
        private DevExpress.XtraGrid.GridControl gridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraEditors.GroupControl grpTransactions;
        private DevExpress.XtraEditors.LabelControl lblTransactionsTitle;
        private DevExpress.XtraGrid.GridControl gridTransactions;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewTransactions;
    }
}
