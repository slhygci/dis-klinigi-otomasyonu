using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using DisKlinigi.WinForms.Data;

namespace DisKlinigi.WinForms.UI.Controls
{
    internal enum FieldKind
    {
        Text,
        Multiline,
        Integer,
        Decimal,
        Date,
        DateTime,
        Bit,
        Choice,
        Lookup
    }

    internal sealed class FieldSpec
    {
        public string Name { get; set; }
        public string Label { get; set; }
        public FieldKind Kind { get; set; }
        public bool Required { get; set; }
        public bool IsKey { get; set; }
        public bool ReadOnly { get; set; }
        public bool IncludeInInsert { get; set; }
        public int MaxLength { get; set; }
        public int EditorHeight { get; set; }
        public int ExactLength { get; set; }
        public SqlDbType DbType { get; set; }
        public int DbSize { get; set; }
        public string[] Items { get; set; }
        public string DefaultText { get; set; }
        public bool DefaultChecked { get; set; }
        public string LookupProcedure { get; set; }
        public string LookupDisplayMember { get; set; }
        public string LookupValueMember { get; set; }

        public FieldSpec()
        {
            Kind = FieldKind.Text;
            IncludeInInsert = true;
            MaxLength = 100;
            EditorHeight = 26;
            DbType = SqlDbType.NVarChar;
            DefaultChecked = true;
        }

        public static FieldSpec Key(string name, string label)
        {
            return new FieldSpec
            {
                Name = name,
                Label = label,
                IsKey = true,
                ReadOnly = true,
                Required = true,
                Kind = FieldKind.Integer,
                DbType = SqlDbType.Int
            };
        }

        public static FieldSpec Text(
            string name,
            string label,
            bool required = false,
            int maxLength = 100,
            SqlDbType dbType = SqlDbType.NVarChar,
            int dbSize = 0)
        {
            return new FieldSpec
            {
                Name = name,
                Label = label,
                Required = required,
                MaxLength = maxLength,
                DbType = dbType,
                DbSize = dbSize
            };
        }

        public static FieldSpec Multiline(string name, string label, int maxLength = 250, bool required = false)
        {
            return new FieldSpec
            {
                Name = name,
                Label = label,
                Kind = FieldKind.Multiline,
                Required = required,
                MaxLength = maxLength,
                EditorHeight = 54
            };
        }

        public static FieldSpec Integer(string name, string label, bool required = false)
        {
            return new FieldSpec
            {
                Name = name,
                Label = label,
                Kind = FieldKind.Integer,
                Required = required,
                DbType = SqlDbType.Int,
                MaxLength = 6
            };
        }

        public static FieldSpec Decimal(string name, string label, bool required = false)
        {
            return new FieldSpec
            {
                Name = name,
                Label = label,
                Kind = FieldKind.Decimal,
                Required = required,
                DbType = SqlDbType.Decimal,
                MaxLength = 14
            };
        }

        public static FieldSpec Date(string name, string label, bool required = false)
        {
            return new FieldSpec
            {
                Name = name,
                Label = label,
                Kind = FieldKind.Date,
                Required = required,
                DbType = SqlDbType.Date,
                MaxLength = 10
            };
        }

        public static FieldSpec DateTime(string name, string label, bool required = false)
        {
            return new FieldSpec
            {
                Name = name,
                Label = label,
                Kind = FieldKind.DateTime,
                Required = required,
                DbType = SqlDbType.DateTime2,
                MaxLength = 16
            };
        }

        public static FieldSpec Bool(string name, string label, bool defaultValue = true)
        {
            return new FieldSpec
            {
                Name = name,
                Label = label,
                Kind = FieldKind.Bit,
                DbType = SqlDbType.Bit,
                DefaultChecked = defaultValue
            };
        }

        public static FieldSpec Choice(string name, string label, string[] items, bool required = true)
        {
            return new FieldSpec
            {
                Name = name,
                Label = label,
                Kind = FieldKind.Choice,
                Required = required,
                Items = items,
                DbType = SqlDbType.VarChar,
                DbSize = 20,
                MaxLength = 20
            };
        }

