using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using DisKlinigi.WinForms.Data;
using DisKlinigi.WinForms.UI.Controls;

namespace DisKlinigi.WinForms.UI.Management
{
    internal abstract class ManagementForm : Form
    {
        private readonly List<EditorField> _editors = new List<EditorField>();
        private DataGridView _grid;
        private TextBox _searchBox;
        private Label _statusLabel;
        private Label _countLabel;
        private DataTable _table;
        private FlowLayoutPanel _editorFlow;
        private TriggerTestPanel _triggerPanel;
        private FlowLayoutPanel _toolbarRight;
        private int? _currentKey;
        private bool _suspendSelection;
        private bool _built;

        protected abstract string ModuleTitle { get; }
        protected abstract string ModuleDescription { get; }
        protected abstract string ProcedurePrefix { get; }
        protected abstract string KeyFieldName { get; }
        protected abstract string InsertOutputName { get; }
        protected abstract FieldSpec[] CreateFields();

        protected virtual bool UsesServerSearch
        {
            get { return true; }
        }

        protected virtual string[] ClientSearchColumns
        {
            get { return new string[0]; }
        }

        protected virtual string[] MoneyColumns
        {
            get { return new string[0]; }
        }

        protected virtual string[] HiddenColumns
        {
            get { return new string[0]; }
        }

        protected virtual string DeleteConfirmNote
        {
            get { return "Bağlı kaydı olan satırlar veritabanı kuralları gereği silinemez."; }
        }

        protected virtual int ToolbarRightWidth
        {
            get { return 380; }
        }

        protected virtual Control[] CreateToolbarExtras()
        {
            return null;
        }

        protected virtual Control CreateEditorExtra()
        {
            return null;
        }

        protected virtual string EditorExtraAfterField
        {
            get { return null; }
        }

        protected virtual void OnEditorsSynced()
        {
        }

        protected virtual void OnRowDoubleClick()
        {
        }

        protected virtual void OnAfterSave(int key, bool isUpdate)
        {
        }

        protected virtual Control ValidateExtra(out string error)
        {
            error = null;
            return null;
        }

        protected virtual void AdjustParameters(List<SqlParameter> parameters, bool isUpdate)
        {
        }

        protected EditorField FindEditor(string name)
        {
            foreach (EditorField field in _editors)
            {
                if (field.Spec.Name == name)
                {
                    return field;
                }
            }

            return null;
        }

        protected virtual Control CreateTriggerArea()
        {
            return null;
        }

        protected virtual SqlParameter[] BuildSelectParameters(string search)
        {
            if (UsesServerSearch && !string.IsNullOrWhiteSpace(search))
            {
                return new SqlParameter[] { Db.NVar("@Arama", search, 120) };
            }

            return new SqlParameter[0];
        }

        protected int? CurrentKey
        {
            get { return _currentKey; }
        }

        protected DataRow CurrentRow
        {
            get
            {
                if (_grid == null || _grid.CurrentRow == null)
                {
                    return null;
                }

                DataRowView view = _grid.CurrentRow.DataBoundItem as DataRowView;
                return view == null ? null : view.Row;
            }
        }

        protected ManagementForm()
        {
            Rectangle workArea = Screen.PrimaryScreen.WorkingArea;
            int minWidth = Math.Min(1120, workArea.Width);
            int minHeight = Math.Min(640, workArea.Height);

            Text = "DisKlinigiDB";
            BackColor = Theme.Background;
            Font = Theme.Ui(9.5f);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(minWidth, minHeight);
            Size = new Size(
                Math.Min(1300, workArea.Width),
                Math.Min(840, workArea.Height));
            KeyPreview = true;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (!_built)
            {
                BuildLayout();
                _built = true;
            }

            LoadLookups();
            LoadData();
        }


        private void BuildLayout()
        {
            Text = ModuleTitle + "  •  DisKlinigiDB";

            FieldSpec[] specs = CreateFields();

            foreach (FieldSpec spec in specs)
            {
                _editors.Add(new EditorField(spec));
            }

            Panel content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Background,
                Padding = new Padding(18, 12, 18, 12)
            };

            Panel rightHost = new Panel
            {
                Dock = DockStyle.Right,
                Width = 414,
                BackColor = Theme.Background,
                Padding = new Padding(18, 0, 0, 0)
            };

            Panel editorCard = BuildEditorCard();
            rightHost.Controls.Add(editorCard);

