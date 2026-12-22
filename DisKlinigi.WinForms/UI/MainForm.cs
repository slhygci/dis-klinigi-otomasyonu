using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DisKlinigi.WinForms.Data;
using DisKlinigi.WinForms.UI.Controls;
using DisKlinigi.WinForms.UI.Management;

namespace DisKlinigi.WinForms.UI
{
    internal sealed class MainForm : Form
    {
        private Label _aktifHasta;
        private Label _bugunRandevu;
        private Label _gelecekRandevu;
        private Label _toplamTedavi;
        private Label _aylikGelir;
        private Label _kalanBakiye;
        private Label _connectionLabel;
        private bool _connectionWarningShown;

        public MainForm()
        {
            Text = "DisKlinigiDB  •  Diş Kliniği Yönetim Sistemi";
            BackColor = Theme.Background;
            Font = Theme.Ui(9.5f);
            MinimumSize = new Size(1180, 760);
            Size = new Size(1440, 900);
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            AutoScaleMode = AutoScaleMode.Dpi;
            DoubleBuffered = true;

            BuildLayout();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            LoadDashboard();
        }

        private void BuildLayout()
        {
            Panel content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Background,
                Padding = new Padding(24, 10, 24, 10)
            };

            Panel bannerHost = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 108,
                BackColor = Theme.Background,
                Padding = new Padding(0, 10, 0, 0)
            };

            Panel banner = BuildReportBanner();
            bannerHost.Controls.Add(banner);

