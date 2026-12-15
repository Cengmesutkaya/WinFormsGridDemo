namespace WinFormsGridDemo
{
    partial class Form1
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
            btnDelete = new DevExpress.XtraEditors.SimpleButton();
            chartControl = new DevExpress.XtraCharts.ChartControl();
            btnAdd = new DevExpress.XtraEditors.SimpleButton();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            gridControl = new DevExpress.XtraGrid.GridControl();
            splitContainerControl1 = new DevExpress.XtraEditors.SplitContainerControl();
            panelControl2 = new DevExpress.XtraEditors.PanelControl();
            panelControl1 = new DevExpress.XtraEditors.PanelControl();
            btnUpdate = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)chartControl).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridControl).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainerControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainerControl1.Panel1).BeginInit();
            splitContainerControl1.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerControl1.Panel2).BeginInit();
            splitContainerControl1.Panel2.SuspendLayout();
            splitContainerControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)panelControl2).BeginInit();
            panelControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)panelControl1).BeginInit();
            panelControl1.SuspendLayout();
            SuspendLayout();
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(3, 75);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(98, 52);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "Sil";
            btnDelete.Click += btnDelete_Click;
            // 
            // chartControl
            // 
            chartControl.Dock = DockStyle.Fill;
            chartControl.Location = new Point(2, 2);
            chartControl.Name = "chartControl";
            chartControl.Size = new Size(895, 233);
            chartControl.TabIndex = 3;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(3, 3);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(98, 52);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Ekle";
            btnAdd.Click += btnAdd_Click;
            // 
            // gridView1
            // 
            gridView1.GridControl = gridControl;
            gridView1.Name = "gridView1";
            // 
            // gridControl
            // 
            gridControl.Dock = DockStyle.Fill;
            gridControl.Location = new Point(2, 2);
            gridControl.MainView = gridView1;
            gridControl.Name = "gridControl";
            gridControl.Size = new Size(895, 261);
            gridControl.TabIndex = 1;
            gridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // splitContainerControl1
            // 
            splitContainerControl1.Dock = DockStyle.Fill;
            splitContainerControl1.Location = new Point(0, 0);
            splitContainerControl1.Name = "splitContainerControl1";
            // 
            // splitContainerControl1.Panel1
            // 
            splitContainerControl1.Panel1.Controls.Add(btnUpdate);
            splitContainerControl1.Panel1.Controls.Add(btnAdd);
            splitContainerControl1.Panel1.Controls.Add(btnDelete);
            splitContainerControl1.Panel1.Text = "Panel1";
            // 
            // splitContainerControl1.Panel2
            // 
            splitContainerControl1.Panel2.Controls.Add(panelControl2);
            splitContainerControl1.Panel2.Controls.Add(panelControl1);
            splitContainerControl1.Panel2.Text = "Panel2";
            splitContainerControl1.Size = new Size(1128, 771);
            splitContainerControl1.SplitterPosition = 131;
            splitContainerControl1.TabIndex = 5;
            // 
            // panelControl2
            // 
            panelControl2.Controls.Add(chartControl);
            panelControl2.Location = new Point(14, 301);
            panelControl2.Name = "panelControl2";
            panelControl2.Size = new Size(899, 237);
            panelControl2.TabIndex = 5;
            // 
            // panelControl1
            // 
            panelControl1.Controls.Add(gridControl);
            panelControl1.Location = new Point(14, 3);
            panelControl1.Name = "panelControl1";
            panelControl1.Size = new Size(899, 265);
            panelControl1.TabIndex = 4;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(3, 164);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(98, 52);
            btnUpdate.TabIndex = 2;
            btnUpdate.Text = "Düzenle";
            btnUpdate.Click += btnUpdate_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(6F, 13F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1128, 771);
            Controls.Add(splitContainerControl1);
            Name = "Form1";
            Text = "Cari Ekleme İşlemleri";
            ((System.ComponentModel.ISupportInitialize)chartControl).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridControl).EndInit();
            ((System.ComponentModel.ISupportInitialize)splitContainerControl1.Panel1).EndInit();
            splitContainerControl1.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerControl1.Panel2).EndInit();
            splitContainerControl1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerControl1).EndInit();
            splitContainerControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)panelControl2).EndInit();
            panelControl2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)panelControl1).EndInit();
            panelControl1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private DevExpress.XtraEditors.SimpleButton btnDelete;
        private DevExpress.XtraCharts.ChartControl chartControl;
        private DevExpress.XtraEditors.SimpleButton btnAdd;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraGrid.GridControl gridControl;
        private DevExpress.XtraEditors.SplitContainerControl splitContainerControl1;
        private DevExpress.XtraEditors.PanelControl panelControl2;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraEditors.SimpleButton btnUpdate;
    }
}