        public static FieldSpec Lookup(
            string name,
            string label,
            string procedure,
            string displayMember,
            string valueMember,
            bool required = true)
        {
            return new FieldSpec
            {
                Name = name,
                Label = label,
                Kind = FieldKind.Lookup,
                Required = required,
                LookupProcedure = procedure,
                LookupDisplayMember = displayMember,
                LookupValueMember = valueMember,
                DbType = SqlDbType.Int
            };
        }
    }

    internal sealed class EditorField
    {
        private readonly FieldSpec _spec;
        private Panel _row;
        private TextBox _text;
        private CheckBox _check;
        private ComboBox _combo;
        private DateTimePicker _date;
        private readonly List<KeyValuePair<int, string>> _lookupItems = new List<KeyValuePair<int, string>>();
        private bool _hasLookup;
        private bool _suppressLookupEvents;
        private bool _suppressValueEvents;
        private int? _lastLookupId;

        public EditorField(FieldSpec spec)
        {
            _spec = spec;
            Build();
        }

        public event EventHandler ValueChanged;

        public FieldSpec Spec
        {
            get { return _spec; }
        }

        public int? SelectedLookupId
        {
            get
            {
                if (_spec.Kind != FieldKind.Lookup || _combo == null)
                {
                    return null;
                }

                int id;
                return _hasLookup && TryResolveLookupId(_combo.Text, out id) ? (int?)id : null;
            }
        }

        public Control Row
        {
            get { return _row; }
        }

        public Control Input
        {
            get
            {
                if (_text != null)
                {
                    return _text;
                }

                if (_combo != null)
                {
                    return _combo;
                }

                if (_date != null)
                {
                    return _date;
                }

                return _check;
            }
        }

        private void Build()
        {
            _row = new Panel
            {
                Width = 334,
                Height = _spec.EditorHeight + 20,
                Margin = new Padding(0, 0, 0, 4),
                BackColor = Color.Transparent
            };

            Label caption = new Label
            {
                Text = _spec.Label + (_spec.Required && !_spec.IsKey ? " *" : string.Empty),
                Font = Theme.Ui(8.5f, FontStyle.Bold),
                ForeColor = _spec.IsKey ? Theme.Muted : Theme.PrimaryDark,
                AutoSize = false,
                Height = 16,
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleLeft
            };

            Control input = CreateInput();
            input.Dock = DockStyle.Top;

            _row.Controls.Add(input);
            _row.Controls.Add(caption);
        }

