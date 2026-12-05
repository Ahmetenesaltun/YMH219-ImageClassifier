namespace ImageClassifier
{
    partial class AnaForm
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
            tabAna = new TabControl();
            tabTahmin = new TabPage();
            tabEgitim = new TabPage();
            picGoruntu = new PictureBox();
            btnGorselSec = new Button();
            btnKlasorTahmin = new Button();
            btnKaydet = new Button();
            grpSonuc = new GroupBox();
            lblEtiket = new Label();
            lblGuven = new Label();
            prgGuven = new ProgressBar();
            lvSkorlar = new ListView();
            grpToplu = new GroupBox();
            lvToplu = new ListView();
            lblVeri = new Label();
            txtVeriKlasoru = new TextBox();
            btnKlasorSec = new Button();
            lblEpoch = new Label();
            nudEpoch = new NumericUpDown();
            btnEgit = new Button();
            prgEgitim = new ProgressBar();
            lblEgitimSonuc = new Label();
            txtGunluk = new TextBox();
            statusStrip1 = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            lblModel = new ToolStripStatusLabel();
            tabAna.SuspendLayout();
            tabTahmin.SuspendLayout();
            tabEgitim.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picGoruntu).BeginInit();
            grpSonuc.SuspendLayout();
            grpToplu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudEpoch).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            //
            // tabAna
            //
            tabAna.Controls.Add(tabTahmin);
            tabAna.Controls.Add(tabEgitim);
            tabAna.Dock = DockStyle.Fill;
            tabAna.Font = new Font("Segoe UI", 9.5F);
            tabAna.Size = new Size(1000, 618);
            tabAna.TabIndex = 0;
            tabAna.Name = "tabAna";
            //
            // tabTahmin
            //
            tabTahmin.Controls.Add(picGoruntu);
            tabTahmin.Controls.Add(btnGorselSec);
            tabTahmin.Controls.Add(btnKlasorTahmin);
            tabTahmin.Controls.Add(btnKaydet);
            tabTahmin.Controls.Add(grpSonuc);
            tabTahmin.Controls.Add(grpToplu);
            tabTahmin.Padding = new Padding(8);
            tabTahmin.Location = new Point(4, 26);
            tabTahmin.Size = new Size(992, 588);
            tabTahmin.Text = "Tahmin";
            tabTahmin.UseVisualStyleBackColor = true;
            tabTahmin.Name = "tabTahmin";
            //
            // tabEgitim
            //
            tabEgitim.Controls.Add(lblVeri);
            tabEgitim.Controls.Add(txtVeriKlasoru);
            tabEgitim.Controls.Add(btnKlasorSec);
            tabEgitim.Controls.Add(lblEpoch);
            tabEgitim.Controls.Add(nudEpoch);
            tabEgitim.Controls.Add(btnEgit);
            tabEgitim.Controls.Add(prgEgitim);
            tabEgitim.Controls.Add(lblEgitimSonuc);
            tabEgitim.Controls.Add(txtGunluk);
            tabEgitim.Padding = new Padding(8);
            tabEgitim.Location = new Point(4, 26);
            tabEgitim.Size = new Size(992, 588);
            tabEgitim.Text = "Model Eğitimi";
            tabEgitim.UseVisualStyleBackColor = true;
            tabEgitim.Name = "tabEgitim";
            //
            // picGoruntu
            //
            picGoruntu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            picGoruntu.BackColor = Color.FromArgb(32, 32, 32);
            picGoruntu.BorderStyle = BorderStyle.FixedSingle;
            picGoruntu.Location = new Point(10, 10);
            picGoruntu.Size = new Size(470, 480);
            picGoruntu.SizeMode = PictureBoxSizeMode.Zoom;
            picGoruntu.TabStop = false;
            picGoruntu.Name = "picGoruntu";
            //
            // btnGorselSec
            //
            btnGorselSec.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnGorselSec.Location = new Point(10, 500);
            btnGorselSec.Size = new Size(130, 34);
            btnGorselSec.TabIndex = 0;
            btnGorselSec.Text = "&Görüntü Seç...";
            btnGorselSec.UseVisualStyleBackColor = true;
            btnGorselSec.Click += btnGorselSec_Click;
            btnGorselSec.Name = "btnGorselSec";
            //
            // btnKlasorTahmin
            //
            btnKlasorTahmin.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnKlasorTahmin.Location = new Point(146, 500);
            btnKlasorTahmin.Size = new Size(196, 34);
            btnKlasorTahmin.TabIndex = 1;
            btnKlasorTahmin.Text = "&Klasördeki Tüm Görüntüler...";
            btnKlasorTahmin.UseVisualStyleBackColor = true;
            btnKlasorTahmin.Click += btnKlasorTahmin_Click;
            btnKlasorTahmin.Name = "btnKlasorTahmin";
            //
            // btnKaydet
            //
            btnKaydet.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnKaydet.Location = new Point(348, 500);
            btnKaydet.Size = new Size(132, 34);
            btnKaydet.TabIndex = 2;
            btnKaydet.Text = "CSV olarak Ka&ydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            btnKaydet.Enabled = false;
            btnKaydet.Name = "btnKaydet";
            //
            // grpSonuc
            //
            grpSonuc.Controls.Add(lblEtiket);
            grpSonuc.Controls.Add(lblGuven);
            grpSonuc.Controls.Add(prgGuven);
            grpSonuc.Controls.Add(lvSkorlar);
            grpSonuc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpSonuc.Location = new Point(494, 4);
            grpSonuc.Size = new Size(484, 250);
            grpSonuc.TabStop = false;
            grpSonuc.Text = "Tahmin sonucu";
            grpSonuc.Name = "grpSonuc";
            //
            // lblEtiket
            //
            lblEtiket.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblEtiket.ForeColor = Color.DimGray;
            lblEtiket.Location = new Point(12, 24);
            lblEtiket.Size = new Size(460, 44);
            lblEtiket.Text = "—";
            lblEtiket.Name = "lblEtiket";
            //
            // lblGuven
            //
            lblGuven.AutoSize = true;
            lblGuven.Font = new Font("Segoe UI", 10.5F);
            lblGuven.Location = new Point(14, 72);
            lblGuven.Text = "Güven skoru: -";
            lblGuven.Name = "lblGuven";
            //
            // prgGuven
            //
            prgGuven.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            prgGuven.Location = new Point(14, 98);
            prgGuven.Size = new Size(456, 16);
            prgGuven.Name = "prgGuven";
            //
            // lvSkorlar
            //
            lvSkorlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lvSkorlar.FullRowSelect = true;
            lvSkorlar.GridLines = true;
            lvSkorlar.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lvSkorlar.Location = new Point(14, 124);
            lvSkorlar.Size = new Size(456, 114);
            lvSkorlar.TabIndex = 3;
            lvSkorlar.View = View.Details;
            lvSkorlar.Name = "lvSkorlar";
            //
            // grpToplu
            //
            grpToplu.Controls.Add(lvToplu);
            grpToplu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpToplu.Location = new Point(494, 260);
            grpToplu.Size = new Size(484, 274);
            grpToplu.TabStop = false;
            grpToplu.Text = "Toplu tahmin sonuçları";
            grpToplu.Name = "grpToplu";
            //
            // lvToplu
            //
            lvToplu.Dock = DockStyle.Fill;
            lvToplu.FullRowSelect = true;
            lvToplu.GridLines = true;
            lvToplu.TabIndex = 4;
            lvToplu.View = View.Details;
            lvToplu.SelectedIndexChanged += lvToplu_SelectedIndexChanged;
            lvToplu.Name = "lvToplu";
            //
            // lblVeri
            //
            lblVeri.AutoSize = true;
            lblVeri.Location = new Point(12, 18);
            lblVeri.Text = "Veri klasörü (alt klasör adı = kategori):";
            lblVeri.Name = "lblVeri";
            //
            // txtVeriKlasoru
            //
            txtVeriKlasoru.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtVeriKlasoru.Location = new Point(12, 42);
            txtVeriKlasoru.Size = new Size(820, 24);
            txtVeriKlasoru.TabIndex = 0;
            txtVeriKlasoru.Name = "txtVeriKlasoru";
            //
            // btnKlasorSec
            //
            btnKlasorSec.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnKlasorSec.Location = new Point(840, 40);
            btnKlasorSec.Size = new Size(138, 30);
            btnKlasorSec.TabIndex = 1;
            btnKlasorSec.Text = "Klasör Seç...";
            btnKlasorSec.UseVisualStyleBackColor = true;
            btnKlasorSec.Click += btnKlasorSec_Click;
            btnKlasorSec.Name = "btnKlasorSec";
            //
            // lblEpoch
            //
            lblEpoch.AutoSize = true;
            lblEpoch.Location = new Point(12, 86);
            lblEpoch.Text = "Epoch sayısı:";
            lblEpoch.Name = "lblEpoch";
            //
            // nudEpoch
            //
            nudEpoch.Location = new Point(104, 83);
            nudEpoch.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            nudEpoch.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            nudEpoch.Size = new Size(70, 24);
            nudEpoch.TabIndex = 2;
            nudEpoch.Value = new decimal(new int[] { 40, 0, 0, 0 });
            nudEpoch.Name = "nudEpoch";
            //
            // btnEgit
            //
            btnEgit.BackColor = Color.FromArgb(220, 235, 250);
            btnEgit.Location = new Point(190, 78);
            btnEgit.Size = new Size(150, 34);
            btnEgit.TabIndex = 3;
            btnEgit.Text = "Modeli &Eğit";
            btnEgit.UseVisualStyleBackColor = false;
            btnEgit.Click += btnEgit_Click;
            btnEgit.Name = "btnEgit";
            //
            // prgEgitim
            //
            prgEgitim.Location = new Point(352, 84);
            prgEgitim.MarqueeAnimationSpeed = 30;
            prgEgitim.Size = new Size(260, 22);
            prgEgitim.Style = ProgressBarStyle.Marquee;
            prgEgitim.Visible = false;
            prgEgitim.Name = "prgEgitim";
            //
            // lblEgitimSonuc
            //
            lblEgitimSonuc.AutoSize = true;
            lblEgitimSonuc.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblEgitimSonuc.Location = new Point(624, 86);
            lblEgitimSonuc.Text = "";
            lblEgitimSonuc.Name = "lblEgitimSonuc";
            //
            // txtGunluk
            //
            txtGunluk.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtGunluk.BackColor = Color.FromArgb(250, 250, 250);
            txtGunluk.Font = new Font("Consolas", 9F);
            txtGunluk.Location = new Point(12, 124);
            txtGunluk.Multiline = true;
            txtGunluk.ReadOnly = true;
            txtGunluk.ScrollBars = ScrollBars.Both;
            txtGunluk.Size = new Size(966, 410);
            txtGunluk.TabIndex = 4;
            txtGunluk.WordWrap = false;
            txtGunluk.Name = "txtGunluk";
            //
            // statusStrip1
            //
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblDurum, lblModel });
            statusStrip1.Location = new Point(0, 618);
            statusStrip1.Size = new Size(1000, 24);
            statusStrip1.Name = "statusStrip1";
            //
            // lblDurum
            //
            lblDurum.Spring = true;
            lblDurum.Text = "Hazır";
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            lblDurum.Name = "lblDurum";
            //
            // lblModel
            //
            lblModel.Text = "Model: yüklenmedi";
            lblModel.Name = "lblModel";
            //
            // AnaForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 642);
            Controls.Add(tabAna);
            Controls.Add(statusStrip1);
            MinimumSize = new Size(960, 600);
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ML.NET Görüntü Sınıflandırma - YMH219";
            FormClosing += AnaForm_FormClosing;
            Load += AnaForm_Load;
            tabAna.ResumeLayout(false);
            tabAna.PerformLayout();
            tabTahmin.ResumeLayout(false);
            tabTahmin.PerformLayout();
            tabEgitim.ResumeLayout(false);
            tabEgitim.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picGoruntu).EndInit();
            grpSonuc.ResumeLayout(false);
            grpSonuc.PerformLayout();
            grpToplu.ResumeLayout(false);
            grpToplu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudEpoch).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tabAna;
        private TabPage tabTahmin;
        private TabPage tabEgitim;
        private PictureBox picGoruntu;
        private Button btnGorselSec;
        private Button btnKlasorTahmin;
        private Button btnKaydet;
        private GroupBox grpSonuc;
        private Label lblEtiket;
        private Label lblGuven;
        private ProgressBar prgGuven;
        private ListView lvSkorlar;
        private GroupBox grpToplu;
        private ListView lvToplu;
        private Label lblVeri;
        private TextBox txtVeriKlasoru;
        private Button btnKlasorSec;
        private Label lblEpoch;
        private NumericUpDown nudEpoch;
        private Button btnEgit;
        private ProgressBar prgEgitim;
        private Label lblEgitimSonuc;
        private TextBox txtGunluk;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblDurum;
        private ToolStripStatusLabel lblModel;
    }
}
