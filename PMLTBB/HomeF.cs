using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using PMLTBB.Views;
using PMLTBB.Support;
using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp;
using PMLTBB.Views.Views_Medicine;


namespace PMLTBB
{
    public partial class HomeF : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        
        public HomeF()
        {
            InitializeComponent();
            panelHome.Dock = DockStyle.Fill;


        }

        private void recentPinItem1_ItemClick(object sender, DevExpress.XtraBars.Ribbon.RecentItemEventArgs e)
        {
            backstageViewControl1.Close();
            panelHome.Controls.Clear();
            var view = new Views.MedicineListF();
            view.TopLevel = false;
            view.Visible = true;
            view.Dock = DockStyle.Fill;
            view.FormBorderStyle = FormBorderStyle.None;

            panelHome.Controls.Add(view);
        }



        private void recentPinItem3_ItemClick(object sender, DevExpress.XtraBars.Ribbon.RecentItemEventArgs e)
        {
            backstageViewControl1.Close();
            panelHome.Controls.Clear();
            var view = new Views.Views_Import.ImportListF();
            view.TopLevel = false;
            view.Visible = true;
            view.Dock = DockStyle.Fill;
            view.FormBorderStyle = FormBorderStyle.None;

            panelHome.Controls.Add(view);
        }

        private void recentPinItem4_ItemClick(object sender, DevExpress.XtraBars.Ribbon.RecentItemEventArgs e)
        {
            backstageViewControl1.Close();
            panelHome.Controls.Clear();
            var view = new Views.Views_Export.ExportListF();
            view.TopLevel = false;
            view.Visible = true;
            view.Dock = DockStyle.Fill;
            view.FormBorderStyle = FormBorderStyle.None;

            panelHome.Controls.Add(view);
        }

        private void HomeF_Load(object sender, EventArgs e)
        {
            FirebaseHelper.InitializeFirebase();
        }

        private void recentPinItem5_ItemClick(object sender, DevExpress.XtraBars.Ribbon.RecentItemEventArgs e)
        {
            backstageViewControl1.Close();
            panelHome.Controls.Clear();
            var view = new DefaultOptionMedicineF();
            view.TopLevel = false;
            view.Visible = true;
            view.Dock = DockStyle.Fill;
            view.FormBorderStyle = FormBorderStyle.None;

            panelHome.Controls.Add(view);
        }

        private void recentPinItem8_ItemClick(object sender, DevExpress.XtraBars.Ribbon.RecentItemEventArgs e)
        {
            backstageViewControl1.Close();
            panelHome.Controls.Clear();
            var view = new Views.Views_Bill.BillListF();
            view.TopLevel = false;
            view.Visible = true;
            view.Dock = DockStyle.Fill;
            view.FormBorderStyle = FormBorderStyle.None;

            panelHome.Controls.Add(view);
        }
    }
}