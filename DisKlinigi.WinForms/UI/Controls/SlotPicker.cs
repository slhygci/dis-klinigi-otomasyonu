using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace DisKlinigi.WinForms.UI.Controls
{
    internal sealed class SlotPicker : Panel
    {
        private sealed class Slot
        {
            public string Saat;
            public TimeSpan Time;
            public bool Dolu;
            public Button Button;
        }

        private static readonly string[] GridTimes =
        {
            "08:30", "09:00", "09:30", "10:00", "10:30", "11:00", "11:30",
            "13:00", "13:30", "14:00", "14:30", "15:00", "15:30", "16:00", "16:30"
        };

        private readonly List<Slot> _slots = new List<Slot>();
        private readonly Label _message;
        private Slot _selected;

        public event EventHandler SelectionChanged;

        public SlotPicker()
        {
            Width = 334;
            Height = 108;
            Margin = new Padding(0, 2, 0, 4);
            BackColor = Color.Transparent;

            Label caption = new Label
            {
                Text = "Randevu Saati *",
                Font = Theme.Ui(8.5f, FontStyle.Bold),
                ForeColor = Theme.PrimaryDark,
                AutoSize = false,
                Height = 16,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };
            caption.SetBounds(0, 0, 334, 16);
            Controls.Add(caption);

            _message = new Label
            {
                Font = Theme.Ui(8.5f),
                ForeColor = Theme.Muted,
                AutoSize = false,
                Height = 40,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent,
                Visible = false
            };
            _message.SetBounds(0, 22, 334, 40);
            Controls.Add(_message);

            const int columns = 5;
            const int buttonWidth = 65;
            const int buttonHeight = 26;
            const int gapX = 2;
            const int gapY = 3;
            const int top = 22;

            for (int i = 0; i < GridTimes.Length; i++)
            {
                string saat = GridTimes[i];
                Slot slot = new Slot
                {
                    Saat = saat,
                    Time = TimeSpan.ParseExact(saat, "hh\\:mm", CultureInfo.InvariantCulture),
                    Dolu = true
                };

                Button button = new Button
                {
                    Text = saat,
                    Font = Theme.Ui(8f, FontStyle.Bold),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.White,
                    ForeColor = Theme.Text,
                    TabStop = false,
                    Enabled = false,
                    Cursor = Cursors.Default,
                    Padding = new Padding(0),
                    Tag = slot
                };
                button.FlatAppearance.BorderSize = 1;
                button.FlatAppearance.BorderColor = Theme.Border;
                button.SetBounds(
                    (i % columns) * (buttonWidth + gapX),
                    top + (i / columns) * (buttonHeight + gapY),
                    buttonWidth,
                    buttonHeight);
                button.Click += Slot_Click;

                slot.Button = button;
                _slots.Add(slot);
                Controls.Add(button);
            }
        }

        public TimeSpan? SelectedTime
        {
            get { return _selected == null ? (TimeSpan?)null : _selected.Time; }
        }

        public bool HasSelection
        {
            get { return _selected != null; }
        }

        private void Slot_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            Slot slot = button == null ? null : button.Tag as Slot;

            if (slot == null || slot.Dolu || ReferenceEquals(_selected, slot))
            {
                return;
            }

            _selected = slot;
            RefreshStyles();
            RaiseSelectionChanged();
        }

        public void SetMessage(string message)
        {
            bool hadSelection = _selected != null;
            _selected = null;
            _message.Text = message ?? string.Empty;
            _message.Visible = !string.IsNullOrEmpty(message);

            foreach (Slot slot in _slots)
            {
                slot.Button.Visible = false;
                slot.Button.Enabled = false;
            }

            if (hadSelection)
            {
                RaiseSelectionChanged();
            }
        }

        public void SetSlots(DataTable table)
        {
            Dictionary<string, bool> states = new Dictionary<string, bool>(StringComparer.Ordinal);

            if (table != null)
            {
                foreach (DataRow row in table.Rows)
                {
                    string saat = Convert.ToString(row["Saat"]).Trim();
                    bool dolu = row["Dolu"] != DBNull.Value && Convert.ToBoolean(row["Dolu"]);
                    states[saat] = dolu;
                }
            }

            bool selectionCleared = false;

            foreach (Slot slot in _slots)
            {
                bool dolu;

                if (!states.TryGetValue(slot.Saat, out dolu))
                {
                    dolu = true;
                }

                slot.Dolu = dolu;
                slot.Button.Visible = true;
                slot.Button.Enabled = !dolu;
                slot.Button.Text = slot.Saat + (dolu ? " Dolu" : " Boş");
                slot.Button.Cursor = dolu ? Cursors.Default : Cursors.Hand;

                if (dolu && ReferenceEquals(_selected, slot))
                {
                    _selected = null;
                    selectionCleared = true;
                }
            }

            _message.Visible = false;
            _message.Text = string.Empty;
            RefreshStyles();

            if (selectionCleared)
            {
                RaiseSelectionChanged();
            }
        }

        public void ClearSelection()
        {
            if (_selected == null)
            {
                return;
            }

            _selected = null;
            RefreshStyles();
            RaiseSelectionChanged();
        }

        public bool SelectTime(TimeSpan time)
        {
            Slot match = null;

            foreach (Slot slot in _slots)
            {
                if (!slot.Dolu && slot.Time == time)
                {
                    match = slot;
                    break;
                }
            }

            if (match == null)
            {
                if (_selected != null)
                {
                    _selected = null;
                    RefreshStyles();
                    RaiseSelectionChanged();
                }

                return false;
            }

            if (!ReferenceEquals(_selected, match))
            {
                _selected = match;
                RefreshStyles();
                RaiseSelectionChanged();
            }

            return true;
        }

        private void RefreshStyles()
        {
            foreach (Slot slot in _slots)
            {
                Button button = slot.Button;

                if (slot.Dolu)
                {
                    button.BackColor = Color.FromArgb(229, 231, 235);
                    button.ForeColor = Color.FromArgb(148, 163, 184);
                    button.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
                }
                else if (ReferenceEquals(_selected, slot))
                {
                    button.BackColor = Theme.Primary;
                    button.ForeColor = Color.White;
                    button.FlatAppearance.BorderColor = Theme.PrimaryDark;
                }
                else
                {
                    button.BackColor = Color.White;
                    button.ForeColor = Theme.Text;
                    button.FlatAppearance.BorderColor = Theme.Primary;
                }
            }
        }

        private void RaiseSelectionChanged()
        {
            EventHandler handler = SelectionChanged;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }
    }
}