            Panel gridCard = BuildGridCard();

            content.Controls.Add(gridCard);
            content.Controls.Add(rightHost);

            Panel toolbar = BuildToolbar();
            Panel header = BuildHeader();
            Control trigger = CreateTriggerArea();

            Controls.Add(content);

            if (trigger != null)
            {
                trigger.Dock = DockStyle.Bottom;
                Controls.Add(trigger);

                _triggerPanel = trigger as TriggerTestPanel;

                if (_triggerPanel != null)
                {
                    _triggerPanel.DataChanged += TriggerPanel_DataChanged;

                    Button toggle = Theme.Button(
                        "Trigger Testlerini Gizle",
                        "trigger",
                        ButtonTone.Secondary,
                        OnToggleTrigger);
                    toggle.Width = 190;
                    toggle.Height = 36;
                    toggle.Margin = new Padding(8, 2, 0, 0);
                    toggle.Font = Theme.Ui(9f, FontStyle.Bold);

                    if (_toolbarRight != null)
                    {
                        _toolbarRight.Controls.Add(toggle);
                        FitToolbarRight();
                    }
                }
            }

            Controls.Add(toolbar);
            Controls.Add(header);
        }

        private Panel BuildHeader()
        {
            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 78,
                BackColor = Theme.PrimaryDark,
                Padding = new Padding(22, 0, 22, 0)
            };

            header.Paint += delegate(object sender, PaintEventArgs e)
            {
                Theme.PaintGradient(sender, e, Theme.PrimaryDeep, Theme.Primary);
            };

            Label title = Theme.Label(ModuleTitle, 15.5f, Color.White, FontStyle.Bold);
            title.SetBounds(22, 16, 700, 30);

            Label subtitle = Theme.Label(ModuleDescription, 9f, Color.FromArgb(205, 235, 242));
            subtitle.SetBounds(24, 46, 780, 20);

            _statusLabel = Theme.Label("Hazır", 9f, Color.FromArgb(220, 245, 250), FontStyle.Bold);
            _statusLabel.TextAlign = ContentAlignment.MiddleRight;
            _statusLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _statusLabel.SetBounds(header.Width - 442, 28, 420, 22);

            header.Controls.Add(title);
            header.Controls.Add(subtitle);
            header.Controls.Add(_statusLabel);

