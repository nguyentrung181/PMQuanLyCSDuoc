namespace PMLTBB.Views.Views_Import
{
    partial class ImportListF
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImportListF));
            this.gridImport = new DevExpress.XtraGrid.GridControl();
            this.gridViewImport = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn6 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn7 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.tileNavPane1 = new DevExpress.XtraBars.Navigation.TileNavPane();
            this.btnAdd = new DevExpress.XtraBars.Navigation.NavButton();
            this.btnUpdate = new DevExpress.XtraBars.Navigation.NavButton();
            this.btnDelete = new DevExpress.XtraBars.Navigation.NavButton();
            this.btnView = new DevExpress.XtraBars.Navigation.NavButton();
            this.btnReload = new DevExpress.XtraBars.Navigation.NavButton();
            this.btnImportExcel = new DevExpress.XtraBars.Navigation.NavButton();
            this.btnExportExcel = new DevExpress.XtraBars.Navigation.NavButton();
            this.btnExample = new DevExpress.XtraBars.Navigation.NavButton();
            this.gridControlChiTiet = new DevExpress.XtraGrid.GridControl();
            this.gridViewChiTiet = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn8 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn9 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn10 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn11 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn12 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn13 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn14 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn15 = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.gridImport)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewImport)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tileNavPane1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControlChiTiet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewChiTiet)).BeginInit();
            this.SuspendLayout();
            // 
            // gridImport
            // 
            this.gridImport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridImport.Location = new System.Drawing.Point(0, 0);
            this.gridImport.MainView = this.gridViewImport;
            this.gridImport.Name = "gridImport";
            this.gridImport.Size = new System.Drawing.Size(1242, 487);
            this.gridImport.TabIndex = 0;
            this.gridImport.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewImport});
            // 
            // gridViewImport
            // 
            this.gridViewImport.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn2,
            this.gridColumn3,
            this.gridColumn4,
            this.gridColumn5,
            this.gridColumn6,
            this.gridColumn7});
            this.gridViewImport.GridControl = this.gridImport;
            this.gridViewImport.Name = "gridViewImport";
            this.gridViewImport.OptionsFind.AlwaysVisible = true;
            this.gridViewImport.OptionsFind.FindMode = DevExpress.XtraEditors.FindMode.Always;
            this.gridViewImport.CustomColumnDisplayText += new DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventHandler(this.gridViewImport_CustomColumnDisplayText);
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "Mã phiếu";
            this.gridColumn2.FieldName = "MaPhieu";
            this.gridColumn2.MinWidth = 25;
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 0;
            this.gridColumn2.Width = 94;
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "Mã cơ sở";
            this.gridColumn3.FieldName = "MaCoSo";
            this.gridColumn3.MinWidth = 25;
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 1;
            this.gridColumn3.Width = 94;
            // 
            // gridColumn4
            // 
            this.gridColumn4.Caption = "Ngày nhập";
            this.gridColumn4.FieldName = "NgayNhap";
            this.gridColumn4.MinWidth = 25;
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.Visible = true;
            this.gridColumn4.VisibleIndex = 2;
            this.gridColumn4.Width = 94;
            // 
            // gridColumn5
            // 
            this.gridColumn5.Caption = "Loại phiếu nhập";
            this.gridColumn5.FieldName = "LoaiPhieuNhap";
            this.gridColumn5.MinWidth = 25;
            this.gridColumn5.Name = "gridColumn5";
            this.gridColumn5.Visible = true;
            this.gridColumn5.VisibleIndex = 3;
            this.gridColumn5.Width = 94;
            // 
            // gridColumn6
            // 
            this.gridColumn6.Caption = "Ghi chú";
            this.gridColumn6.FieldName = "GhiChu";
            this.gridColumn6.MinWidth = 25;
            this.gridColumn6.Name = "gridColumn6";
            this.gridColumn6.Visible = true;
            this.gridColumn6.VisibleIndex = 4;
            this.gridColumn6.Width = 94;
            // 
            // gridColumn7
            // 
            this.gridColumn7.Caption = "Tên cơ sở cung cấp";
            this.gridColumn7.FieldName = "TenCoSoCungCap";
            this.gridColumn7.MinWidth = 25;
            this.gridColumn7.Name = "gridColumn7";
            this.gridColumn7.Visible = true;
            this.gridColumn7.VisibleIndex = 5;
            this.gridColumn7.Width = 94;
            // 
            // tileNavPane1
            // 
            this.tileNavPane1.Buttons.Add(this.btnAdd);
            this.tileNavPane1.Buttons.Add(this.btnUpdate);
            this.tileNavPane1.Buttons.Add(this.btnDelete);
            this.tileNavPane1.Buttons.Add(this.btnView);
            this.tileNavPane1.Buttons.Add(this.btnReload);
            this.tileNavPane1.Buttons.Add(this.btnImportExcel);
            this.tileNavPane1.Buttons.Add(this.btnExportExcel);
            this.tileNavPane1.Buttons.Add(this.btnExample);
            // 
            // tileNavCategory1
            // 
            this.tileNavPane1.DefaultCategory.Name = "tileNavCategory1";
            // 
            // 
            // 
            this.tileNavPane1.DefaultCategory.Tile.DropDownOptions.BeakColor = System.Drawing.Color.Empty;
            this.tileNavPane1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tileNavPane1.Location = new System.Drawing.Point(0, 0);
            this.tileNavPane1.Name = "tileNavPane1";
            this.tileNavPane1.Size = new System.Drawing.Size(1242, 40);
            this.tileNavPane1.TabIndex = 1;
            this.tileNavPane1.Text = "tileNavPane1";
            // 
            // btnAdd
            // 
            this.btnAdd.Alignment = DevExpress.XtraBars.Navigation.NavButtonAlignment.Left;
            this.btnAdd.Caption = "Thêm";
            this.btnAdd.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.ImageOptions.Image")));
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.ElementClick += new DevExpress.XtraBars.Navigation.NavElementClickEventHandler(this.btnAdd_ElementClick);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Alignment = DevExpress.XtraBars.Navigation.NavButtonAlignment.Left;
            this.btnUpdate.Caption = "Cập nhật";
            this.btnUpdate.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnUpdate.ImageOptions.Image")));
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.ElementClick += new DevExpress.XtraBars.Navigation.NavElementClickEventHandler(this.btnUpdate_ElementClick);
            // 
            // btnDelete
            // 
            this.btnDelete.Alignment = DevExpress.XtraBars.Navigation.NavButtonAlignment.Left;
            this.btnDelete.Caption = "Xóa";
            this.btnDelete.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnDelete.ImageOptions.Image")));
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.ElementClick += new DevExpress.XtraBars.Navigation.NavElementClickEventHandler(this.btnDelete_ElementClick);
            // 
            // btnView
            // 
            this.btnView.Alignment = DevExpress.XtraBars.Navigation.NavButtonAlignment.Left;
            this.btnView.Caption = "Xem";
            this.btnView.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnView.ImageOptions.Image")));
            this.btnView.Name = "btnView";
            this.btnView.ElementClick += new DevExpress.XtraBars.Navigation.NavElementClickEventHandler(this.btnView_ElementClick);
            // 
            // btnReload
            // 
            this.btnReload.Alignment = DevExpress.XtraBars.Navigation.NavButtonAlignment.Right;
            this.btnReload.Caption = "Tải lại";
            this.btnReload.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnReload.ImageOptions.Image")));
            this.btnReload.Name = "btnReload";
            this.btnReload.ElementClick += new DevExpress.XtraBars.Navigation.NavElementClickEventHandler(this.btnReload_ElementClick);
            // 
            // btnImportExcel
            // 
            this.btnImportExcel.Alignment = DevExpress.XtraBars.Navigation.NavButtonAlignment.Right;
            this.btnImportExcel.Caption = "Cập nhật từ Excel";
            this.btnImportExcel.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnImportExcel.ImageOptions.Image")));
            this.btnImportExcel.Name = "btnImportExcel";
            this.btnImportExcel.ElementClick += new DevExpress.XtraBars.Navigation.NavElementClickEventHandler(this.btnImportExcel_ElementClick);
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.Alignment = DevExpress.XtraBars.Navigation.NavButtonAlignment.Right;
            this.btnExportExcel.Caption = "Xuất Excel";
            this.btnExportExcel.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnExportExcel.ImageOptions.Image")));
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.ElementClick += new DevExpress.XtraBars.Navigation.NavElementClickEventHandler(this.btnExportExcel_ElementClick);
            // 
            // btnExample
            // 
            this.btnExample.Alignment = DevExpress.XtraBars.Navigation.NavButtonAlignment.Right;
            this.btnExample.Caption = "Mẫu nhập";
            this.btnExample.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnExample.ImageOptions.Image")));
            this.btnExample.Name = "btnExample";
            this.btnExample.ElementClick += new DevExpress.XtraBars.Navigation.NavElementClickEventHandler(this.btnExample_ElementClick);
            // 
            // gridControlChiTiet
            // 
            this.gridControlChiTiet.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.gridControlChiTiet.Location = new System.Drawing.Point(0, 252);
            this.gridControlChiTiet.MainView = this.gridViewChiTiet;
            this.gridControlChiTiet.Name = "gridControlChiTiet";
            this.gridControlChiTiet.Size = new System.Drawing.Size(1242, 235);
            this.gridControlChiTiet.TabIndex = 2;
            this.gridControlChiTiet.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewChiTiet});
            // 
            // gridViewChiTiet
            // 
            this.gridViewChiTiet.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1,
            this.gridColumn8,
            this.gridColumn9,
            this.gridColumn10,
            this.gridColumn11,
            this.gridColumn12,
            this.gridColumn13,
            this.gridColumn14,
            this.gridColumn15});
            this.gridViewChiTiet.GridControl = this.gridControlChiTiet;
            this.gridViewChiTiet.Name = "gridViewChiTiet";
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Mã thuốc";
            this.gridColumn1.FieldName = "MaThuoc";
            this.gridColumn1.MinWidth = 25;
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            this.gridColumn1.Width = 94;
            // 
            // gridColumn8
            // 
            this.gridColumn8.Caption = "Tên thuốc";
            this.gridColumn8.FieldName = "TenThuoc";
            this.gridColumn8.MinWidth = 25;
            this.gridColumn8.Name = "gridColumn8";
            this.gridColumn8.Visible = true;
            this.gridColumn8.VisibleIndex = 1;
            this.gridColumn8.Width = 94;
            // 
            // gridColumn9
            // 
            this.gridColumn9.Caption = "Số lô";
            this.gridColumn9.FieldName = "SoLo";
            this.gridColumn9.MinWidth = 25;
            this.gridColumn9.Name = "gridColumn9";
            this.gridColumn9.Visible = true;
            this.gridColumn9.VisibleIndex = 2;
            this.gridColumn9.Width = 94;
            // 
            // gridColumn10
            // 
            this.gridColumn10.Caption = "Ngày sản xuất";
            this.gridColumn10.FieldName = "NgaySanXuat";
            this.gridColumn10.MinWidth = 25;
            this.gridColumn10.Name = "gridColumn10";
            this.gridColumn10.Visible = true;
            this.gridColumn10.VisibleIndex = 3;
            this.gridColumn10.Width = 94;
            // 
            // gridColumn11
            // 
            this.gridColumn11.Caption = "Hạn dùng";
            this.gridColumn11.FieldName = "HanDung";
            this.gridColumn11.MinWidth = 25;
            this.gridColumn11.Name = "gridColumn11";
            this.gridColumn11.Visible = true;
            this.gridColumn11.VisibleIndex = 4;
            this.gridColumn11.Width = 94;
            // 
            // gridColumn12
            // 
            this.gridColumn12.Caption = "Số đăng ký lưu hành";
            this.gridColumn12.FieldName = "SoDKLH";
            this.gridColumn12.MinWidth = 25;
            this.gridColumn12.Name = "gridColumn12";
            this.gridColumn12.Visible = true;
            this.gridColumn12.VisibleIndex = 5;
            this.gridColumn12.Width = 94;
            // 
            // gridColumn13
            // 
            this.gridColumn13.Caption = "Số lượng";
            this.gridColumn13.FieldName = "SoLuong";
            this.gridColumn13.MinWidth = 25;
            this.gridColumn13.Name = "gridColumn13";
            this.gridColumn13.Visible = true;
            this.gridColumn13.VisibleIndex = 6;
            this.gridColumn13.Width = 94;
            // 
            // gridColumn14
            // 
            this.gridColumn14.Caption = "Đơn giá";
            this.gridColumn14.FieldName = "DonGia";
            this.gridColumn14.MinWidth = 25;
            this.gridColumn14.Name = "gridColumn14";
            this.gridColumn14.Visible = true;
            this.gridColumn14.VisibleIndex = 7;
            this.gridColumn14.Width = 94;
            // 
            // gridColumn15
            // 
            this.gridColumn15.Caption = "Đơn vị tính";
            this.gridColumn15.FieldName = "DonViTinh";
            this.gridColumn15.MinWidth = 25;
            this.gridColumn15.Name = "gridColumn15";
            this.gridColumn15.Visible = true;
            this.gridColumn15.VisibleIndex = 8;
            this.gridColumn15.Width = 94;
            // 
            // ImportListF
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1242, 487);
            this.Controls.Add(this.gridControlChiTiet);
            this.Controls.Add(this.tileNavPane1);
            this.Controls.Add(this.gridImport);
            this.IconOptions.Image = ((System.Drawing.Image)(resources.GetObject("ImportListF.IconOptions.Image")));
            this.Name = "ImportListF";
            this.Text = "Danh sách phiếu nhập";
            this.Load += new System.EventHandler(this.ImportListF_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridImport)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewImport)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tileNavPane1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControlChiTiet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewChiTiet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridImport;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewImport;
        private DevExpress.XtraBars.Navigation.TileNavPane tileNavPane1;
        private DevExpress.XtraBars.Navigation.NavButton btnAdd;
        private DevExpress.XtraBars.Navigation.NavButton btnUpdate;
        private DevExpress.XtraBars.Navigation.NavButton btnDelete;
        private DevExpress.XtraBars.Navigation.NavButton btnView;
        private DevExpress.XtraBars.Navigation.NavButton btnReload;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn6;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn7;
        private DevExpress.XtraGrid.GridControl gridControlChiTiet;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewChiTiet;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn8;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn9;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn10;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn11;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn12;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn13;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn14;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn15;
        private DevExpress.XtraBars.Navigation.NavButton btnImportExcel;
        private DevExpress.XtraBars.Navigation.NavButton btnExportExcel;
        private DevExpress.XtraBars.Navigation.NavButton btnExample;
    }
}