            TableLayoutPanel modules = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2,
                BackColor = Color.Transparent
            };

            for (int i = 0; i < 3; i++)
            {
                modules.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333f));
            }

            modules.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            modules.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

            modules.Controls.Add(CreateModule(
                "Hastalar", "Hasta kartları, iletişim bilgileri, CRUD ve trigger testleri",
                "patient", delegate { OpenModule(new HastalarForm()); }), 0, 0);

            modules.Controls.Add(CreateModule(
                "Tedavi Hizmetleri", "Hizmet kataloğu, fiyat, süre ve tedarikçi eşleştirmesi",
                "service", delegate { OpenModule(new TedaviHizmetleriForm()); }), 1, 0);

            modules.Controls.Add(CreateModule(
                "Malzeme Tedarikçileri", "Tedarikçi kartları, vergi bilgileri ve sözleşmeler",
                "supplier", delegate { OpenModule(new MalzemeTedarikcileriForm()); }), 2, 0);

            modules.Controls.Add(CreateModule(
                "Tedavi Kayıtları", "Tedavi ve ödeme kayıtları; tutar trigger testleri",
                "treatment", delegate { OpenModule(new TedaviKayitlariForm()); }), 0, 1);

            modules.Controls.Add(CreateModule(
                "Randevular", "Randevu planlama, çakışma kontrolü ve soft delete",
                "appointment", delegate { OpenModule(new RandevularForm()); }), 1, 1);

            modules.Controls.Add(CreateModule(
                "Tedavi Kategorileri", "Kategori tanımları, hizmet sayısı ve gelir özeti",
                "category", delegate { OpenModule(new TedaviKategorileriForm()); }), 2, 1);

            content.Controls.Add(modules);
            content.Controls.Add(bannerHost);

            Controls.Add(content);
            Controls.Add(BuildKpiArea());
            Controls.Add(BuildFooter());
            Controls.Add(BuildHeader());
        }

        private Panel BuildHeader()
        {
            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 94,
                BackColor = Theme.PrimaryDeep
            };

            header.Paint += delegate(object sender, PaintEventArgs e)
            {
                Theme.PaintGradient(sender, e, Theme.PrimaryDeep, Theme.Primary);

                using (SolidBrush brush = new SolidBrush(Color.FromArgb(38, 255, 255, 255)))
                {
                    e.Graphics.FillEllipse(brush, 22, 24, 46, 46);
                }

                using (SolidBrush brush = new SolidBrush(Color.FromArgb(30, 255, 255, 255)))
                {
                    e.Graphics.FillEllipse(brush, 620, -40, 260, 260);
                }
            };

            PictureBox logo = new PictureBox
            {
                Image = IconFactory.Get("tooth", Color.White, 30),
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(30, 30),
                Location = new Point(30, 32),
                BackColor = Color.Transparent
            };

            Label title = Theme.Label(
                "DİŞ KLİNİĞİ YÖNETİM SİSTEMİ",
                16f,
                Color.White,
                FontStyle.Bold);
            title.SetBounds(84, 20, 640, 30);

            Label subtitle = Theme.Label(
                "DisKlinigiDB  •  MSSQL 2025 Express  •  Stored Procedure tabanlı veri erişimi",
                9f,
                Color.FromArgb(205, 235, 242));
            subtitle.SetBounds(86, 50, 700, 20);

            Button reports = Theme.Button("Raporlar / İstatistikler", "report", ButtonTone.Accent, delegate
            {
                OpenModule(new ReportsForm());
            });
            reports.Width = 220;
            reports.Height = 40;
            reports.Margin = new Padding(8, 0, 0, 0);

            Button refresh = Theme.Button("Yenile", "refresh", ButtonTone.Ghost, delegate { LoadDashboard(); });
            refresh.Width = 108;
            refresh.Height = 40;

            FlowLayoutPanel actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 350,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 27, 10, 0)
            };

            actions.Controls.Add(reports);
            actions.Controls.Add(refresh);

            Panel sessionHost = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 24,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 0, 14, 6)
            };

            Label sessionLabel = Theme.Label(
                "Oturum: " + (AuthSession.KullaniciAdi ?? "Bilinmiyor")
                + "  •  Rol: " + AuthSession.RolGorunenAd,
                8.75f,
                Color.FromArgb(215, 240, 246),
                FontStyle.Bold);
            sessionLabel.Dock = DockStyle.Fill;
            sessionLabel.TextAlign = ContentAlignment.MiddleRight;

            sessionHost.Controls.Add(sessionLabel);

            header.Controls.Add(logo);
            header.Controls.Add(title);
            header.Controls.Add(subtitle);
            header.Controls.Add(actions);
            header.Controls.Add(sessionHost);

            return header;
        }

        private Panel BuildKpiArea()
        {
            Panel host = new Panel
            {
                Dock = DockStyle.Top,
                Height = 120,
                BackColor = Theme.Background,
                Padding = new Padding(24, 12, 24, 0)
            };

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 6,
                RowCount = 1,
                BackColor = Color.Transparent
            };

            for (int i = 0; i < 6; i++)
            {
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666f));
            }

            layout.Controls.Add(CreateKpi("Aktif Hasta", out _aktifHasta), 0, 0);
            layout.Controls.Add(CreateKpi("Bugünkü Randevu", out _bugunRandevu), 1, 0);
            layout.Controls.Add(CreateKpi("Gelecek Randevu", out _gelecekRandevu), 2, 0);
            layout.Controls.Add(CreateKpi("Toplam Tedavi", out _toplamTedavi), 3, 0);
            layout.Controls.Add(CreateKpi("Aylık Gelir", out _aylikGelir), 4, 0);
            layout.Controls.Add(CreateKpi("Kalan Bakiye", out _kalanBakiye), 5, 0);

            host.Controls.Add(layout);
            return host;
        }

        private Panel CreateKpi(string caption, out Label valueLabel)
        {
            Panel card = Theme.Card();
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(8, 4, 8, 10);
            card.Padding = new Padding(16, 12, 16, 10);

            Label captionLabel = Theme.Label(caption, 8.5f, Theme.Muted, FontStyle.Bold);
            captionLabel.Dock = DockStyle.Top;
            captionLabel.Height = 20;

            valueLabel = Theme.Label("—", 19f, Theme.PrimaryDark, FontStyle.Bold);
            valueLabel.Dock = DockStyle.Top;
            valueLabel.Height = 38;
            valueLabel.AutoEllipsis = true;

            Label hint = Theme.Label("canlı veri", 8f, Theme.Muted);
            hint.Dock = DockStyle.Top;
            hint.Height = 16;

            card.Controls.Add(hint);
            card.Controls.Add(valueLabel);
            card.Controls.Add(captionLabel);

            return card;
        }

        private Control CreateModule(string title, string description, string icon, EventHandler onClick)
        {
            ModuleCard card = new ModuleCard(title, description, icon, "Yönet");
            card.Dock = DockStyle.Fill;
            card.Activate += onClick;
            return card;
        }

        private Panel BuildReportBanner()
        {
            Panel banner = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Primary,
                Padding = new Padding(22, 14, 22, 14)
            };

            banner.Paint += delegate(object sender, PaintEventArgs e)
            {
                Theme.PaintGradient(sender, e, Theme.PrimaryDark, Theme.Primary);

                using (SolidBrush brush = new SolidBrush(Color.FromArgb(26, 255, 255, 255)))
                {
                    e.Graphics.FillEllipse(brush, banner.Width - 180, -70, 260, 260);
                }
            };

            PictureBox icon = new PictureBox
            {
                Image = IconFactory.Get("report", Color.White, 34),
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(36, 36),
                Location = new Point(24, 24),
                BackColor = Color.Transparent
            };

            Label title = Theme.Label("Raporlar / İstatistikler", 13f, Color.White, FontStyle.Bold);
            title.SetBounds(72, 14, 460, 26);

            Label description = Theme.Label(
                "9 analiz view'ı: kategori geliri, aylık trend, doktor performansı, tedarikçi dağılımı ve daha fazlası.",
                8.75f,
                Color.FromArgb(215, 240, 246));
            description.SetBounds(74, 42, 700, 20);

            Button open = Theme.Button("Raporları Aç  →", null, ButtonTone.Secondary, delegate
            {
                OpenModule(new ReportsForm());
            });
            open.Dock = DockStyle.Top;
            open.Height = 40;
            open.BackColor = Color.White;
            open.ForeColor = Theme.PrimaryDark;

            Panel actionHost = new Panel
            {
                Dock = DockStyle.Right,
                Width = 196,
                BackColor = Color.Transparent,
                Padding = new Padding(10, 14, 0, 0)
            };

            actionHost.Controls.Add(open);

            banner.Controls.Add(icon);
            banner.Controls.Add(title);
            banner.Controls.Add(description);
            banner.Controls.Add(actionHost);

            return banner;
        }

        private Panel BuildFooter()
        {
            Panel footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 32,
                BackColor = Theme.Surface,
                Padding = new Padding(24, 0, 24, 0)
            };

            footer.Paint += Theme.PaintTopBorder;

            _connectionLabel = Theme.Label("● Bağlanıyor...", 8.5f, Theme.Muted);
            _connectionLabel.AutoSize = true;
            _connectionLabel.Location = new Point(24, 8);

            Label right = Theme.Label(
                "35 CRUD/yardımcı + 11 rapor/yardımcı prosedürü  •  10 trigger  •  6 index  •  9 view  •  v1.0",
                8.5f,
                Theme.Muted);
            right.Dock = DockStyle.Right;
            right.Width = 600;
            right.TextAlign = ContentAlignment.MiddleRight;

            footer.Controls.Add(_connectionLabel);
            footer.Controls.Add(right);

            return footer;
        }

        private void LoadDashboard()
        {
            try
            {
                DataTable table = Db.Query("sp_Dashboard_Ozet");

                if (table.Rows.Count == 0)
                {
                    return;
                }

                DataRow row = table.Rows[0];

                _aktifHasta.Text = Convert.ToInt32(row["AktifHasta"]).ToString("N0");
                _bugunRandevu.Text = Convert.ToInt32(row["BugunRandevu"]).ToString("N0");
                _gelecekRandevu.Text = Convert.ToInt32(row["GelecekRandevu"]).ToString("N0");
                _toplamTedavi.Text = Convert.ToInt32(row["ToplamTedavi"]).ToString("N0");
                _aylikGelir.Text = Convert.ToDecimal(row["AylikGelir"]).ToString("N2") + " ₺";
                _kalanBakiye.Text = Convert.ToDecimal(row["KalanBakiye"]).ToString("N2") + " ₺";

                _connectionLabel.Text = "● Bağlı  •  " + Db.DescribeConnection();
                _connectionLabel.ForeColor = Theme.Success;
            }
            catch (Exception ex)
            {
                _aktifHasta.Text = "—";
                _bugunRandevu.Text = "—";
                _gelecekRandevu.Text = "—";
                _toplamTedavi.Text = "—";
                _aylikGelir.Text = "—";
                _kalanBakiye.Text = "—";

                _connectionLabel.Text = "● Bağlantı hatası  •  " + ex.Message;
                _connectionLabel.ForeColor = Theme.Danger;

                if (!_connectionWarningShown)
                {
                    _connectionWarningShown = true;

                    MessageBox.Show(
                        this,
                        "Veritabanına bağlanılamadı.\n\n" +
                        "1) SQL Server Express servisinin çalıştığını kontrol edin.\n" +
                        "2) database/00_run_all.sql scriptinin çalıştırıldığından emin olun.\n" +
                        "3) App.config içindeki bağlantı dizesini gözden geçirin.\n\n" +
                        "Ayrıntı: " + ex.Message,
                        "Bağlantı Hatası",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
        }

        private void OpenModule(Form form)
        {
            try
            {
                using (form)
                {
                    form.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    ex.Message,
                    "Ekran Açılamadı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            LoadDashboard();
        }
    }
}