            return header;
        }

        private Panel BuildToolbar()
        {
            Panel toolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = Theme.Surface,
                Padding = new Padding(18, 10, 18, 10)
            };

            toolbar.Paint += Theme.PaintTopBorder;

            FlowLayoutPanel left = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                Width = 580,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            Label searchLabel = Theme.Label("Ara", 9f, Theme.Muted, FontStyle.Bold);
            searchLabel.AutoSize = true;
            searchLabel.Margin = new Padding(0, 11, 8, 0);

            _searchBox = new TextBox
            {
                Width = 250,
                Font = Theme.Ui(10f),
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 5, 8, 0)
            };

            _searchBox.KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    LoadData();
                }
            };

            Button searchButton = Theme.Button("Ara", "search", ButtonTone.Secondary, delegate { LoadData(); });
            searchButton.Width = 88;
            searchButton.Height = 34;
            searchButton.Margin = new Padding(0, 3, 8, 0);

            Button refreshButton = Theme.Button("Yenile", "refresh", ButtonTone.Secondary, delegate { LoadData(CurrentKey); });
            refreshButton.Width = 100;
            refreshButton.Height = 34;
            refreshButton.Margin = new Padding(0, 3, 12, 0);

            _countLabel = Theme.Label("0 kayıt", 8.75f, Theme.Muted);
            _countLabel.AutoSize = true;
            _countLabel.Margin = new Padding(4, 13, 0, 0);

            left.Controls.Add(searchLabel);
            left.Controls.Add(_searchBox);
            left.Controls.Add(searchButton);
            left.Controls.Add(refreshButton);
            left.Controls.Add(_countLabel);

            FlowLayoutPanel right = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = ToolbarRightWidth,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            _toolbarRight = right;

            Button newButton = Theme.Button("Yeni Kayıt", "add", ButtonTone.Primary, OnNewClick);
            newButton.Width = 138;
            newButton.Height = 36;
            newButton.Margin = new Padding(0, 2, 0, 0);
            right.Controls.Add(newButton);

            Control[] extras = CreateToolbarExtras();

            if (extras != null)
            {
                foreach (Control extra in extras)
                {
                    right.Controls.Add(extra);
                }
            }

            FitToolbarRight();

            toolbar.Controls.Add(left);
            toolbar.Controls.Add(right);

            return toolbar;
        }

        private void FitToolbarRight()
        {
            if (_toolbarRight == null)
            {
                return;
            }

            int required = 4;

            foreach (Control control in _toolbarRight.Controls)
            {
                required += Math.Max(control.Width, control.PreferredSize.Width)
                    + control.Margin.Horizontal;
            }

            _toolbarRight.Width = Math.Max(ToolbarRightWidth, required);
        }

        private Panel BuildGridCard()
        {
            Panel card = Theme.Card();
            card.Dock = DockStyle.Fill;
            card.Padding = new Padding(12);

            _grid = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleGrid(_grid);

            string[] moneyColumns = MoneyColumns;
            if (moneyColumns != null && moneyColumns.Length > 0)
            {
                _grid.CellFormatting += delegate(object sender, DataGridViewCellFormattingEventArgs e)
                {
                    if (e.RowIndex < 0 || e.Value == null || e.Value == DBNull.Value)
                    {
                        return;
                    }

                    string columnName = _grid.Columns[e.ColumnIndex].Name;
                    if (Array.IndexOf(moneyColumns, columnName) < 0)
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
                };
            }

            _grid.SelectionChanged += delegate
            {
                if (!_suspendSelection)
                {
                    SyncFromSelection();
                }
            };

            _grid.CellDoubleClick += delegate(object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0)
                {
                    OnRowDoubleClick();
                }
            };

            card.Controls.Add(_grid);
            return card;
        }

        private Panel BuildEditorCard()
        {
            Panel card = Theme.Card();
            card.Dock = DockStyle.Fill;
            card.Padding = new Padding(14, 12, 14, 12);

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.Transparent
            };

            Label title = Theme.Label("Kayıt Bilgileri", 11.5f, Theme.Text, FontStyle.Bold);
            title.SetBounds(0, 0, 340, 24);

            Label hint = Theme.Label(
                "Listeden seçin veya yeni kayıt ekleyin.  * zorunlu alan",
                8.5f,
                Theme.Muted);
            hint.SetBounds(0, 26, 340, 18);

            header.Controls.Add(title);
            header.Controls.Add(hint);

            _editorFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 4, 0, 4)
            };

            Control editorExtra = CreateEditorExtra();
            bool extraAdded = false;

            foreach (EditorField field in _editors)
            {
                _editorFlow.Controls.Add(field.Row);

                if (!extraAdded
                    && editorExtra != null
                    && field.Spec.Name == EditorExtraAfterField)
                {
                    _editorFlow.Controls.Add(editorExtra);
                    extraAdded = true;
                }
            }

            if (editorExtra != null && !extraAdded)
            {
                _editorFlow.Controls.Add(editorExtra);
            }

            TableLayoutPanel buttons = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 44,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 4, 0, 0)
            };

            for (int i = 0; i < 3; i++)
            {
                buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333f));
            }

            Button insert = Theme.Button("Ekle", "add", ButtonTone.Primary, OnInsert);
            insert.Dock = DockStyle.Fill;
            insert.Height = 36;
            insert.Margin = new Padding(0, 0, 5, 0);
            insert.Font = Theme.Ui(9f, FontStyle.Bold);

            Button update = Theme.Button("Güncelle", "edit", ButtonTone.Secondary, OnUpdate);
            update.Dock = DockStyle.Fill;
            update.Height = 36;
            update.Margin = new Padding(3, 0, 3, 0);
            update.Font = Theme.Ui(9f, FontStyle.Bold);

            Button delete = Theme.Button("Sil", "delete", ButtonTone.Danger, OnDelete);
            delete.Dock = DockStyle.Fill;
            delete.Height = 36;
            delete.Margin = new Padding(5, 0, 0, 0);
            delete.Font = Theme.Ui(9f, FontStyle.Bold);
            delete.Enabled = AuthSession.CanDelete;
            delete.BackColor = AuthSession.CanDelete
                ? Theme.Danger
                : Color.FromArgb(148, 163, 184);

            buttons.Controls.Add(insert, 0, 0);
            buttons.Controls.Add(update, 1, 0);
            buttons.Controls.Add(delete, 2, 0);

            card.Controls.Add(_editorFlow);
            card.Controls.Add(buttons);
            card.Controls.Add(header);

            return card;
        }


        private void LoadLookups()
        {
            foreach (EditorField field in _editors)
            {
                try
                {
                    field.LoadLookup();
                }
                catch (Exception ex)
                {
                    SetStatus("Liste yüklenemedi: " + ex.Message, Theme.Danger);
                }
            }
        }

        protected void LoadData(int? selectKey = null)
        {
            try
            {
                _suspendSelection = true;

                string search = _searchBox == null ? null : _searchBox.Text.Trim();
                _table = Db.Query(ProcedurePrefix + "_Select", BuildSelectParameters(search));
                _grid.DataSource = _table.DefaultView;
                ApplyHiddenColumns();

                ApplyClientFilter(search);

                if (selectKey.HasValue)
                {
                    SelectRowByKey(selectKey.Value);
                }
            }
            catch (Exception ex)
            {
                SetStatus("Liste yüklenemedi: " + ex.Message, Theme.Danger);
            }
            finally
            {
                _suspendSelection = false;
                UpdateCount();
                SyncFromSelection();
            }
        }

        private void ApplyHiddenColumns()
        {
            string[] hiddenColumns = HiddenColumns;

            if (hiddenColumns == null || hiddenColumns.Length == 0)
            {
                return;
            }

            foreach (DataGridViewColumn column in _grid.Columns)
            {
                if (Array.IndexOf(hiddenColumns, column.Name) >= 0)
                {
                    column.Visible = false;
                }
            }
        }

        private void ApplyClientFilter(string search)
        {
            if (_table == null)
            {
                return;
            }

            if (UsesServerSearch || string.IsNullOrWhiteSpace(search) || ClientSearchColumns.Length == 0)
            {
                _table.DefaultView.RowFilter = string.Empty;
                return;
            }

            string escaped = search.Replace("'", "''");
            List<string> conditions = new List<string>();

            foreach (string column in ClientSearchColumns)
            {
                conditions.Add(column + " LIKE '%" + escaped + "%'");
            }

            _table.DefaultView.RowFilter = string.Join(" OR ", conditions);
        }

        private void SelectRowByKey(int key)
        {
            foreach (DataGridViewRow row in _grid.Rows)
            {
                object value = row.Cells[KeyFieldName].Value;

                if (value != null && value != DBNull.Value && Convert.ToInt32(value) == key)
                {
                    row.Selected = true;
                    _grid.CurrentCell = row.Cells[KeyFieldName];
                    return;
                }
            }
        }

        private void SyncFromSelection()
        {
            DataRow row = CurrentRow;

            if (row == null || row.RowState == DataRowState.Deleted)
            {
                _currentKey = null;
                ClearEditors();
                OnEditorsSynced();
                return;
            }

            _currentKey = Convert.ToInt32(row[KeyFieldName]);

            foreach (EditorField field in _editors)
            {
                field.SetFromRow(row);
            }

            OnEditorsSynced();
        }

        private void UpdateCount()
        {
            if (_countLabel == null || _grid == null)
            {
                return;
            }

            _countLabel.Text = _grid.Rows.Count + " kayıt";
        }

        private void ClearEditors()
        {
            foreach (EditorField field in _editors)
            {
                field.Clear();
            }
        }


        private void OnNewClick(object sender, EventArgs e)
        {
            _currentKey = null;
            _suspendSelection = true;
            _grid.ClearSelection();
            _grid.CurrentCell = null;
            _suspendSelection = false;

            ClearEditors();
            OnEditorsSynced();
            SetStatus("Yeni kayıt modu: alanları doldurup Ekle'ye basın.", Theme.Primary);
        }

        private void OnInsert(object sender, EventArgs e)
        {
            string error;
            EditorField firstInvalid;
            Control firstInvalidControl;

            if (!ValidateAll(out error, out firstInvalid, out firstInvalidControl))
            {
                Warn(error);
                FocusInvalid(firstInvalid, firstInvalidControl);
                return;
            }

            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>();

                foreach (EditorField field in _editors)
                {
                    if (!field.Spec.IsKey && field.Spec.IncludeInInsert)
                    {
                        parameters.Add(field.CreateParameter());
                    }
                }

                AdjustParameters(parameters, false);

                SqlParameter output = Db.OutputInt(InsertOutputName);
                parameters.Add(output);

                Db.Execute(ProcedurePrefix + "_Insert", parameters.ToArray());

                int newId = output.Value == null || output.Value == DBNull.Value
                    ? 0
                    : Convert.ToInt32(output.Value);

                SetStatus("Kayıt eklendi (ID: " + newId + ").", Theme.Success);
                LoadData(newId > 0 ? (int?)newId : null);
                OnAfterSave(newId, false);
            }
            catch (Exception ex)
            {
                HandleError(ex, true);
            }
        }

        private void OnUpdate(object sender, EventArgs e)
        {
            if (!_currentKey.HasValue)
            {
                Warn("Güncellemek için listeden bir kayıt seçin.");
                return;
            }

            string error;
            EditorField firstInvalid;
            Control firstInvalidControl;

            if (!ValidateAll(out error, out firstInvalid, out firstInvalidControl))
            {
                Warn(error);
                FocusInvalid(firstInvalid, firstInvalidControl);
                return;
            }

            int key = _currentKey.Value;

            try
            {
                List<SqlParameter> parameters = new List<SqlParameter>
                {
                    Db.Int("@" + KeyFieldName, key)
                };

                foreach (EditorField field in _editors)
                {
                    if (!field.Spec.IsKey)
                    {
                        parameters.Add(field.CreateParameter());
                    }
                }

                AdjustParameters(parameters, true);

                Db.Execute(ProcedurePrefix + "_Update", parameters.ToArray());

                SetStatus("Kayıt güncellendi (ID: " + key + ").", Theme.Success);
                LoadData(key);
                OnAfterSave(key, true);
            }
            catch (Exception ex)
            {
                HandleError(ex, true);
            }
        }

        private void OnDelete(object sender, EventArgs e)
        {
            if (!AuthSession.CanDelete)
            {
                Warn("Silme yetkisi yalnızca Yönetici ve Doktor rollerine açıktır.");
                return;
            }

            if (!_currentKey.HasValue)
            {
                Warn("Silmek için listeden bir kayıt seçin.");
                return;
            }

            int key = _currentKey.Value;

            DialogResult confirm = MessageBox.Show(
                this,
                "Seçili kaydı silmek istediğinize emin misiniz?\n\n" + DeleteConfirmNote,
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Db.Execute(ProcedurePrefix + "_Delete", Db.Int("@" + KeyFieldName, key));
                SetStatus("Kayıt silindi (ID: " + key + ").", Theme.Success);
                _currentKey = null;
                LoadData();
            }
            catch (Exception ex)
            {
                HandleError(ex, true);
            }
        }

        private bool ValidateAll(
            out string error,
            out EditorField firstInvalid,
            out Control firstInvalidControl)
        {
            error = null;
            firstInvalid = null;
            firstInvalidControl = null;

            foreach (EditorField field in _editors)
            {
                if (field.Spec.IsKey)
                {
                    continue;
                }

                string fieldError;

                if (!field.Validate(out fieldError))
                {
                    error = fieldError;
                    firstInvalid = field;
                    return false;
                }
            }

            Control extraInvalid = ValidateExtra(out error);

            if (error != null)
            {
                firstInvalidControl = extraInvalid;
                return false;
            }

            return true;
        }

        private static void FocusInvalid(EditorField firstInvalid, Control firstInvalidControl)
        {
            if (firstInvalid != null)
            {
                firstInvalid.Input.Focus();
            }
            else if (firstInvalidControl != null)
            {
                firstInvalidControl.Focus();
            }
        }


        protected void SetStatus(string message, Color color)
        {
            if (_statusLabel == null)
            {
                return;
            }

            _statusLabel.Text = message;
            _statusLabel.ForeColor = color;
        }

        protected void Warn(string message)
        {
            MessageBox.Show(this, message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void HandleError(Exception ex, bool showDialog)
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

            SetStatus(message, Theme.Danger);

            if (showDialog)
            {
                MessageBox.Show(this, message, "İşlem Tamamlanamadı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void TriggerPanel_DataChanged(object sender, EventArgs e)
        {
            if (_built && Visible)
            {
                LoadData(CurrentKey);
            }
        }

        private void OnToggleTrigger(object sender, EventArgs e)
        {
            if (_triggerPanel == null)
            {
                return;
            }

            _triggerPanel.Visible = !_triggerPanel.Visible;

            Button button = sender as Button;

            if (button != null)
            {
                button.Text = _triggerPanel.Visible
                    ? "Trigger Testlerini Gizle"
                    : "Trigger Testlerini Göster";
            }
        }
    }
}
