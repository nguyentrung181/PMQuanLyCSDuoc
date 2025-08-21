namespace PMLTBB.Views.Views_Medicine
{
    partial class DefaultOptionMedicineF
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DefaultOptionMedicineF));
            this.tileNavPane1 = new DevExpress.XtraBars.Navigation.TileNavPane();
            this.btnAdd = new DevExpress.XtraBars.Navigation.NavButton();
            this.btnExcelImport = new DevExpress.XtraBars.Navigation.NavButton();
            this.btnExxport = new DevExpress.XtraBars.Navigation.NavButton();
            this.gridControlOptions = new DevExpress.XtraGrid.GridControl();
            this.gridViewOptions = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.gridColumn1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridColumn2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.btnDelete = new DevExpress.XtraBars.Navigation.NavButton();
            this.btnDemo = new DevExpress.XtraBars.Navigation.NavButton();
            ((System.ComponentModel.ISupportInitialize)(this.tileNavPane1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControlOptions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewOptions)).BeginInit();
            this.SuspendLayout();
            // 
            // tileNavPane1
            // 
            this.tileNavPane1.Buttons.Add(this.btnAdd);
            this.tileNavPane1.Buttons.Add(this.btnDelete);
            this.tileNavPane1.Buttons.Add(this.btnExcelImport);
            this.tileNavPane1.Buttons.Add(this.btnExxport);
            this.tileNavPane1.Buttons.Add(this.btnDemo);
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
            this.tileNavPane1.Size = new System.Drawing.Size(1034, 40);
            this.tileNavPane1.TabIndex = 0;
            this.tileNavPane1.Text = "tileNavPane1";
            // 
            // btnAdd
            // 
            this.btnAdd.Alignment = DevExpress.XtraBars.Navigation.NavButtonAlignment.Left;
            this.btnAdd.Caption = "Thêm Thuộc tính";
            this.btnAdd.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnAdd.ImageOptions.Image")));
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.ElementClick += new DevExpress.XtraBars.Navigation.NavElementClickEventHandler(this.btnAdd_ElementClick);
            // 
            // btnExcelImport
            // 
            this.btnExcelImport.Alignment = DevExpress.XtraBars.Navigation.NavButtonAlignment.Right;
            this.btnExcelImport.Caption = "Cập nhật từ Excel";
            this.btnExcelImport.Name = "btnExcelImport";
            this.btnExcelImport.ElementClick += new DevExpress.XtraBars.Navigation.NavElementClickEventHandler(this.btnExcelImport_ElementClick);
            // 
            // btnExxport
            // 
            this.btnExxport.Alignment = DevExpress.XtraBars.Navigation.NavButtonAlignment.Right;
            this.btnExxport.Caption = "Xuất ra Excel";
            this.btnExxport.Name = "btnExxport";
            this.btnExxport.ElementClick += new DevExpress.XtraBars.Navigation.NavElementClickEventHandler(this.btnExxport_ElementClick);
            // 
            // gridControlOptions
            // 
            this.gridControlOptions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControlOptions.Location = new System.Drawing.Point(0, 40);
            this.gridControlOptions.MainView = this.gridViewOptions;
            this.gridControlOptions.Name = "gridControlOptions";
            this.gridControlOptions.Size = new System.Drawing.Size(1034, 489);
            this.gridControlOptions.TabIndex = 1;
            this.gridControlOptions.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridViewOptions});
            this.gridControlOptions.Load += new System.EventHandler(this.gridControlOptions_Load);
            // 
            // gridViewOptions
            // 
            this.gridViewOptions.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.gridColumn1,
            this.gridColumn2});
            this.gridViewOptions.GridControl = this.gridControlOptions;
            this.gridViewOptions.Name = "gridViewOptions";
            this.gridViewOptions.OptionsBehavior.ReadOnly = true;
            // 
            // gridColumn1
            // 
            this.gridColumn1.Caption = "Loại thuộc tính";
            this.gridColumn1.FieldName = "LoaiThuocTinh";
            this.gridColumn1.MinWidth = 25;
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.Visible = true;
            this.gridColumn1.VisibleIndex = 0;
            this.gridColumn1.Width = 94;
            // 
            // gridColumn2
            // 
            this.gridColumn2.Caption = "Danh sách giá trị";
            this.gridColumn2.FieldName = "DanhSachGiaTri";
            this.gridColumn2.MinWidth = 25;
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.Visible = true;
            this.gridColumn2.VisibleIndex = 1;
            this.gridColumn2.Width = 94;
            // 
            // btnDelete
            // 
            this.btnDelete.Alignment = DevExpress.XtraBars.Navigation.NavButtonAlignment.Left;
            this.btnDelete.Caption = "Xóa thuộc tính";
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.ElementClick += new DevExpress.XtraBars.Navigation.NavElementClickEventHandler(this.btnDelete_ElementClick);
            // 
            // btnDemo
            // 
            this.btnDemo.Alignment = DevExpress.XtraBars.Navigation.NavButtonAlignment.Right;
            this.btnDemo.Caption = "Mẫu nhập";
            this.btnDemo.Name = "btnDemo";
            // 
            // DefaultOptionMedicineF
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1034, 529);
            this.Controls.Add(this.gridControlOptions);
            this.Controls.Add(this.tileNavPane1);
            this.IconOptions.Image = ((System.Drawing.Image)(resources.GetObject("DefaultOptionMedicineF.IconOptions.Image")));
            this.Name = "DefaultOptionMedicineF";
            this.Text = "MedicineDefaultUnit";
            ((System.ComponentModel.ISupportInitialize)(this.tileNavPane1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridControlOptions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridViewOptions)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraBars.Navigation.TileNavPane tileNavPane1;
        private DevExpress.XtraGrid.GridControl gridControlOptions;
        private DevExpress.XtraGrid.Views.Grid.GridView gridViewOptions;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumn2;
        private DevExpress.XtraBars.Navigation.NavButton btnAdd;
        private DevExpress.XtraBars.Navigation.NavButton btnExcelImport;
        private DevExpress.XtraBars.Navigation.NavButton btnExxport;
        private DevExpress.XtraBars.Navigation.NavButton btnDelete;
        private DevExpress.XtraBars.Navigation.NavButton btnDemo;
    }
}