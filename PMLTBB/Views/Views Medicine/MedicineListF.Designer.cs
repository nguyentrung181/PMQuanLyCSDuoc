namespace PMLTBB.Views
{
    partial class MedicineListF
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MedicineListF));
            this.tileNavPane1 = new DevExpress.XtraBars.Navigation.TileNavPane();
            this.btnAdd = new DevExpress.XtraBars.Navigation.NavButton();
            this.btnUpdate = new DevExpress.XtraBars.Navigation.NavButton();
            this.btnDeletee = new DevExpress.XtraBars.Navigation.NavButton();
            this.btnView = new DevExpress.XtraBars.Navigation.NavButton();
            this.btnReload = new DevExpress.XtraBars.Navigation.NavButton();
            this.btnImportExcel = new DevExpress.XtraBars.Navigation.NavButton();
            this.btnExportExcel = new DevExpress.XtraBars.Navigation.NavButton();
            this.btnExample = new DevExpress.XtraBars.Navigation.NavButton();
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.gridSplitContainer1 = new DevExpress.XtraGrid.GridSplitContainer();
            this.gridThuoc = new DevExpress.XtraGrid.GridControl();
            this.gridViewThuoc = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn3 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn4 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn5 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn6 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn7 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn8 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn9 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn10 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn11 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn12 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn13 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn14 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Root = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.behaviorManager1 = new DevExpress.Utils.Behaviors.BehaviorManager(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.tileNavPane1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSplitContainer1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridSplitContainer1.Panel1)).BeginInit();
            this.gridSplitContainer1.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSplitContainer1.Panel2)).BeginInit();
            this.gridSplitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridThuoc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewThuoc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // tileNavPane1
            // 
            this.tileNavPane1.Buttons.Add(this.btnAdd);
            this.tileNavPane1.Buttons.Add(this.btnUpdate);
            this.tileNavPane1.Buttons.Add(this.btnDeletee);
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
            this.tileNavPane1.Size = new System.Drawing.Size(1218, 40);
            this.tileNavPane1.TabIndex = 0;
            this.tileNavPane1.Text = "tileNavPane1";
            // 
            // btnAdd
            // 
            this.btnAdd.Alignment = DevExpress.XtraBars.Navigation.NavButtonAlignment.Left;
            this.btnAdd.Caption = "Thêm";
            this.btnAdd.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.ImageOptions.Image")));
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.ElementClick += new DevExpress.XtraBars.Navigation.NavElementClickEventHandler(this.navAdd_ElementClick);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Alignment = DevExpress.XtraBars.Navigation.NavButtonAlignment.Left;
            this.btnUpdate.Caption = "Cập nhật";
            this.btnUpdate.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnUpdate.ImageOptions.Image")));
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.ElementClick += new DevExpress.XtraBars.Navigation.NavElementClickEventHandler(this.btnUpdate_ElementClick);
            // 
            // btnDeletee
            // 
            this.btnDeletee.Alignment = DevExpress.XtraBars.Navigation.NavButtonAlignment.Left;
            this.btnDeletee.Caption = "Xóa thuốc";
            this.btnDeletee.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnDeletee.ImageOptions.Image")));
            this.btnDeletee.Name = "btnDeletee";
            this.btnDeletee.ElementClick += new DevExpress.XtraBars.Navigation.NavElementClickEventHandler(this.btnDeletee_ElementClick);
            // 
            // btnView
            // 
            this.btnView.Alignment = DevExpress.XtraBars.Navigation.NavButtonAlignment.Left;
            this.btnView.Caption = "Xem thuốc";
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
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.gridSplitContainer1);
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl1.Location = new System.Drawing.Point(0, 40);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.Root = this.Root;
            this.layoutControl1.Size = new System.Drawing.Size(1218, 503);
            this.layoutControl1.TabIndex = 1;
            this.layoutControl1.Text = "layoutControl1";
            // 
            // gridSplitContainer1
            // 
            this.gridSplitContainer1.Grid = this.gridThuoc;
            this.gridSplitContainer1.Location = new System.Drawing.Point(12, 12);
            this.gridSplitContainer1.Name = "gridSplitContainer1";
            // 
            // gridSplitContainer1.Panel1
            // 
            this.gridSplitContainer1.Panel1.Controls.Add(this.gridThuoc);
            this.gridSplitContainer1.Size = new System.Drawing.Size(1194, 479);
            this.gridSplitContainer1.TabIndex = 4;
            // 
            // gridThuoc
            // 
            this.gridThuoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridThuoc.Location = new System.Drawing.Point(0, 0);
            this.gridThuoc.MainView = this.gridViewThuoc;
            this.gridThuoc.Name = "gridThuoc";
            this.gridThuoc.Size = new System.Drawing.Size(1194, 479);
            this.gridThuoc.TabIndex = 4;
            this.gridThuoc.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewThuoc});
            // 
            // gridViewThuoc
            // 
            this.gridViewThuoc.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1,
            this.gridColumn2,
            this.gridColumn3,
            this.gridColumn4,
            this.gridColumn5,
            this.gridColumn6,
            this.gridColumn7,
            this.gridColumn8,
            this.gridColumn9,
            this.gridColumn10,
            this.gridColumn11,
            this.gridColumn12,
            this.gridColumn13,
            this.gridColumn14});
            this.gridViewThuoc.GridControl = this.gridThuoc;
            this.gridViewThuoc.Name = "gridViewThuoc";
            this.gridViewThuoc.OptionsFind.AlwaysVisible = true;
            this.gridViewThuoc.OptionsFind.FindNullPrompt = "Hãy nhập từ khóa....";
            this.gridViewThuoc.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.gridViewThuoc.CustomColumnDisplayText += new DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventHandler(this.gridViewThuoc_CustomColumnDisplayText);
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Mã cơ sở";
            this.gridColumn1.FieldName = "MaCoSo";
            this.gridColumn1.MinWidth = 25;
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 13;
            this.gridColumn1.Width = 94;
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "Tên thuốc";
            this.gridColumn2.FieldName = "TenThuoc";
            this.gridColumn2.MinWidth = 22;
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 0;
            this.gridColumn2.Width = 82;
            // 
            // gridColumn3
            // 
            this.gridColumn3.Caption = "Số đăng ký";
            this.gridColumn3.FieldName = "SoDangKy";
            this.gridColumn3.MinWidth = 22;
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.Visible = true;
            this.gridColumn3.VisibleIndex = 1;
            this.gridColumn3.Width = 82;
            // 
            // gridColumn4
            // 
            this.gridColumn4.Caption = "Tên hoạt chất";
            this.gridColumn4.FieldName = "TenHoatChat";
            this.gridColumn4.MinWidth = 22;
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.Visible = true;
            this.gridColumn4.VisibleIndex = 2;
            this.gridColumn4.Width = 82;
            // 
            // gridColumn5
            // 
            this.gridColumn5.Caption = "Nồng độ hàm lượng";
            this.gridColumn5.FieldName = "NongDoHamLuong";
            this.gridColumn5.MinWidth = 22;
            this.gridColumn5.Name = "gridColumn5";
            this.gridColumn5.Visible = true;
            this.gridColumn5.VisibleIndex = 3;
            this.gridColumn5.Width = 82;
            // 
            // gridColumn6
            // 
            this.gridColumn6.Caption = "Quy cách đóng gói";
            this.gridColumn6.FieldName = "QuyCachDongGoi";
            this.gridColumn6.MinWidth = 22;
            this.gridColumn6.Name = "gridColumn6";
            this.gridColumn6.Visible = true;
            this.gridColumn6.VisibleIndex = 4;
            this.gridColumn6.Width = 82;
            // 
            // gridColumn7
            // 
            this.gridColumn7.Caption = "Hãng sản xuất";
            this.gridColumn7.FieldName = "HangSanXuat";
            this.gridColumn7.MinWidth = 22;
            this.gridColumn7.Name = "gridColumn7";
            this.gridColumn7.Visible = true;
            this.gridColumn7.VisibleIndex = 5;
            this.gridColumn7.Width = 82;
            // 
            // gridColumn8
            // 
            this.gridColumn8.Caption = "Nước sản xuất";
            this.gridColumn8.FieldName = "NuocSanXuat";
            this.gridColumn8.MinWidth = 22;
            this.gridColumn8.Name = "gridColumn8";
            this.gridColumn8.Visible = true;
            this.gridColumn8.VisibleIndex = 6;
            this.gridColumn8.Width = 82;
            // 
            // gridColumn9
            // 
            this.gridColumn9.Caption = "Đơn vị tính";
            this.gridColumn9.FieldName = "DonViTinh";
            this.gridColumn9.MinWidth = 22;
            this.gridColumn9.Name = "gridColumn9";
            this.gridColumn9.Visible = true;
            this.gridColumn9.VisibleIndex = 7;
            this.gridColumn9.Width = 82;
            // 
            // gridColumn10
            // 
            this.gridColumn10.Caption = "Dạng bào chế";
            this.gridColumn10.FieldName = "DangBaoChe";
            this.gridColumn10.MinWidth = 22;
            this.gridColumn10.Name = "gridColumn10";
            this.gridColumn10.Visible = true;
            this.gridColumn10.VisibleIndex = 8;
            this.gridColumn10.Width = 82;
            // 
            // gridColumn11
            // 
            this.gridColumn11.Caption = "Đơn vị đóng gói nhỏ nhất";
            this.gridColumn11.FieldName = "DonViDongGoiNhoNhat";
            this.gridColumn11.MinWidth = 22;
            this.gridColumn11.Name = "gridColumn11";
            this.gridColumn11.Visible = true;
            this.gridColumn11.VisibleIndex = 9;
            this.gridColumn11.Width = 82;
            // 
            // gridColumn12
            // 
            this.gridColumn12.Caption = "Giá kê khai";
            this.gridColumn12.FieldName = "GiaKeKhai";
            this.gridColumn12.MinWidth = 22;
            this.gridColumn12.Name = "gridColumn12";
            this.gridColumn12.Visible = true;
            this.gridColumn12.VisibleIndex = 10;
            this.gridColumn12.Width = 82;
            // 
            // gridColumn13
            // 
            this.gridColumn13.Caption = "Giá bán buôn";
            this.gridColumn13.FieldName = "GiaBanBuon";
            this.gridColumn13.MinWidth = 22;
            this.gridColumn13.Name = "gridColumn13";
            this.gridColumn13.Visible = true;
            this.gridColumn13.VisibleIndex = 11;
            this.gridColumn13.Width = 82;
            // 
            // gridColumn14
            // 
            this.gridColumn14.Caption = "Nhà nhập khẩu";
            this.gridColumn14.FieldName = "NhaNhapKhau";
            this.gridColumn14.MinWidth = 22;
            this.gridColumn14.Name = "gridColumn14";
            this.gridColumn14.Visible = true;
            this.gridColumn14.VisibleIndex = 12;
            this.gridColumn14.Width = 82;
            // 
            // Root
            // 
            this.Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.Root.GroupBordersVisible = false;
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1});
            this.Root.Name = "Root";
            this.Root.Size = new System.Drawing.Size(1218, 503);
            this.Root.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.gridSplitContainer1;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(1198, 483);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // MedicineListF
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1218, 543);
            this.Controls.Add(this.layoutControl1);
            this.Controls.Add(this.tileNavPane1);
            this.IconOptions.Image = ((System.Drawing.Image)(resources.GetObject("MedicineListF.IconOptions.Image")));
            this.Name = "MedicineListF";
            this.Text = "Danh sách thuốc";
            ((System.ComponentModel.ISupportInitialize)(this.tileNavPane1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridSplitContainer1.Panel1)).EndInit();
            this.gridSplitContainer1.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridSplitContainer1.Panel2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridSplitContainer1)).EndInit();
            this.gridSplitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridThuoc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewThuoc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraBars.Navigation.TileNavPane tileNavPane1;
        private DevExpress.XtraBars.Navigation.NavButton btnAdd;
        private DevExpress.XtraBars.Navigation.NavButton btnUpdate;
        private DevExpress.XtraBars.Navigation.NavButton btnReload;
        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraGrid.GridControl gridThuoc;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewThuoc;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn3;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn4;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn5;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn6;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn7;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn8;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn9;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn10;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn11;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn12;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn13;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn14;
        private DevExpress.Utils.Behaviors.BehaviorManager behaviorManager1;
        private DevExpress.XtraGrid.GridSplitContainer gridSplitContainer1;
        private DevExpress.XtraBars.Navigation.NavButton btnDeletee;
        private DevExpress.XtraBars.Navigation.NavButton btnView;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraBars.Navigation.NavButton btnImportExcel;
        private DevExpress.XtraBars.Navigation.NavButton btnExportExcel;
        private DevExpress.XtraBars.Navigation.NavButton btnExample;
    }
}