using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using DisKlinigi.WinForms.Data;
using DisKlinigi.WinForms.UI.Management;

namespace DisKlinigi.WinForms.UI
{
    internal sealed class ReportsForm : Form
    {
        private sealed class ReportItem
        {
            public string Title { get; set; }
            public string Description { get; set; }
            public string Procedure { get; set; }
            public string Icon { get; set; }
        }

        private static readonly Font NavTitleFont = Theme.Ui(10f, FontStyle.Bold);
        private static readonly Font NavDescriptionFont = Theme.Ui(8.25f);
        private static readonly Font NavCountFont = Theme.Ui(7.75f, FontStyle.Bold);

        private static readonly HashSet<string> MoneyColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "BirimFiyat",
            "ToplamTutar",
            "KalanTutar",
            "ToplamHarcama",
            "OdenenTutar",
            "KalanBakiye",
            "BrutGelir",
            "IndirimTutari",
            "NetGelir",
            "TahsilEdilen",
            "Tahsilat",
            "OrtalamaHizmetFiyati",
            "EnDusukFiyat",
            "EnYuksekFiyat",
            "TedaviGeliri",
            "ToplamGelir",
            "OrtalamaTedaviTutari",
            "ToplamTedaviTutari"
        };

        private readonly List<ReportItem> _items = new List<ReportItem>();
        private ListBox _nav;
        private DataGridView _grid;
        private Label _titleLabel;
        private Label _descriptionLabel;
        private Label _statusLabel;
        private DataTable _currentTable;
        private Button _detailButton;

        public ReportsForm()
        {
            Text = "Raporlar / İstatistikler  •  DisKlinigiDB";
            BackColor = Theme.Background;
            Font = Theme.Ui(9.5f);
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(1120, 720);
            Size = new Size(1300, 840);
            AutoScaleMode = AutoScaleMode.Dpi;
            DoubleBuffered = true;

            BuildReports();
            BuildLayout();
        }

        private void BuildReports()
        {
            _items.Add(new ReportItem
            {
                Title = "En Pahalı Tedavi Hizmetleri",
                Description = "Fiyatı en yüksek 10 aktif hizmet",
                Procedure = "sp_Rapor_EnPahaliHizmetler",
                Icon = "money"
            });

            _items.Add(new ReportItem
            {
                Title = "En Çok Randevu Alan Hastalar",
                Description = "Tüm randevulu hastalar; randevu sayısına göre sıralı",
                Procedure = "sp_Rapor_EnCokRandevuAlanHastalar",
                Icon = "appointment"
            });

            _items.Add(new ReportItem
            {
                Title = "En Çok Tedavi Alan Hastalar",
                Description = "Tüm tedavi kayıtları; tedavi sayısına göre çoktan aza sıralı",
                Procedure = "sp_Rapor_EnCokTedaviAlanHastalar",
                Icon = "treatment"
            });

            _items.Add(new ReportItem
            {
                Title = "Kategori Bazlı Gelir",
                Description = "Brüt gelir, indirim, net gelir ve tahsilat",
                Procedure = "sp_Rapor_KategoriBazliGelir",
                Icon = "category"
            });

            _items.Add(new ReportItem
            {
                Title = "Tedarikçi Bazlı Hizmet Dağılımı",
                Description = "Hizmet sayısı, ortalama fiyat ve tedavi geliri",
                Procedure = "sp_Rapor_TedarikciDagilimi",
                Icon = "supplier"
            });

            _items.Add(new ReportItem
            {
                Title = "Aylık Gelir Trendi",
                Description = "Ay bazında ciro, tahsilat ve kalan bakiye",
                Procedure = "sp_Rapor_AylikGelirTrendi",
                Icon = "clock"
            });

            _items.Add(new ReportItem
            {
                Title = "Randevu Durum Özeti",
                Description = "Durum bazında adet ve yüzde dağılımı",
                Procedure = "sp_Rapor_RandevuDurumOzeti",
                Icon = "dashboard"
            });

            _items.Add(new ReportItem
            {
                Title = "Doktor Performansı",
                Description = "Tedavi adedi, hasta sayısı, gelir ve randevu",
                Procedure = "sp_Rapor_DoktorPerformansi",
                Icon = "patient"
            });

            _items.Add(new ReportItem
            {
                Title = "Hasta Tedavi Özeti (360°)",
                Description = "Tedavi, ödeme, bakiye ve randevu sayısı",
                Procedure = "sp_Rapor_HastaTedaviOzeti",
                Icon = "list"
            });
        }