        private Control CreateInput()
        {
            switch (_spec.Kind)
            {
                case FieldKind.Bit:
                    _check = new CheckBox
                    {
                        Text = "Aktif",
                        Font = Theme.Ui(9.5f),
                        ForeColor = Theme.Text,
                        Height = _spec.EditorHeight,
                        Checked = _spec.DefaultChecked,
                        BackColor = Color.Transparent
                    };
                    _check.CheckedChanged += OnInputValueChanged;
                    return _check;

                case FieldKind.Date:
                    _date = new DateTimePicker
                    {
                        Format = DateTimePickerFormat.Custom,
                        CustomFormat = "dd.MM.yyyy",
                        Font = Theme.Ui(9.5f),
                        Height = _spec.EditorHeight,
                        ShowCheckBox = !_spec.Required
                    };
                    _date.ValueChanged += OnInputValueChanged;
                    return _date;

                case FieldKind.DateTime:
                    _date = new DateTimePicker
                    {
                        Format = DateTimePickerFormat.Custom,
                        CustomFormat = "dd.MM.yyyy HH:mm",
                        Font = Theme.Ui(9.5f),
                        Height = _spec.EditorHeight,
                        ShowCheckBox = !_spec.Required
                    };
                    _date.ValueChanged += OnInputValueChanged;
                    return _date;

                case FieldKind.Choice:
                    _combo = new ComboBox
                    {
                        DropDownStyle = ComboBoxStyle.DropDownList,
                        Font = Theme.Ui(9.5f),
                        Height = _spec.EditorHeight,
                        FlatStyle = FlatStyle.Flat
                    };

                    if (_spec.Items != null)
                    {
                        _combo.Items.AddRange(_spec.Items);
                    }

                    _combo.SelectedIndexChanged += OnInputValueChanged;
                    return _combo;

                case FieldKind.Lookup:
                    _combo = new ComboBox
                    {
                        DropDownStyle = ComboBoxStyle.DropDown,
                        Font = Theme.Ui(9.5f),
                        Height = _spec.EditorHeight,
                        FlatStyle = FlatStyle.Flat,
                        MaxDropDownItems = 12,
                        AutoCompleteMode = AutoCompleteMode.None
                    };
                    _combo.TextUpdate += Lookup_TextUpdate;
                    _combo.TextChanged += Lookup_TextChanged;
                    _combo.DropDown += Lookup_DropDown;
                    _combo.Leave += Lookup_Leave;
                    return _combo;

                default:
                    _text = new TextBox
                    {
                        Font = Theme.Ui(9.75f),
                        Height = _spec.EditorHeight,
                        MaxLength = _spec.MaxLength,
                        BorderStyle = BorderStyle.FixedSingle,
                        ReadOnly = _spec.ReadOnly,
                        BackColor = _spec.ReadOnly ? Color.FromArgb(241, 245, 249) : Color.White,
                        ForeColor = _spec.ReadOnly ? Theme.Muted : Theme.Text
                    };

                    if (_spec.Kind == FieldKind.Multiline)
                    {
                        _text.Multiline = true;
                        _text.ScrollBars = ScrollBars.Vertical;
                        _text.Height = _spec.EditorHeight;
                    }

                    _text.TextChanged += OnInputValueChanged;
                    return _text;
            }
        }

