using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using DisKlinigi.WinForms.Data;

namespace DisKlinigi.WinForms.UI.Management
{
    internal sealed class HastaDetayForm : Form
    {
        private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("tr-TR");
        private static readonly Color HeaderMuted = Color.FromArgb(220, 245, 250);
        private static readonly Color HeaderError = Color.FromArgb(254, 202, 202);

        private readonly int _hastaId;
        private readonly ToolTip _tip = new ToolTip();

        private Label _statusLabel;
        private Label _nameLabel;
        private Label _statusBadge;
        private Label _metaLabel;
        private Label _phoneValue;
        private Label _emailValue;
        private Label _birthValue;
        private Label _genderValue;
        private Label _bloodValue;
        private Label _cityValue;
        private Label _addressValue;
        private Label _registeredValue;
        private Label _allergyValue;
        private Label _appointmentCountValue;
        private Label _upcomingCountValue;
        private Label _treatmentCountValue;
        private Label _paidTotalValue;
        private Label _balanceValue;
        private DataGridView _appointmentsGrid;
        private DataGridView _treatmentsGrid;
        private TabControl _tabs;
        private TabPage _appointmentsPage;
        private TabPage _treatmentsPage;
        private CheckBox _showDeletedAppointments;
        private Label _appointmentInfoLabel;
        private Label _treatmentInfoLabel;
        private DataTable _appointmentsTable;
        private DataTable _treatmentsTable;
        private bool _loaded;

        public HastaDetayForm(int hastaId)
        {
            _hastaId = hastaId;
            Text = "Hasta Detayı  •  DisKlinigiDB";
            BackColor = Theme.Background;
            Font = Theme.Ui(9.5f);
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(1120, 720);
            Size = new Size(1340, 860);
            AutoScaleMode = AutoScaleMode.Dpi;
            DoubleBuffered = true;
            KeyPreview = true;

            BuildLayout();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            _loaded = true;
            LoadData();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                Close();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _tip.Dispose();
            }

            base.Dispose(disposing);
        }

        private void BuildLayout()
        {
            Panel content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Background,
                Padding = new Padding(18, 12, 18, 12)
            };

            Panel topHost = new Panel
            {
                Dock = DockStyle.Top,
                Height = 308,
                BackColor = Color.Transparent
            };

            Panel profileCard = BuildProfileCard();
            profileCard.Dock = DockStyle.Top;
            profileCard.Height = 208;