        private void BuildLayout()
        {
            Panel content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Background,
                Padding = new Padding(18, 12, 18, 12)
            };

            Panel navHost = new Panel
            {
                Dock = DockStyle.Left,
                Width = 400,
                BackColor = Theme.Background,
                Padding = new Padding(0, 0, 16, 0)
            };

            Panel navCard = Theme.Card();
            navCard.Dock = DockStyle.Fill;
            navCard.Padding = new Padding(10, 12, 10, 12);

            Label navTitle = Theme.Label("RAPOR LİSTESİ", 8.75f, Theme.Muted, FontStyle.Bold);
            navTitle.Dock = DockStyle.Top;
            navTitle.Height = 24;

            _nav = new ListBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 64,
                IntegralHeight = false,
                BackColor = Theme.Surface,
                Font = Theme.Ui(10f),
                HorizontalScrollbar = false
            };

            _nav.DrawItem += Nav_DrawItem;
            _nav.SelectedIndexChanged += delegate { LoadReport(); };

            foreach (ReportItem item in _items)
            {
                _nav.Items.Add(item.Title);
            }

            navCard.Controls.Add(_nav);
            navCard.Controls.Add(navTitle);
            navHost.Controls.Add(navCard);

            Panel reportCard = Theme.Card();
            reportCard.Dock = DockStyle.Fill;
            reportCard.Padding = new Padding(18, 14, 18, 14);

            _titleLabel = Theme.Label("Rapor seçin", 14f, Theme.Text, FontStyle.Bold);
            _titleLabel.Dock = DockStyle.Top;
            _titleLabel.Height = 28;

            _descriptionLabel = Theme.Label(
                "Soldaki listeden bir rapor seçin; veriler stored procedure üzerinden getirilir.",
                9f,
                Theme.Muted);
            _descriptionLabel.Dock = DockStyle.Top;
            _descriptionLabel.Height = 22;

            Panel toolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 8, 0, 6)
            };

            Button refresh = Theme.Button("Yenile", "refresh", ButtonTone.Primary, delegate { LoadReport(); });
            refresh.Width = 110;
            refresh.Height = 36;
            refresh.Dock = DockStyle.Left;

            Button export = Theme.Button("CSV Dışa Aktar", "export", ButtonTone.Secondary, ExportCsv);
            export.Width = 160;
            export.Height = 36;
            export.Dock = DockStyle.Left;
            export.Margin = new Padding(8, 0, 0, 0);

            Panel exportHost = new Panel
            {
                Dock = DockStyle.Left,
                Width = 172,
                BackColor = Color.Transparent,
                Padding = new Padding(10, 0, 0, 0)
            };
            exportHost.Controls.Add(export);

            _detailButton = Theme.Button("Hasta Detayı", "patient", ButtonTone.Secondary, delegate { OpenPatientDetail(); });
            _detailButton.Width = 146;
            _detailButton.Height = 36;
            _detailButton.Enabled = false;

            Panel detailHost = new Panel
            {
                Dock = DockStyle.Left,
                Width = 158,
                BackColor = Color.Transparent,
                Padding = new Padding(10, 0, 0, 0)
            };
            detailHost.Controls.Add(_detailButton);

            Label procedureLabel = Theme.Label("stored procedure", 8.5f, Theme.Muted);
            procedureLabel.Dock = DockStyle.Fill;
            procedureLabel.TextAlign = ContentAlignment.MiddleRight;

            _statusLabel = procedureLabel;

            toolbar.Controls.Add(procedureLabel);
            toolbar.Controls.Add(detailHost);
            toolbar.Controls.Add(exportHost);
            toolbar.Controls.Add(refresh);

            _grid = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleGrid(_grid);
            _grid.CellFormatting += Grid_CellFormatting;
            _grid.SelectionChanged += delegate { UpdateDetailButton(); };
            _grid.CellDoubleClick += delegate(object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0)
                {
                    OpenPatientDetail();
                }
            };

            reportCard.Controls.Add(_grid);
            reportCard.Controls.Add(toolbar);
            reportCard.Controls.Add(_descriptionLabel);
            reportCard.Controls.Add(_titleLabel);

            content.Controls.Add(reportCard);
            content.Controls.Add(navHost);

            Controls.Add(content);
            Controls.Add(BuildHeader());

            _nav.SelectedIndex = 0;
        }

        private Panel BuildHeader()
        {
            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 78,
                BackColor = Theme.PrimaryDark
            };

            header.Paint += delegate(object sender, PaintEventArgs e)
            {
                Theme.PaintGradient(sender, e, Theme.PrimaryDeep, Theme.Primary);
            };

            PictureBox logo = new PictureBox
            {
                Image = IconFactory.Get("report", Color.White, 26),
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(28, 28),
                Location = new Point(24, 24),
                BackColor = Color.Transparent
            };

            Label title = Theme.Label("Raporlar / İstatistikler", 15.5f, Color.White, FontStyle.Bold);
            title.SetBounds(66, 14, 640, 30);

            Label subtitle = Theme.Label(
                "9 analiz view'ı  •  her rapor ayrı stored procedure ile okunur  •  DataGridView çıktısı",
                9f,
                Color.FromArgb(205, 235, 242));
            subtitle.SetBounds(68, 44, 820, 20);

            Button close = Theme.Button("Kapat", "close", ButtonTone.Ghost, delegate { Close(); });
            close.Width = 104;
            close.Height = 38;

            FlowLayoutPanel actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 124,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 21, 10, 0)
            };

            actions.Controls.Add(close);

            header.Controls.Add(logo);
            header.Controls.Add(title);
            header.Controls.Add(subtitle);
            header.Controls.Add(actions);

            return header;
        }

        private void Nav_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= _items.Count)
            {
                return;
            }

            ReportItem item = _items[e.Index];
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            using (SolidBrush background = new SolidBrush(selected ? Theme.PrimaryLight : Theme.Surface))
            {
                e.Graphics.FillRectangle(background, e.Bounds);
            }

            if (selected)
            {
                using (SolidBrush bar = new SolidBrush(Theme.Primary))
                {
                    e.Graphics.FillRectangle(bar, e.Bounds.X + 2, e.Bounds.Y + 8, 4, e.Bounds.Height - 16);
                }
            }

            using (Bitmap icon = IconFactory.Get(item.Icon, selected ? Theme.PrimaryDark : Theme.Muted, 22))
            {
                e.Graphics.DrawImage(icon, e.Bounds.X + 18, e.Bounds.Y + 20, 22, 22);
            }

            Rectangle titleBounds = new Rectangle(
                e.Bounds.X + 52, e.Bounds.Y + 11, e.Bounds.Width - 64, 20);

            Rectangle descriptionBounds = new Rectangle(
                e.Bounds.X + 52, e.Bounds.Y + 32, e.Bounds.Width - 64, 18);

            TextRenderer.DrawText(
                e.Graphics,
                item.Title,
                NavTitleFont,
                titleBounds,
                selected ? Theme.PrimaryDeep : Theme.Text,
                TextFormatFlags.EndEllipsis | TextFormatFlags.Left);

            TextRenderer.DrawText(
                e.Graphics,
                item.Description,
                NavDescriptionFont,
                descriptionBounds,
                Theme.Muted,
                TextFormatFlags.EndEllipsis | TextFormatFlags.Left);

            TextRenderer.DrawText(
                e.Graphics,
                (e.Index + 1).ToString("00"),
                NavCountFont,
                new Rectangle(e.Bounds.Right - 38, e.Bounds.Y + 11, 26, 16),
                selected ? Theme.PrimaryDark : Theme.Border,
                TextFormatFlags.Right);
        }

        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null || e.Value == DBNull.Value)
            {
                return;
            }

            string columnName = _grid.Columns[e.ColumnIndex].Name;
            if (!MoneyColumns.Contains(columnName))
            {
                return;
            }

            decimal amount;
            try
            {
                amount = Convert.ToDecimal(e.Value, CultureInfo.CurrentCulture);
            }
            catch (Exception)
            {
                return;
            }

            e.Value = amount.ToString("N2", CultureInfo.CurrentCulture) + " TL";
            e.FormattingApplied = true;
        }

        private void LoadReport()
        {
            int index = _nav.SelectedIndex;

            if (index < 0 || index >= _items.Count)
            {
                return;
            }

            ReportItem item = _items[index];

            _titleLabel.Text = item.Title;
            _descriptionLabel.Text = item.Description;

            try
            {
                _currentTable = Db.Query(item.Procedure);
                _grid.DataSource = _currentTable;
                _grid.ClearSelection();
                UpdateDetailButton();
                _statusLabel.Text = _currentTable.Rows.Count + " satır  •  " + item.Procedure;
                _statusLabel.ForeColor = Theme.Muted;
            }
            catch (Exception ex)
            {
                _currentTable = null;
                _grid.DataSource = null;
                UpdateDetailButton();
                _statusLabel.Text = "Rapor okunamadı: " + ex.Message;
                _statusLabel.ForeColor = Theme.Danger;
            }
        }

        private void UpdateDetailButton()
        {
            if (_detailButton != null)
            {
                _detailButton.Enabled = SelectedPatientId().HasValue;
            }
        }

        private int? SelectedPatientId()
        {
            if (_currentTable == null || _grid == null || _grid.CurrentRow == null || _grid.SelectedRows.Count == 0)
            {
                return null;
            }

            DataRowView view = _grid.CurrentRow.DataBoundItem as DataRowView;

            if (view == null || !view.Row.Table.Columns.Contains("HastaID"))
            {
                return null;
            }

            object value = view.Row["HastaID"];

            if (value == null || value == DBNull.Value)
            {
                return null;
            }

            int patientId;

            if (!int.TryParse(
                    Convert.ToString(value, CultureInfo.InvariantCulture),
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out patientId))
            {
                return null;
            }

            return patientId;
        }

        private void OpenPatientDetail()
        {
            int? patientId = SelectedPatientId();

            if (!patientId.HasValue)
            {
                return;
            }

            using (HastaDetayForm form = new HastaDetayForm(patientId.Value))
            {
                form.ShowDialog(this);
            }
        }

        private void ExportCsv(object sender, EventArgs e)
        {
            if (_currentTable == null || _currentTable.Rows.Count == 0)
            {
                MessageBox.Show(
                    this,
                    "Dışa aktarılacak veri bulunmuyor.",
                    "CSV Dışa Aktarma",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Raporu CSV olarak kaydet";
                dialog.Filter = "CSV dosyası (*.csv)|*.csv";
                dialog.FileName = "DisKlinigi_Rapor_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv";

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                StringBuilder builder = new StringBuilder();

                for (int i = 0; i < _currentTable.Columns.Count; i++)
                {
                    if (i > 0)
                    {
                        builder.Append(';');
                    }

                    builder.Append(Escape(_currentTable.Columns[i].ColumnName));
                }

                builder.AppendLine();

                foreach (DataRow row in _currentTable.Rows)
                {
                    for (int i = 0; i < _currentTable.Columns.Count; i++)
                    {
                        if (i > 0)
                        {
                            builder.Append(';');
                        }

                        object value = row[i];

                        if (value == null || value == DBNull.Value)
                        {
                            continue;
                        }

                        if (value is DateTime)
                        {
                            builder.Append(Escape(((DateTime)value).ToString("dd.MM.yyyy HH:mm")));
                        }
                        else if (value is decimal || value is double || value is float)
                        {
                            builder.Append(Escape(Convert.ToDecimal(value)
                                .ToString("0.00", CultureInfo.GetCultureInfo("tr-TR"))));
                        }
                        else
                        {
                            builder.Append(Escape(Convert.ToString(value, CultureInfo.CurrentCulture)));
                        }
                    }

                    builder.AppendLine();
                }

                File.WriteAllText(dialog.FileName, builder.ToString(), new UTF8Encoding(true));

                MessageBox.Show(
                    this,
                    "Rapor kaydedildi:\n" + dialog.FileName,
                    "CSV Dışa Aktarma",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private static string Escape(string value)
        {
            if (value == null)
            {
                return string.Empty;
            }

            string clean = value.Replace("\"", "\"\"");

            if (clean.Contains(";") || clean.Contains("\"") || clean.Contains("\n"))
            {
                return "\"" + clean + "\"";
            }

            return clean;
        }
    }
}