        private void OnInputValueChanged(object sender, EventArgs e)
        {
            if (_suppressValueEvents)
            {
                return;
            }

            EventHandler handler = ValueChanged;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        public void LoadLookup()
        {
            if (_spec.Kind != FieldKind.Lookup || _combo == null)
            {
                return;
            }

            DataTable table = Db.Query(_spec.LookupProcedure);

            _lookupItems.Clear();
            _hasLookup = true;

            foreach (DataRow row in table.Rows)
            {
                object idValue = table.Columns.Contains(_spec.LookupValueMember)
                    ? row[_spec.LookupValueMember]
                    : null;

                if (idValue == null || idValue == DBNull.Value)
                {
                    continue;
                }

                string display = BuildLookupDisplay(row);

                if (display.Length > 0)
                {
                    _lookupItems.Add(new KeyValuePair<int, string>(Convert.ToInt32(idValue), display));
                }
            }

            ShowAllLookupItems();
            _lastLookupId = null;
            _combo.SelectedIndex = -1;
            _combo.Text = string.Empty;
        }

        private string BuildLookupDisplay(DataRow row)
        {
            if (row.Table.Columns.Contains(_spec.LookupDisplayMember))
            {
                string display = Convert.ToString(row[_spec.LookupDisplayMember]);

                if (!string.IsNullOrWhiteSpace(display))
                {
                    return display.Trim();
                }
            }

            if (row.Table.Columns.Contains("Ad") && row.Table.Columns.Contains("Soyad"))
            {
                string ad = Convert.ToString(row["Ad"]);
                string soyad = Convert.ToString(row["Soyad"]);
                return (ad + " " + soyad).Trim();
            }

            return string.Empty;
        }

        private void ShowAllLookupItems()
        {
            if (_combo == null)
            {
                return;
            }

            bool previousSuppress = _suppressLookupEvents;
            string currentText = _combo.Text;

            _suppressLookupEvents = true;
            _combo.BeginUpdate();
            _combo.Items.Clear();

            foreach (KeyValuePair<int, string> item in _lookupItems)
            {
                _combo.Items.Add(item.Value);
            }

            _combo.EndUpdate();
            _combo.SelectedIndex = -1;
            _combo.Text = currentText;
            _combo.SelectionStart = currentText.Length;
            _suppressLookupEvents = previousSuppress;
        }

        private void ApplyLookupFilter(string text)
        {
            string query = (text ?? string.Empty).Trim();
            List<string> matches = new List<string>();

            foreach (KeyValuePair<int, string> item in _lookupItems)
            {
                if (query.Length == 0
                    || item.Value.IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0)
                {
                    matches.Add(item.Value);
                }
            }

            if (matches.Count == 0 && _combo.DroppedDown)
            {
                _combo.DroppedDown = false;
            }

            bool previousSuppress = _suppressLookupEvents;
            _suppressLookupEvents = true;
            _combo.BeginUpdate();
            _combo.Items.Clear();

            foreach (string match in matches)
            {
                _combo.Items.Add(match);
            }

            _combo.EndUpdate();
            _combo.Text = text ?? string.Empty;
            _combo.SelectionStart = _combo.Text.Length;
            _suppressLookupEvents = previousSuppress;

            if (_combo.Focused && matches.Count > 0 && !_combo.DroppedDown)
            {
                _combo.DroppedDown = true;
            }
        }

        private void Lookup_TextUpdate(object sender, EventArgs e)
        {
            if (_suppressLookupEvents || !_hasLookup)
            {
                return;
            }

            ApplyLookupFilter(_combo.Text);
            UpdateLookupResolved();
        }

        private void Lookup_TextChanged(object sender, EventArgs e)
        {
            if (_suppressLookupEvents || !_hasLookup)
            {
                return;
            }

            UpdateLookupResolved();
        }

        private void UpdateLookupResolved()
        {
            if (_combo == null || _spec.Kind != FieldKind.Lookup)
            {
                return;
            }

            int id;
            int? resolved = _hasLookup && TryResolveLookupId(_combo.Text, out id)
                ? (int?)id
                : null;

            if (resolved != _lastLookupId)
            {
                _lastLookupId = resolved;
                OnInputValueChanged(_combo, EventArgs.Empty);
            }
        }

        private void Lookup_DropDown(object sender, EventArgs e)
        {
            if (_suppressLookupEvents || !_hasLookup)
            {
                return;
            }

            int id;
            bool validSelection = TryResolveLookupId(_combo.Text, out id);
            bool allShown = _combo.Items.Count == _lookupItems.Count;

            if (!allShown && (validSelection || _combo.Items.Count == 0))
            {
                ShowAllLookupItems();
            }
        }

        private void Lookup_Leave(object sender, EventArgs e)
        {
            if (_suppressLookupEvents || !_hasLookup)
            {
                return;
            }

            string text = _combo.Text.Trim();

            if (text.Length == 0)
            {
                return;
            }

            int id;

            if (TryResolveLookupId(text, out id))
            {
                SelectLookupValue(id);
                return;
            }

            string singleMatch = null;
            int matchCount = 0;

            foreach (KeyValuePair<int, string> item in _lookupItems)
            {
                if (item.Value.IndexOf(text, StringComparison.CurrentCultureIgnoreCase) >= 0)
                {
                    singleMatch = item.Value;
                    matchCount++;

                    if (matchCount > 1)
                    {
                        break;
                    }
                }
            }

            if (matchCount == 1)
            {
                _suppressLookupEvents = true;
                _combo.Text = singleMatch;
                _combo.SelectionStart = singleMatch.Length;
                _suppressLookupEvents = false;
            }

            UpdateLookupResolved();
        }

        private bool TryResolveLookupId(string text, out int id)
        {
            id = 0;
            string trimmed = (text ?? string.Empty).Trim();

            if (trimmed.Length == 0)
            {
                return false;
            }

            foreach (KeyValuePair<int, string> item in _lookupItems)
            {
                if (string.Equals(item.Value, trimmed, StringComparison.CurrentCultureIgnoreCase))
                {
                    id = item.Key;
                    return true;
                }
            }

            return false;
        }

        public void Clear()
        {
            bool previousValueSuppress = _suppressValueEvents;
            _suppressValueEvents = true;

            try
            {
                if (_text != null)
                {
                    _text.Text = _spec.IsKey ? string.Empty : (_spec.DefaultText ?? string.Empty);
                    return;
                }

                if (_check != null)
                {
                    _check.Checked = _spec.DefaultChecked;
                    return;
                }

                if (_combo != null)
                {
                    if (_spec.Kind == FieldKind.Choice)
                    {
                        _combo.SelectedIndex = _spec.Required && _combo.Items.Count > 0 ? 0 : -1;
                    }
                    else
                    {
                        bool previousSuppress = _suppressLookupEvents;
                        _suppressLookupEvents = true;
                        ShowAllLookupItems();
                        _lastLookupId = null;
                        _combo.SelectedIndex = -1;
                        _combo.Text = string.Empty;
                        _suppressLookupEvents = previousSuppress;
                    }

                    return;
                }

                if (_date != null)
                {
                    _date.Checked = _spec.Required;

                    if (_spec.Required)
                    {
                        _date.Value = DateTime.Now;
                    }
                }
            }
            finally
            {
                _suppressValueEvents = previousValueSuppress;
            }
        }

        public void SetFromRow(DataRow row)
        {
            object value = null;

            if (row != null && row.Table.Columns.Contains(_spec.Name))
            {
                value = row[_spec.Name];
            }

            bool isNull = value == null || value == DBNull.Value;

            bool previousValueSuppress = _suppressValueEvents;
            _suppressValueEvents = true;

            try
            {
                SetFromRowCore(value, isNull);
            }
            finally
            {
                _suppressValueEvents = previousValueSuppress;
            }
        }

        private void SetFromRowCore(object value, bool isNull)
        {
            if (_text != null)
            {
                if (isNull)
                {
                    _text.Text = string.Empty;
                }
                else if (_spec.Kind == FieldKind.Decimal)
                {
                    _text.Text = Convert.ToDecimal(value).ToString("0.##", CultureInfo.CurrentCulture);
                }
                else if (_spec.Kind == FieldKind.Date)
                {
                    _text.Text = Convert.ToDateTime(value).ToString("dd.MM.yyyy");
                }
                else
                {
                    _text.Text = Convert.ToString(value);
                }

                return;
            }

            if (_check != null)
            {
                _check.Checked = !isNull && Convert.ToBoolean(value);
                return;
            }

            if (_date != null)
            {
                if (isNull)
                {
                    _date.Checked = false;
                }
                else
                {
                    _date.Value = Convert.ToDateTime(value);
                    _date.Checked = true;
                }

                return;
            }

            if (_combo != null)
            {
                if (_spec.Kind == FieldKind.Choice)
                {
                    _combo.SelectedIndex = -1;

                    if (isNull)
                    {
                        return;
                    }

                    string text = Convert.ToString(value);
                    int index = _combo.FindStringExact(text);

                    if (index >= 0)
                    {
                        _combo.SelectedIndex = index;
                    }
                }
                else
                {
                    bool previousSuppress = _suppressLookupEvents;
                    _suppressLookupEvents = true;

                    if (isNull)
                    {
                        ShowAllLookupItems();
                        _lastLookupId = null;
                        _combo.SelectedIndex = -1;
                        _combo.Text = string.Empty;
                    }
                    else
                    {
                        SelectLookupValue(Convert.ToInt32(value));
                    }

                    _suppressLookupEvents = previousSuppress;
                }
            }
        }

        private void SelectLookupValue(int id)
        {
            bool previousSuppress = _suppressLookupEvents;
            _suppressLookupEvents = true;
            ShowAllLookupItems();

            for (int i = 0; i < _lookupItems.Count && i < _combo.Items.Count; i++)
            {
                if (_lookupItems[i].Key == id)
                {
                    _combo.SelectedIndex = i;
                    _lastLookupId = id;
                    _suppressLookupEvents = previousSuppress;
                    return;
                }
            }

            _combo.SelectedIndex = -1;
            _combo.Text = string.Empty;
            _lastLookupId = null;
            _suppressLookupEvents = previousSuppress;
        }

        public bool IsEmpty()
        {
            if (_text != null)
            {
                return _text.Text.Trim().Length == 0;
            }

            if (_combo != null)
            {
                if (_spec.Kind == FieldKind.Lookup)
                {
                    int id;
                    return !TryResolveLookupId(_combo.Text, out id);
                }

                return _combo.SelectedIndex < 0;
            }

            if (_date != null)
            {
                return !_date.Checked;
            }

            return false;
        }

        public bool Validate(out string error)
        {
            error = null;

            if (_spec.Required && IsEmpty())
            {
                error = _spec.Label + " alanı zorunludur.";
                return false;
            }

            if (_spec.Kind == FieldKind.Lookup && _combo != null)
            {
                string typed = _combo.Text.Trim();
                int id;

                if (typed.Length > 0 && !TryResolveLookupId(typed, out id))
                {
                    error = _spec.Label + " için listeden geçerli bir kayıt seçin.";
                    return false;
                }
            }

            if (_text == null)
            {
                return true;
            }

            string text = _text.Text.Trim();

            if (text.Length == 0)
            {
                return true;
            }

            if (_spec.ExactLength > 0 && text.Length != _spec.ExactLength)
            {
                error = _spec.Label + " tam " + _spec.ExactLength + " karakter olmalıdır.";
                return false;
            }

            if (_spec.Kind == FieldKind.Integer)
            {
                int intValue;

                if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentCulture, out intValue))
                {
                    error = _spec.Label + " alanı tam sayı olmalıdır.";
                    return false;
                }
            }

