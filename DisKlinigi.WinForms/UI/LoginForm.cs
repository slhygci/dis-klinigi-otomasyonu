using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using DisKlinigi.WinForms.Data;

namespace DisKlinigi.WinForms.UI
{
    internal sealed class LoginForm : Form
    {
        private TextBox _userBox;
        private TextBox _passBox;
        private Label _errorLabel;
        private Button _loginButton;
        private Label _brandTitle;

        public LoginForm()
        {
            Text = "DisKlinigiDB  •  Kullanıcı Girişi";
            BackColor = Theme.Background;
            Font = Theme.Ui(9.5f);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(880, 520);
            AutoScaleMode = AutoScaleMode.Dpi;
            DoubleBuffered = true;

            BuildLayout();
        }

        private void BuildLayout()
        {
            Panel brand = new Panel
            {
                Dock = DockStyle.Left,
                Width = 380,
                BackColor = Theme.PrimaryDark
            };

            brand.Paint += delegate(object sender, PaintEventArgs e)
            {
                Theme.PaintGradient(sender, e, Theme.PrimaryDeep, Theme.Primary);

                using (SolidBrush soft = new SolidBrush(Color.FromArgb(26, 255, 255, 255)))
                {
                    e.Graphics.FillEllipse(soft, -90, -80, 300, 300);
                    e.Graphics.FillEllipse(soft, 210, 330, 260, 260);
                }

                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                using (SolidBrush logoFill = new SolidBrush(Color.FromArgb(42, 255, 255, 255)))
                using (Pen logoRing = new Pen(Color.FromArgb(110, 255, 255, 255), 1.5f))
                {
                    e.Graphics.FillEllipse(logoFill, 38, 44, 73, 73);
                    e.Graphics.DrawEllipse(logoRing, 38, 44, 73, 73);
                }

                using (Bitmap tooth = IconFactory.Get("tooth", Color.White, 40))
                {
                    e.Graphics.DrawImage(tooth, 38 + (74 - 40) / 2, 44 + (74 - 40) / 2, 40, 40);
                }
            };

            _brandTitle = Theme.Label(
                "DİŞ KLİNİĞİ\r\nYÖNETİM SİSTEMİ",
                21f,
                Color.White,
                FontStyle.Bold);
            _brandTitle.SetBounds(42, 146, 320, 86);

            Label brandText = Theme.Label(
                "Hasta, tedavi, randevu ve gelir takibini tek ekrandan yönetin.",
                10f,
                Color.FromArgb(215, 240, 246));
            brandText.SetBounds(44, 248, 292, 48);

            Label bullets = Theme.Label(
                "●  Rol tabanlı yetkilendirme\r\n" +
                "●  Stored procedure tabanlı veri erişimi\r\n" +
                "●  Trigger denetimli kayıt takibi",
                9f,
                Color.FromArgb(205, 235, 242));
            bullets.SetBounds(44, 320, 300, 76);

            Label brandFooter = Theme.Label(
                "DisKlinigiDB v1.0  •  MSSQL 2025 Express",
                8.5f,
                Color.FromArgb(170, 220, 232));
            brandFooter.SetBounds(44, 464, 300, 20);

            brand.Controls.Add(_brandTitle);
            brand.Controls.Add(brandText);
            brand.Controls.Add(bullets);
            brand.Controls.Add(brandFooter);

            Panel right = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.Background,
                Padding = new Padding(36, 32, 36, 30)
            };

            Panel card = Theme.Card();
            card.Dock = DockStyle.Fill;
            card.Padding = new Padding(28, 24, 28, 20);

            Label title = Theme.Label("Sisteme Giriş", 16f, Theme.PrimaryDark, FontStyle.Bold);
            title.SetBounds(30, 22, 320, 34);

            Label description = Theme.Label(
                "DisKlinigiDB kullanıcı hesabınızla oturum açın.",
                9f,
                Theme.Muted);
            description.SetBounds(31, 58, 330, 22);

            Label userLabel = Theme.Label("Kullanıcı Adı", 8.75f, Theme.PrimaryDark, FontStyle.Bold);
            userLabel.SetBounds(31, 98, 200, 18);

            _userBox = new TextBox
            {
                Font = Theme.Ui(10.5f),
                BorderStyle = BorderStyle.FixedSingle,
                MaxLength = 50,
                Location = new Point(31, 119),
                Width = 328
            };

            Label passLabel = Theme.Label("Şifre", 8.75f, Theme.PrimaryDark, FontStyle.Bold);
            passLabel.SetBounds(31, 160, 200, 18);

            _passBox = new TextBox
            {
                Font = Theme.Ui(10.5f),
                BorderStyle = BorderStyle.FixedSingle,
                MaxLength = 100,
                UseSystemPasswordChar = true,
                Location = new Point(31, 181),
                Width = 328
            };

            _errorLabel = Theme.Label(string.Empty, 8.75f, Theme.Danger, FontStyle.Bold);
            _errorLabel.SetBounds(31, 218, 340, 38);

            _loginButton = Theme.Button("Giriş Yap", "login", ButtonTone.Primary, OnLoginClick);
            _loginButton.SetBounds(31, 262, 330, 42);
            _loginButton.Font = Theme.Ui(10f, FontStyle.Bold);

            card.Controls.Add(title);
            card.Controls.Add(description);
            card.Controls.Add(userLabel);
            card.Controls.Add(_userBox);
            card.Controls.Add(passLabel);
            card.Controls.Add(_passBox);
            card.Controls.Add(_errorLabel);
            card.Controls.Add(_loginButton);

            right.Controls.Add(card);

            AcceptButton = _loginButton;
            Controls.Add(right);
            Controls.Add(brand);

            Shown += delegate { _userBox.Focus(); };
        }

        private void OnLoginClick(object sender, EventArgs e)
        {
            string kullaniciAdi = _userBox.Text.Trim();
            string sifre = _passBox.Text;

            _errorLabel.Text = string.Empty;

            if (kullaniciAdi.Length == 0 && sifre.Length == 0)
            {
                SetError("Kullanıcı adı ve şifre zorunludur.");
                _userBox.Focus();
                return;
            }

            if (kullaniciAdi.Length == 0)
            {
                SetError("Kullanıcı adı zorunludur.");
                _userBox.Focus();
                return;
            }

            if (sifre.Length == 0)
            {
                SetError("Şifre zorunludur.");
                _passBox.Focus();
                return;
            }

            try
            {
                DataTable table = Db.Query(
                    "sp_Kullanici_Giris",
                    Db.NVar("@KullaniciAdi", kullaniciAdi, 50),
                    Db.NVar("@Sifre", sifre, 100));

                if (table.Rows.Count == 0)
                {
                    SetError("Kullanıcı adı veya şifre hatalı.");
                    return;
                }

                DataRow row = table.Rows[0];

                AuthSession.KullaniciID = Convert.ToInt32(row["KullaniciID"]);
                AuthSession.KullaniciAdi = Convert.ToString(row["KullaniciAdi"]);
                AuthSession.Rol = Convert.ToString(row["Rol"]);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 50602)
                {
                    SetError("Kullanıcı adı veya şifre hatalı ya da hesap pasif.");
                }
                else
                {
                    SetError("Giriş yapılamadı: " + ex.Message);
                }

                _passBox.SelectAll();
                _passBox.Focus();
            }
            catch (Exception ex)
            {
                SetError("Veritabanına bağlanılamadı: " + ex.Message);
            }
        }

        private void SetError(string message)
        {
            _errorLabel.Text = message;
        }
    }
}
