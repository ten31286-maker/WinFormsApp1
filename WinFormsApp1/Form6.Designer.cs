namespace WinFormsApp1
{
    partial class Form6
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

        private void InitializeComponent()
        {
            lblTitle = new Label();
            pnlChart = new Panel();
            gbPopularTours = new GroupBox();
            pnlProgressBars = new Panel();
            pnlButtons = new Panel();
            btnExport = new Button();
            btnRefresh = new Button();
            btnClose = new Button();
            pnlChart.SuspendLayout();
            gbPopularTours.SuspendLayout();
            pnlButtons.SuspendLayout();
            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "📊 Отчеты и аналитика";

            // pnlChart
            pnlChart.BackColor = Color.White;
            pnlChart.BorderStyle = BorderStyle.FixedSingle;
            pnlChart.Location = new Point(20, 60);
            pnlChart.Name = "pnlChart";
            pnlChart.Size = new Size(720, 280);
            pnlChart.TabIndex = 0;
            pnlChart.Paint += PnlChart_Paint;

            // gbPopularTours
            gbPopularTours.BackColor = Color.White;
            gbPopularTours.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gbPopularTours.ForeColor = Color.FromArgb(44, 62, 80);
            gbPopularTours.Location = new Point(20, 350);
            gbPopularTours.Name = "gbPopularTours";
            gbPopularTours.Size = new Size(720, 200);
            gbPopularTours.TabIndex = 1;
            gbPopularTours.TabStop = false;
            gbPopularTours.Text = "🏆 Популярные направления";

            // pnlProgressBars
            pnlProgressBars.AutoScroll = true;
            pnlProgressBars.Location = new Point(10, 35);
            pnlProgressBars.Name = "pnlProgressBars";
            pnlProgressBars.Size = new Size(700, 155);
            pnlProgressBars.TabIndex = 0;

            gbPopularTours.Controls.Add(pnlProgressBars);

            // pnlButtons
            pnlButtons.Location = new Point(20, 560);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(720, 50);

            // btnExport
            btnExport.Location = new Point(0, 0);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(240, 40);
            btnExport.TabIndex = 0;
            btnExport.Text = "📥 Экспорт в Excel";
            btnExport.Click += BtnExport_Click;

            // btnRefresh
            btnRefresh.Location = new Point(240, 0);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(240, 40);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "🔄 Обновить";
            btnRefresh.Click += BtnRefresh_Click;

            // btnClose
            btnClose.Location = new Point(480, 0);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(240, 40);
            btnClose.TabIndex = 2;
            btnClose.Text = "❌ Закрыть";
            btnClose.Click += BtnClose_Click;

            pnlButtons.Controls.Add(btnExport);
            pnlButtons.Controls.Add(btnRefresh);
            pnlButtons.Controls.Add(btnClose);

            // Form6
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 245, 245);
            ClientSize = new Size(760, 620);
            Controls.Add(lblTitle);
            Controls.Add(pnlChart);
            Controls.Add(gbPopularTours);
            Controls.Add(pnlButtons);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form6";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Отчеты - Турагентство";
            pnlChart.ResumeLayout(false);
            gbPopularTours.ResumeLayout(false);
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #region Windows Form Designer generated code
        #endregion

        private Label lblTitle;
        private Panel pnlChart;
        private GroupBox gbPopularTours;
        private Panel pnlProgressBars;
        private Panel pnlButtons;
        private Button btnExport;
        private Button btnRefresh;
        private Button btnClose;
    }
}