            if (_spec.Kind == FieldKind.Decimal)
            {
                decimal decimalValue;

                if (!TryDecimal(text, out decimalValue))
                {
                    error = _spec.Label + " alanı sayı olmalıdır (örn. 1500,50).";
                    return false;
                }
            }

            return true;
        }

        public SqlParameter CreateParameter()
        {
            SqlParameter parameter;
            object value = GetValue();

            if (_spec.Kind == FieldKind.Decimal)
            {
                parameter = new SqlParameter("@" + _spec.Name, SqlDbType.Decimal);
                parameter.Precision = 10;
                parameter.Scale = 2;
            }
            else if (_spec.Kind == FieldKind.Integer || _spec.Kind == FieldKind.Lookup)
            {
                parameter = new SqlParameter("@" + _spec.Name, SqlDbType.Int);
            }
            else if (_spec.DbSize > 0)
            {
                parameter = new SqlParameter("@" + _spec.Name, _spec.DbType, _spec.DbSize);
            }
            else
            {
                parameter = new SqlParameter("@" + _spec.Name, _spec.DbType);
            }

            parameter.Value = value ?? DBNull.Value;
            return parameter;
        }

        private object GetValue()
        {
            if (_check != null)
            {
                return _check.Checked;
            }

            if (_date != null)
            {
                if (!_date.Checked)
                {
                    return null;
                }

                return _spec.Kind == FieldKind.Date
                    ? (object)_date.Value.Date
                    : _date.Value;
            }

