using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using DisKlinigi.WinForms.Data;

namespace DisKlinigi.WinForms.UI.Controls
{
    internal class TriggerTestPanel : UserControl
    {
        private static readonly Color LogInfo = Color.FromArgb(147, 197, 253);
        private static readonly Color LogSuccess = Color.FromArgb(74, 222, 128);
        private static readonly Color LogError = Color.FromArgb(248, 113, 113);
        private static readonly Color LogWarning = Color.FromArgb(251, 191, 36);

        private readonly Func<DataRow> _rowProvider;
        private FlowLayoutPanel _actionFlow;
        private RichTextBox _log;
        private DataGridView _auditGrid;

        public event EventHandler DataChanged;

        protected string TableName { get; private set; }

        protected DataRow SelectedRow
        {
            get { return _rowProvider == null ? null : _rowProvider(); }
        }

        protected TriggerTestPanel(string tableName, Func<DataRow> rowProvider)
        {
            TableName = tableName;
            _rowProvider = rowProvider;

            BackColor = Theme.Background;
            Padding = new Padding(18, 4, 18, 14);
            Height = 286;
            Dock = DockStyle.Bottom;
            AutoScaleMode = AutoScaleMode.Dpi;

            Build();
        }

        private void Build()
        {
            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent
            };

            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 430));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Panel left = Theme.Card();
            left.Dock = DockStyle.Fill;
            left.Margin = new Padding(0, 0, 10, 0);
            left.Padding = new Padding(16, 12, 16, 12);

            Panel right = Theme.Card();
            right.Dock = DockStyle.Fill;
            right.Margin = new Padding(10, 0, 0, 0);
            right.Padding = new Padding(16, 12, 16, 12);

            Panel leftHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Color.Transparent
            };

            Label title = Theme.Label("Trigger Test Merkezi", 11f, Theme.Text, FontStyle.Bold);
            title.SetBounds(0, 0, 380, 22);

            Label description = Theme.Label(
                "Butonlara basarak trigger kurallarını canlı çalıştırın. " +
                "Sonuçlar sağdaki günlükte ve denetim tablosunda görünür.",
                8.5f,
                Theme.Muted);
            description.SetBounds(0, 22, 380, 40);

            leftHeader.Controls.Add(title);
            leftHeader.Controls.Add(description);

            _actionFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 4, 0, 0)
            };

            left.Controls.Add(_actionFlow);

            Label hint = Theme.Label(
                "İpucu: testler listede seçili satırı kullanır.",
                8f,
                Theme.Muted);
            hint.Dock = DockStyle.Bottom;
            hint.Height = 20;
            hint.TextAlign = ContentAlignment.MiddleLeft;
            hint.Padding = new Padding(0, 4, 0, 0);

            left.Controls.Add(hint);
            left.Controls.Add(leftHeader);

            _log = new RichTextBox
            {
                Dock = DockStyle.Top,
                Height = 78,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(11, 18, 32),
                ForeColor = Color.FromArgb(226, 232, 240),
                Font = Theme.Mono(8.5f),
                DetectUrls = false,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };

            Label auditTitle = Theme.Label(
                "DenetimKayitlari  •  son 30 kayıt (trigger tarafından yazılır)",
                8.75f,
                Theme.PrimaryDark,
                FontStyle.Bold);
            auditTitle.Dock = DockStyle.Top;
            auditTitle.Height = 26;
            auditTitle.TextAlign = ContentAlignment.MiddleLeft;

            _auditGrid = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleGrid(_auditGrid);
            _auditGrid.ColumnHeadersHeight = 30;
            _auditGrid.RowTemplate.Height = 26;

            right.Controls.Add(_auditGrid);
            right.Controls.Add(auditTitle);
            right.Controls.Add(_log);

            layout.Controls.Add(left, 0, 0);
            layout.Controls.Add(right, 1, 0);
            Controls.Add(layout);

            LogInfoLine("Trigger test merkezi hazır. Tablo: " + TableName);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            RefreshAudit();
        }

        protected void AddAction(string text, string icon, Action action)
        {
            Button button = Theme.Button(text, icon, ButtonTone.Secondary, delegate
            {
                Run(text, action);
            });

            button.Width = 380;
            button.Height = 34;
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Margin = new Padding(0, 0, 0, 5);

            _actionFlow.Controls.Add(button);
        }

        protected void Run(string title, Action action)
        {
            LogInfoLine("▶ " + title);

            try
            {
                action();
            }
            catch (SqlException ex)
            {
                LogErrorLine("✖ " + SqlErrorText(ex));
            }
            catch (Exception ex)
            {
                LogErrorLine("✖ " + ex.Message);
            }

            RefreshAudit();

            if (DataChanged != null)
            {
                DataChanged(this, EventArgs.Empty);
            }
        }

        protected static string SqlErrorText(SqlException exception)
        {
            foreach (SqlError error in exception.Errors)
            {
                if (error.Number >= 50000)
                {
                    return error.Message;
                }
            }

            return exception.Message;
        }

        public void RefreshAudit()
        {
            try
            {
                _auditGrid.DataSource = Db.Query(
                    "sp_DenetimKayitlari_Select",
                    Db.NVar("@TabloAdi", TableName, 60),
                    Db.Int("@Top", 30));
            }
            catch (Exception ex)
            {
                LogErrorLine("Denetim kayıtları okunamadı: " + ex.Message);
            }
        }

        protected void LogInfoLine(string message)
        {
            Append(message, LogInfo);
        }

        protected void LogSuccessLine(string message)
        {
            Append(message, LogSuccess);
        }

        protected void LogErrorLine(string message)
        {
            Append(message, LogError);
        }

        protected void LogWarningLine(string message)
        {
            Append(message, LogWarning);
        }

        private void Append(string message, Color color)
        {
            if (_log == null)
            {
                return;
            }

            _log.SelectionStart = _log.TextLength;
            _log.SelectionLength = 0;
            _log.SelectionColor = color;
            _log.AppendText("[" + DateTime.Now.ToString("HH:mm:ss") + "]  " + message + Environment.NewLine);
            _log.SelectionColor = _log.ForeColor;
            _log.ScrollToCaret();
        }

        protected static SqlParameter Money(string name, decimal value)
        {
            SqlParameter parameter = new SqlParameter(name, SqlDbType.Decimal);
            parameter.Precision = 10;
            parameter.Scale = 2;
            parameter.Value = value;
            return parameter;
        }

        protected static SqlParameter Dt(string name, DateTime value)
        {
            return new SqlParameter(name, SqlDbType.DateTime2) { Value = value };
        }

        protected static string UniqueTc()
        {
            string ticks = DateTime.Now.Ticks.ToString();
            return "9" + ticks.Substring(ticks.Length - 10);
        }
    }
}
