using System;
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

        public EditorField(FieldSpec spec)
        {
            _spec = spec;
            Build();
        }

        public FieldSpec Spec
        {
            get { return _spec; }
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

                    return _combo;

                case FieldKind.Lookup:
                    _combo = new ComboBox
                    {
                        DropDownStyle = ComboBoxStyle.DropDownList,
                        Font = Theme.Ui(9.5f),
                        Height = _spec.EditorHeight,
                        FlatStyle = FlatStyle.Flat
                    };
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

                    return _text;
            }
        }

        public void LoadLookup()
        {
            if (_spec.Kind != FieldKind.Lookup || _combo == null)
            {
                return;
            }

            DataTable table = Db.Query(_spec.LookupProcedure);
            _combo.DataSource = table;
            _combo.DisplayMember = _spec.LookupDisplayMember;
            _combo.ValueMember = _spec.LookupValueMember;
            _combo.SelectedIndex = -1;
        }

        public void Clear()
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
                if (_spec.Kind == FieldKind.Choice && _spec.Required && _combo.Items.Count > 0)
                {
                    _combo.SelectedIndex = 0;
                }
                else
                {
                    _combo.SelectedIndex = -1;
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

        public void SetFromRow(DataRow row)
        {
            object value = null;

            if (row != null && row.Table.Columns.Contains(_spec.Name))
            {
                value = row[_spec.Name];
            }

            bool isNull = value == null || value == DBNull.Value;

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
                _combo.SelectedIndex = -1;

                if (isNull)
                {
                    return;
                }

                if (_spec.Kind == FieldKind.Choice)
                {
                    string text = Convert.ToString(value);
                    int index = _combo.FindStringExact(text);

                    if (index >= 0)
                    {
                        _combo.SelectedIndex = index;
                    }
                }
                else
                {
                    SelectLookupValue(Convert.ToInt32(value));
                }
            }
        }

        private void SelectLookupValue(int id)
        {
            for (int i = 0; i < _combo.Items.Count; i++)
            {
                DataRowView view = _combo.Items[i] as DataRowView;

                if (view != null
                    && view[_spec.LookupValueMember] != DBNull.Value
                    && Convert.ToInt32(view[_spec.LookupValueMember]) == id)
                {
                    _combo.SelectedIndex = i;
                    return;
                }
            }
        }

        public bool IsEmpty()
        {
            if (_text != null)
            {
                return _text.Text.Trim().Length == 0;
            }

            if (_combo != null)
            {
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
                if (_combo.SelectedIndex < 0)
                {
                    return null;
                }

                if (_spec.Kind == FieldKind.Choice)
                {
                    return Convert.ToString(_combo.SelectedItem);
                }

                object selected = _combo.SelectedValue;
                return selected == null ? null : (object)Convert.ToInt32(selected);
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