            if (_combo != null)
            {
                if (_spec.Kind == FieldKind.Choice)
                {
                    return _combo.SelectedIndex < 0 ? null : Convert.ToString(_combo.SelectedItem);
                }

                int id;
                return TryResolveLookupId(_combo.Text, out id) ? (object)id : null;
            }

            string text = _text.Text.Trim();

            if (text.Length == 0)
            {
                return null;
            }

            if (_spec.Kind == FieldKind.Integer)
            {
                int intValue;
                return int.TryParse(text, NumberStyles.Integer, CultureInfo.CurrentCulture, out intValue)
                    ? (object)intValue
                    : null;
            }

            if (_spec.Kind == FieldKind.Decimal)
            {
                decimal decimalValue;
                return TryDecimal(text, out decimalValue) ? (object)decimalValue : null;
            }

            return text;
        }

        private static bool TryDecimal(string text, out decimal value)
        {
            string cleaned = text
                .Replace(" ", string.Empty)
                .Replace("\u00A0", string.Empty)
                .Replace("₺", string.Empty)
                .Replace("TL", string.Empty)
                .Replace("Tl", string.Empty)
                .Replace("tl", string.Empty);

            if (decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.CurrentCulture, out value))
            {
                return true;
            }

            return decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }
    }
}