            Panel kpiHost = new Panel
            {
                Dock = DockStyle.Top,
                Height = 98,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 10, 0, 0)
            };
            kpiHost.Controls.Add(BuildKpis());

            topHost.Controls.Add(kpiHost);
            topHost.Controls.Add(profileCard);

            Panel tabsCard = Theme.Card();
            tabsCard.Dock = DockStyle.Fill;
            tabsCard.Padding = new Padding(12, 10, 12, 12);

            _tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = Theme.Ui(9.25f, FontStyle.Bold),
                DrawMode = TabDrawMode.OwnerDrawFixed,
                ItemSize = new Size(190, 36),
                SizeMode = TabSizeMode.Fixed
            };
            _tabs.DrawItem += Tabs_DrawItem;
            _tabs.SelectedIndexChanged += delegate { _tabs.Invalidate(); };

            BuildAppointmentsPage();
            BuildTreatmentsPage();

            _tabs.TabPages.Add(_appointmentsPage);
            _tabs.TabPages.Add(_treatmentsPage);

            tabsCard.Controls.Add(_tabs);

            content.Controls.Add(tabsCard);
            content.Controls.Add(topHost);

            Controls.Add(content);
            Controls.Add(BuildHeader());
        }

        private Panel BuildHeader()
        {
            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 82,
                BackColor = Theme.PrimaryDark,
                Padding = new Padding(22, 0, 22, 0)
            };

            header.Paint += delegate(object sender, PaintEventArgs e)
            {
                Theme.PaintGradient(sender, e, Theme.PrimaryDeep, Theme.Primary);
            };

            Label title = Theme.Label("Hasta Detayı", 15.5f, Color.White, FontStyle.Bold);
            title.SetBounds(22, 14, 520, 30);

            Label subtitle = Theme.Label(
                "Profil, randevu ve tedavi geçmişi",
                9f,
                Color.FromArgb(205, 235, 242));
            subtitle.SetBounds(24, 46, 480, 20);

            _statusLabel = Theme.Label("Hazır", 8.75f, HeaderMuted, FontStyle.Bold);
            _statusLabel.TextAlign = ContentAlignment.MiddleRight;
            _statusLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _statusLabel.SetBounds(header.Width - 550, 46, 280, 20);

            FlowLayoutPanel actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 246,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 20, 16, 0)
            };

            Button close = Theme.Button("Kapat", "close", ButtonTone.Ghost, delegate { Close(); });
            close.Width = 104;
            close.Height = 36;
            close.Margin = new Padding(8, 0, 0, 0);

            Button refresh = Theme.Button("Yenile", "refresh", ButtonTone.Ghost, delegate { LoadData(); });
            refresh.Width = 104;
            refresh.Height = 36;
            refresh.Margin = new Padding(8, 0, 0, 0);

            actions.Controls.Add(close);
            actions.Controls.Add(refresh);

            header.Controls.Add(_statusLabel);
            header.Controls.Add(actions);
            header.Controls.Add(subtitle);
            header.Controls.Add(title);

            return header;
        }

        private Panel BuildProfileCard()
        {
            Panel card = Theme.Card();
            card.Padding = new Padding(18, 12, 18, 12);

            Panel avatarHost = new Panel
            {
                Dock = DockStyle.Left,
                Width = 80,
                BackColor = Color.Transparent
            };

            Panel avatar = new Panel
            {
                Location = new Point(0, 6),
                Size = new Size(58, 58),
                BackColor = Theme.PrimaryLight
            };
            avatar.Resize += delegate
            {
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddEllipse(0, 0, avatar.Width, avatar.Height);
                    avatar.Region = new Region(path);
                }
            };

            PictureBox picture = new PictureBox
            {
                Dock = DockStyle.Fill,
                Image = IconFactory.Get("patient", Theme.Primary, 30),
                SizeMode = PictureBoxSizeMode.CenterImage,
                BackColor = Color.Transparent
            };
            avatar.Controls.Add(picture);
            avatarHost.Controls.Add(avatar);

            Panel profileInfo = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };

            Panel headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Color.Transparent
            };

            Panel nameRow = new Panel
            {
                Dock = DockStyle.Top,
                Height = 32,
                BackColor = Color.Transparent
            };

            _nameLabel = Theme.Label("Hasta", 15f, Theme.Text, FontStyle.Bold);
            _nameLabel.Dock = DockStyle.Fill;
            _nameLabel.TextAlign = ContentAlignment.MiddleLeft;
            _nameLabel.AutoEllipsis = true;

            _statusBadge = Theme.Label("AKTİF", 8f, Color.White, FontStyle.Bold);
            _statusBadge.Dock = DockStyle.Right;
            _statusBadge.Width = 76;
            _statusBadge.TextAlign = ContentAlignment.MiddleCenter;
            _statusBadge.BackColor = Theme.Success;

            nameRow.Controls.Add(_nameLabel);
            nameRow.Controls.Add(_statusBadge);

            _metaLabel = Theme.Label(string.Empty, 8.75f, Theme.Muted);
            _metaLabel.Dock = DockStyle.Top;
            _metaLabel.Height = 22;
            _metaLabel.TextAlign = ContentAlignment.MiddleLeft;

            headerPanel.Controls.Add(_metaLabel);
            headerPanel.Controls.Add(nameRow);

            TableLayoutPanel details = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 5,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };
            details.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 94f));
            details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34f));
            details.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 106f));
            details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66f));

            for (int i = 0; i < 5; i++)
            {
                details.RowStyles.Add(new RowStyle(SizeType.Percent, 20f));
            }

            AddDetailField(details, 0, "Telefon", out _phoneValue);
            AddDetailField(details, 1, "Doğum Tarihi", out _birthValue);
            AddDetailField(details, 2, "Kan Grubu", out _bloodValue);
            AddDetailField(details, 3, "Kayıt Tarihi", out _registeredValue);
            AddDetailField(details, 4, "Alerji Notu", out _allergyValue);
            details.SetColumnSpan(_allergyValue, 3);

            AddDetailField(details, 0, "E-posta", out _emailValue, 2);
            AddDetailField(details, 1, "Cinsiyet", out _genderValue, 2);
            AddDetailField(details, 2, "Şehir", out _cityValue, 2);
            AddDetailField(details, 3, "Adres", out _addressValue, 2);

            profileInfo.Controls.Add(details);
            profileInfo.Controls.Add(headerPanel);

            card.Controls.Add(profileInfo);
            card.Controls.Add(avatarHost);

            return card;
        }

        private static void AddDetailField(
            TableLayoutPanel layout,
            int row,
            string caption,
            out Label valueLabel,
            int labelColumn = 0)
        {
            Label captionLabel = Theme.Label(caption, 8f, Theme.Muted, FontStyle.Bold);
            captionLabel.Dock = DockStyle.Fill;
            captionLabel.TextAlign = ContentAlignment.MiddleLeft;

            valueLabel = Theme.Label("—", 9.5f, Theme.Text);
            valueLabel.Dock = DockStyle.Fill;
            valueLabel.TextAlign = ContentAlignment.MiddleLeft;
            valueLabel.AutoEllipsis = true;

            layout.Controls.Add(captionLabel, labelColumn, row);
            layout.Controls.Add(valueLabel, labelColumn + 1, row);
        }

        private Control BuildKpis()
        {
            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 1,
                BackColor = Color.Transparent
            };

            for (int i = 0; i < 5; i++)
            {
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));
            }

            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            Panel randevu = CreateKpi("RANDEVU", "aktif kayıt", out _appointmentCountValue);
            randevu.Margin = new Padding(0, 0, 6, 0);
            layout.Controls.Add(randevu, 0, 0);

            Panel gelecek = CreateKpi("GELECEK RANDEVU", "planlandı / onaylandı", out _upcomingCountValue);
            gelecek.Margin = new Padding(6, 0, 6, 0);
            layout.Controls.Add(gelecek, 1, 0);

            Panel tedavi = CreateKpi("TEDAVİ KAYDI", "tüm kayıtlar", out _treatmentCountValue);
            tedavi.Margin = new Padding(6, 0, 6, 0);
            layout.Controls.Add(tedavi, 2, 0);

            Panel tahsilat = CreateKpi("TAHSİLAT", "ödenen toplam", out _paidTotalValue);
            tahsilat.Margin = new Padding(6, 0, 6, 0);
            layout.Controls.Add(tahsilat, 3, 0);

            Panel bakiye = CreateKpi("KALAN BAKİYE", "tahsil edilecek", out _balanceValue);
            bakiye.Margin = new Padding(6, 0, 0, 0);
            layout.Controls.Add(bakiye, 4, 0);

            return layout;
        }

        private static Panel CreateKpi(string captionText, string hintText, out Label valueLabel)
        {
            Panel card = Theme.Card();
            card.Dock = DockStyle.Fill;
            card.Padding = new Padding(14, 9, 14, 8);

            Label hint = Theme.Label(hintText, 7.75f, Theme.Muted);
            hint.Dock = DockStyle.Top;
            hint.Height = 16;
            hint.AutoEllipsis = true;

            valueLabel = Theme.Label("0", 17f, Theme.PrimaryDark, FontStyle.Bold);
            valueLabel.Dock = DockStyle.Top;
            valueLabel.Height = 32;
            valueLabel.AutoEllipsis = true;

            Label caption = Theme.Label(captionText, 8f, Theme.Muted, FontStyle.Bold);
            caption.Dock = DockStyle.Top;
            caption.Height = 18;

            card.Controls.Add(hint);
            card.Controls.Add(valueLabel);
            card.Controls.Add(caption);

            return card;
        }

        private void BuildAppointmentsPage()
        {
            _appointmentsPage = new TabPage("Randevular (0)")
            {
                BackColor = Theme.Surface,
                Padding = new Padding(0, 6, 0, 0)
            };

            Panel bar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36,
                BackColor = Color.Transparent
            };

            _appointmentInfoLabel = Theme.Label("Randevular yükleniyor...", 8.75f, Theme.Muted);
            _appointmentInfoLabel.Dock = DockStyle.Fill;
            _appointmentInfoLabel.TextAlign = ContentAlignment.MiddleLeft;

            _showDeletedAppointments = new CheckBox
            {
                Text = "Silinenleri göster",
                Width = 168,
                Dock = DockStyle.Right,
                Font = Theme.Ui(9f),
                ForeColor = Theme.Text,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft
            };
            _showDeletedAppointments.CheckedChanged += delegate
            {
                if (_loaded)
                {
                    LoadAppointmentsGrid();
                }
            };

            bar.Controls.Add(_appointmentInfoLabel);
            bar.Controls.Add(_showDeletedAppointments);

            _appointmentsGrid = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleGrid(_appointmentsGrid);
            _appointmentsGrid.CellFormatting += AppointmentsGrid_CellFormatting;

            _appointmentsPage.Controls.Add(_appointmentsGrid);
            _appointmentsPage.Controls.Add(bar);
        }

        private void BuildTreatmentsPage()
        {
            _treatmentsPage = new TabPage("Tedavi Kayıtları (0)")
            {
                BackColor = Theme.Surface,
                Padding = new Padding(0, 6, 0, 0)
            };

            Panel bar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36,
                BackColor = Color.Transparent
            };

            _treatmentInfoLabel = Theme.Label("Tedavi kayıtları yükleniyor...", 8.75f, Theme.Muted);
            _treatmentInfoLabel.Dock = DockStyle.Fill;
            _treatmentInfoLabel.TextAlign = ContentAlignment.MiddleLeft;

            Label currency = Theme.Label("Tutarlar TL cinsindendir.", 8.25f, Theme.Muted);
            currency.Dock = DockStyle.Right;
            currency.Width = 180;
            currency.TextAlign = ContentAlignment.MiddleRight;

            bar.Controls.Add(_treatmentInfoLabel);
            bar.Controls.Add(currency);

            _treatmentsGrid = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleGrid(_treatmentsGrid);
            _treatmentsGrid.CellFormatting += TreatmentsGrid_CellFormatting;

            _treatmentsPage.Controls.Add(_treatmentsGrid);
            _treatmentsPage.Controls.Add(bar);
        }

        private void Tabs_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= _tabs.TabPages.Count)
            {
                return;
            }

            bool selected = e.Index == _tabs.SelectedIndex;
            Color back = selected ? Theme.Primary : Color.FromArgb(241, 245, 249);
            Color fore = selected ? Color.White : Theme.PrimaryDark;
            Rectangle bounds = e.Bounds;

            using (SolidBrush brush = new SolidBrush(back))
            {
                e.Graphics.FillRectangle(brush, bounds);
            }

            using (Pen pen = new Pen(selected ? Theme.Primary : Theme.Border))
            {
                e.Graphics.DrawRectangle(pen, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
            }

            Rectangle textBounds = new Rectangle(bounds.X + 14, bounds.Y, bounds.Width - 28, bounds.Height);
            TextRenderer.DrawText(
                e.Graphics,
                _tabs.TabPages[e.Index].Text,
                _tabs.Font,
                textBounds,
                fore,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private void LoadData()
        {
            if (_hastaId <= 0)
            {
                Close();
                return;
            }

            Cursor = Cursors.WaitCursor;
            SetStatus("Yükleniyor...", HeaderMuted);

            try
            {
                DataTable patientTable = Db.Query(
                    "sp_Hastalar_Select",
                    Db.Int("@HastaID", _hastaId));

                if (patientTable.Rows.Count == 0)
                {
                    MessageBox.Show(
                        this,
                        "Hasta kaydı bulunamadı. Kayıt silinmiş olabilir.",
                        "Hasta Detayı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    Close();
                    return;
                }

                DataTable activeAppointments = Db.Query(
                    "sp_Randevular_Select",
                    Db.Int("@HastaID", _hastaId),
                    Db.Bit("@SilindiMi", false));

                _treatmentsTable = Db.Query(
                    "sp_TedaviKayitlari_Select",
                    Db.Int("@HastaID", _hastaId));

                _appointmentsTable = _showDeletedAppointments.Checked
                    ? Db.Query(
                        "sp_Randevular_Select",
                        Db.Int("@HastaID", _hastaId),
                        Db.Bit("@SilindiMi", true))
                    : activeAppointments;

                PopulateProfile(patientTable.Rows[0]);
                PopulateSummary(activeAppointments, _treatmentsTable);
                BindAppointments(_appointmentsTable);
                BindTreatments();

                SetStatus("Kayıtlar güncellendi  •  " + DateTime.Now.ToString("HH:mm:ss"), HeaderMuted);
            }
            catch (Exception ex)
            {
                SetStatus("Veriler yüklenemedi.", HeaderError);
                MessageBox.Show(
                    this,
                    ErrorMessage(ex),
                    "Hasta Detayı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void LoadAppointmentsGrid()
        {
            if (!_loaded)
            {
                return;
            }

            Cursor = Cursors.WaitCursor;

            try
            {
                _appointmentsTable = Db.Query(
                    "sp_Randevular_Select",
                    Db.Int("@HastaID", _hastaId),
                    Db.Bit("@SilindiMi", _showDeletedAppointments.Checked));

                BindAppointments(_appointmentsTable);

                SetStatus(
                    _showDeletedAppointments.Checked
                        ? "Silinen randevular gösteriliyor."
                        : "Aktif randevular gösteriliyor.",
                    HeaderMuted);
            }
            catch (Exception ex)
            {
                SetStatus("Randevular yüklenemedi.", HeaderError);
                MessageBox.Show(
                    this,
                    ErrorMessage(ex),
                    "Hasta Detayı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void PopulateProfile(DataRow row)
        {
            string name = (ValueOrEmpty(row["Ad"]) + " " + ValueOrEmpty(row["Soyad"])).Trim();
            _nameLabel.Text = name.Length == 0 ? "İsimsiz Hasta" : name;
            _metaLabel.Text = "Hasta No: #" + row["HastaID"] + "   •   TC Kimlik No: " + ValueOrDash(row["TCKimlikNo"]);

            bool active = row["AktifMi"] != DBNull.Value && Convert.ToBoolean(row["AktifMi"]);
            _statusBadge.Text = active ? "AKTİF" : "PASİF";
            _statusBadge.BackColor = active ? Theme.Success : Theme.Danger;

            SetValue(_phoneValue, ValueOrDash(row["Telefon"]));
            SetValue(_emailValue, ValueOrDash(row["Eposta"]));
            SetValue(_genderValue, GenderText(ValueOrEmpty(row["Cinsiyet"])));
            SetValue(_bloodValue, ValueOrDash(row["KanGrubu"]));
            SetValue(_cityValue, ValueOrDash(row["Sehir"]));
            SetValue(_addressValue, ValueOrDash(row["Adres"]));
            _tip.SetToolTip(_nameLabel, _nameLabel.Text);
            _tip.SetToolTip(_addressValue, _addressValue.Text);

            object birthValue = row["DogumTarihi"];
            if (birthValue == null || birthValue == DBNull.Value)
            {
                SetValue(_birthValue, "—");
            }
            else
            {
                DateTime birthDate = Convert.ToDateTime(birthValue);
                SetValue(_birthValue, birthDate.ToString("dd.MM.yyyy", Culture) + "  •  " + CalculateAge(birthDate) + " yaş");
            }

            object registeredValue = row["KayitTarihi"];
            SetValue(
                _registeredValue,
                registeredValue == null || registeredValue == DBNull.Value
                    ? "—"
                    : Convert.ToDateTime(registeredValue).ToString("dd.MM.yyyy HH:mm", Culture));

            string allergy = ValueOrEmpty(row["AlerjiNotu"]);
            if (allergy.Length == 0)
            {
                SetValue(_allergyValue, "Belirtilmedi");
                _allergyValue.ForeColor = Theme.Muted;
            }
            else
            {
                SetValue(_allergyValue, allergy);
                _allergyValue.ForeColor = Theme.Danger;
            }

            _tip.SetToolTip(_allergyValue, _allergyValue.Text);
        }

        private void PopulateSummary(DataTable appointments, DataTable treatments)
        {
            int appointmentCount = appointments == null ? 0 : appointments.Rows.Count;
            int upcomingCount = 0;
            DateTime now = DateTime.Now;

            if (appointments != null)
            {
                foreach (DataRow row in appointments.Rows)
                {
                    object dateValue = row["RandevuTarihi"];
                    string durum = ValueOrEmpty(row["Durum"]);

                    if (dateValue == null || dateValue == DBNull.Value)
                    {
                        continue;
                    }

                    bool upcomingStatus =
                        string.Equals(durum, "Planlandi", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(durum, "Onaylandi", StringComparison.OrdinalIgnoreCase);

                    if (upcomingStatus && Convert.ToDateTime(dateValue) >= now)
                    {
                        upcomingCount++;
                    }
                }
            }

            decimal paid = 0m;
            decimal remaining = 0m;

            if (treatments != null)
            {
                foreach (DataRow row in treatments.Rows)
                {
                    if (row["OdenenTutar"] != DBNull.Value)
                    {
                        paid += Convert.ToDecimal(row["OdenenTutar"]);
                    }

                    if (row["KalanTutar"] != DBNull.Value)
                    {
                        remaining += Convert.ToDecimal(row["KalanTutar"]);
                    }
                }
            }

            _appointmentCountValue.Text = appointmentCount.ToString("N0", Culture);
            _upcomingCountValue.Text = upcomingCount.ToString("N0", Culture);
            _treatmentCountValue.Text = (treatments == null ? 0 : treatments.Rows.Count).ToString("N0", Culture);
            _paidTotalValue.Text = FormatMoney(paid);
            _balanceValue.Text = FormatMoney(remaining);
            _balanceValue.ForeColor = remaining > 0m ? Theme.Warning : Theme.Success;
        }

        private void BindAppointments(DataTable table)
        {
            _appointmentsGrid.DataSource = table == null ? null : table.DefaultView;
            ConfigureAppointmentsGrid();

            int count = table == null ? 0 : table.Rows.Count;
            _appointmentsPage.Text = "Randevular (" + count + ")";
            _appointmentInfoLabel.Text = _showDeletedAppointments.Checked
                ? count + " silinmiş randevu kaydı"
                : count + " aktif randevu kaydı";
            _appointmentsGrid.ClearSelection();
            _tabs.Invalidate();
        }

        private void BindTreatments()
        {
            _treatmentsGrid.DataSource = _treatmentsTable == null ? null : _treatmentsTable.DefaultView;
            ConfigureTreatmentsGrid();

            int count = _treatmentsTable == null ? 0 : _treatmentsTable.Rows.Count;
            _treatmentsPage.Text = "Tedavi Kayıtları (" + count + ")";
            _treatmentInfoLabel.Text = count + " tedavi kaydı";
            _treatmentsGrid.ClearSelection();
            _tabs.Invalidate();
        }

        private void ConfigureAppointmentsGrid()
        {
            _appointmentsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            foreach (DataGridViewColumn column in _appointmentsGrid.Columns)
            {
                column.Visible = false;
            }

            ConfigureGridColumn(_appointmentsGrid, "RandevuTarihi", "Tarih / Saat", 138);
            ConfigureGridColumn(_appointmentsGrid, "RandevuBitisTarihi", "Bitiş", 64, DataGridViewContentAlignment.MiddleCenter);
            ConfigureGridColumn(_appointmentsGrid, "HizmetAdi", "Hizmet", 190);
            ConfigureGridColumn(_appointmentsGrid, "DoktorAdSoyad", "Doktor", 160);
            ConfigureGridColumn(_appointmentsGrid, "SureDk", "Süre (dk)", 74, DataGridViewContentAlignment.MiddleCenter);
            ConfigureGridColumn(_appointmentsGrid, "Durum", "Durum", 104);
            ConfigureGridColumn(_appointmentsGrid, "Notlar", "Notlar", 260);

            DataGridViewColumn notes = _appointmentsGrid.Columns["Notlar"];
            if (notes != null)
            {
                notes.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                notes.MinimumWidth = 160;
            }
        }

        private void ConfigureTreatmentsGrid()
        {
            _treatmentsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            foreach (DataGridViewColumn column in _treatmentsGrid.Columns)
            {
                column.Visible = false;
            }

            ConfigureGridColumn(_treatmentsGrid, "TedaviTarihi", "Tarih / Saat", 126);
            ConfigureGridColumn(_treatmentsGrid, "KategoriAdi", "Kategori", 95);
            ConfigureGridColumn(_treatmentsGrid, "HizmetAdi", "Hizmet", 130);
            ConfigureGridColumn(_treatmentsGrid, "DoktorAdSoyad", "Doktor", 125);
            ConfigureGridColumn(_treatmentsGrid, "Adet", "Adet", 42, DataGridViewContentAlignment.MiddleCenter);
            ConfigureGridColumn(_treatmentsGrid, "BirimFiyat", "Birim Fiyat", 86, DataGridViewContentAlignment.MiddleRight);
            ConfigureGridColumn(_treatmentsGrid, "IndirimOrani", "İndirim", 70, DataGridViewContentAlignment.MiddleRight);
            ConfigureGridColumn(_treatmentsGrid, "ToplamTutar", "Toplam", 88, DataGridViewContentAlignment.MiddleRight);
            ConfigureGridColumn(_treatmentsGrid, "OdenenTutar", "Ödenen", 88, DataGridViewContentAlignment.MiddleRight);
            ConfigureGridColumn(_treatmentsGrid, "KalanTutar", "Kalan", 88, DataGridViewContentAlignment.MiddleRight);
            ConfigureGridColumn(_treatmentsGrid, "OdemeDurumu", "Ödeme", 88);
            ConfigureGridColumn(_treatmentsGrid, "Notlar", "Notlar", 190);

            DataGridViewColumn notes = _treatmentsGrid.Columns["Notlar"];
            if (notes != null)
            {
                notes.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                notes.MinimumWidth = 150;
            }
        }

        private static void ConfigureGridColumn(
            DataGridView grid,
            string name,
            string header,
            int width,
            DataGridViewContentAlignment alignment = DataGridViewContentAlignment.MiddleLeft)
        {
            DataGridViewColumn column = grid.Columns[name];

            if (column == null)
            {
                return;
            }

            column.Visible = true;
            column.HeaderText = header;
            column.Width = width;
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            column.DefaultCellStyle.Alignment = alignment;
        }

        private void AppointmentsGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            string columnName = _appointmentsGrid.Columns[e.ColumnIndex].Name;

            if (columnName == "RandevuTarihi" && e.Value != null && e.Value != DBNull.Value)
            {
                e.Value = Convert.ToDateTime(e.Value).ToString("dd.MM.yyyy HH:mm", Culture);
                e.FormattingApplied = true;
            }
            else if (columnName == "RandevuBitisTarihi" && e.Value != null && e.Value != DBNull.Value)
            {
                e.Value = Convert.ToDateTime(e.Value).ToString("HH:mm", Culture);
                e.FormattingApplied = true;
            }
            else if (columnName == "HizmetAdi")
            {
                string text = ValueOrEmpty(e.Value);
                e.Value = text.Length == 0 ? "Belirtilmemiş" : text;
                e.FormattingApplied = true;

                if (text.Length == 0)
                {
                    e.CellStyle.ForeColor = Theme.Muted;
                }
            }
            else if (columnName == "Durum")
            {
                string raw = ValueOrEmpty(e.Value);
                e.Value = AppointmentStatusText(raw);
                e.FormattingApplied = true;
                e.CellStyle.ForeColor = AppointmentStatusColor(raw);
            }
            else if (columnName == "Notlar")
            {
                ApplyDashForEmptyText(e);
            }
        }

        private void TreatmentsGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            string columnName = _treatmentsGrid.Columns[e.ColumnIndex].Name;

            if (columnName == "TedaviTarihi" && e.Value != null && e.Value != DBNull.Value)
            {
                e.Value = Convert.ToDateTime(e.Value).ToString("dd.MM.yyyy HH:mm", Culture);
                e.FormattingApplied = true;
            }
            else if (columnName == "BirimFiyat"
                     || columnName == "ToplamTutar"
                     || columnName == "OdenenTutar"
                     || columnName == "KalanTutar")
            {
                if (e.Value != null && e.Value != DBNull.Value)
                {
                    e.Value = FormatMoney(Convert.ToDecimal(e.Value));
                    e.FormattingApplied = true;
                }
            }
            else if (columnName == "IndirimOrani")
            {
                if (e.Value != null && e.Value != DBNull.Value)
                {
                    e.Value = Convert.ToDecimal(e.Value).ToString("N2", Culture) + " %";
                    e.FormattingApplied = true;
                }
            }
            else if (columnName == "OdemeDurumu")
            {
                string raw = ValueOrEmpty(e.Value);
                e.Value = PaymentStatusText(raw);
                e.FormattingApplied = true;
                e.CellStyle.ForeColor = PaymentStatusColor(raw);
            }
            else if (columnName == "Notlar")
            {
                ApplyDashForEmptyText(e);
            }
        }

        private static void ApplyDashForEmptyText(DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null || e.Value == DBNull.Value || ValueOrEmpty(e.Value).Length == 0)
            {
                e.Value = "—";
                e.FormattingApplied = true;
                e.CellStyle.ForeColor = Theme.Muted;
            }
        }

        private void SetStatus(string message, Color color)
        {
            if (_statusLabel == null)
            {
                return;
            }

            _statusLabel.Text = message ?? string.Empty;
            _statusLabel.ForeColor = color;
        }

        private static void SetValue(Label label, string value)
        {
            label.Text = value;
            label.ForeColor = Theme.Text;
        }

        private static string ValueOrEmpty(object value)
        {
            if (value == null || value == DBNull.Value)
            {
                return string.Empty;
            }

            return Convert.ToString(value, Culture).Trim();
        }

        private static string ValueOrDash(object value)
        {
            string text = ValueOrEmpty(value);
            return text.Length == 0 ? "—" : text;
        }

        private static string GenderText(string value)
        {
            if (string.Equals(value, "E", StringComparison.OrdinalIgnoreCase))
            {
                return "Erkek";
            }

            if (string.Equals(value, "K", StringComparison.OrdinalIgnoreCase))
            {
                return "Kadın";
            }

            return "—";
        }

        private static int CalculateAge(DateTime birthDate)
        {
            int age = DateTime.Today.Year - birthDate.Year;

            if (birthDate.Date > DateTime.Today.AddYears(-age))
            {
                age--;
            }

            return age;
        }

        private static string FormatMoney(decimal amount)
        {
            return amount.ToString("N2", Culture) + " TL";
        }

        private static string AppointmentStatusText(string value)
        {
            switch (value)
            {
                case "Planlandi":
                    return "Planlandı";
                case "Onaylandi":
                    return "Onaylandı";
                case "Tamamlandi":
                    return "Tamamlandı";
                case "Iptal":
                    return "İptal";
                case "Gelmedi":
                    return "Gelmedi";
                default:
                    return value.Length == 0 ? "—" : value;
            }
        }

        private static Color AppointmentStatusColor(string value)
        {
            switch (value)
            {
                case "Planlandi":
                    return Theme.Primary;
                case "Onaylandi":
                    return Color.FromArgb(2, 132, 199);
                case "Tamamlandi":
                    return Theme.Success;
                case "Iptal":
                    return Theme.Danger;
                case "Gelmedi":
                    return Theme.Warning;
                default:
                    return Theme.Text;
            }
        }

        private static string PaymentStatusText(string value)
        {
            switch (value)
            {
                case "Bekliyor":
                    return "Bekliyor";
                case "KismiOdendi":
                    return "Kısmi Ödendi";
                case "Odendi":
                    return "Ödendi";
                case "Iptal":
                    return "İptal";
                default:
                    return value.Length == 0 ? "—" : value;
            }
        }

        private static Color PaymentStatusColor(string value)
        {
            switch (value)
            {
                case "Bekliyor":
                    return Theme.Warning;
                case "KismiOdendi":
                    return Color.FromArgb(2, 132, 199);
                case "Odendi":
                    return Theme.Success;
                case "Iptal":
                    return Theme.Danger;
                default:
                    return Theme.Text;
            }
        }

        private static string ErrorMessage(Exception ex)
        {
            string message = ex.Message;
            SqlException sqlEx = ex as SqlException;

            if (sqlEx != null)
            {
                foreach (SqlError sqlError in sqlEx.Errors)
                {
                    if (sqlError.Number >= 50000)
                    {
                        message = sqlError.Message;
                        break;
                    }
                }
            }

            return message;
        }
    }
}
