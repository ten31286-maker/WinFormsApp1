using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace WinFormsApp1
{
    public class LoginForm : Form
    {
        private readonly RoundedPanel pnlCard;
        private readonly PictureBox picAvatar;
        private readonly RoundedTextBox txtUser;
        private readonly RoundedTextBox txtPass;
        private readonly CheckBox cbShow;
        private readonly GradientButton btnLogin;
        private readonly Button btnRegister;
        private readonly Label lblError;
        private readonly Button btnClose;
        private readonly System.Windows.Forms.Timer hoverTimer;
        private float btnScale = 1.0f;

        public LoginForm()
        {
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            AutoSize = false;
            ClientSize = new Size(500, 650);
            Padding = new Padding(20);

            // Card (kept but hidden - layout is done on the form)
            pnlCard = new RoundedPanel(14)
            {
                BackColor = Color.White,
                Size = new Size(360, 480),
                Location = new Point((ClientSize.Width - 360) / 2, (ClientSize.Height - 480) / 2),
                Visible = false
            };
            Controls.Add(pnlCard);

            // Close button
            btnClose = new Button
            {
                Text = "✕",
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Size = new Size(32, 32),
                Location = new Point(ClientSize.Width - 38, 6)
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => Close();
            Controls.Add(btnClose);

            // Avatar (top center)
            picAvatar = new PictureBox
            {
                Size = new Size(90, 90),
                Location = new Point((ClientSize.Width - 90) / 2, 5),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White
            };
            Controls.Add(picAvatar);
            picAvatar.Paint += (s, e) => DrawCircleBorder(e.Graphics, picAvatar.ClientRectangle, Color.LightGray, 2);
            picAvatar.Region = new Region(GetRoundedRect(picAvatar.ClientRectangle, picAvatar.Width / 2));

            // try load logo.png from exe folder
            try
            {
                var exe = AppDomain.CurrentDomain.BaseDirectory;
                var path = Path.Combine(exe, "logo.png");
                if (File.Exists(path))
                    picAvatar.Image = Image.FromFile(path);
                else
                    picAvatar.Image = DrawInitialsImage("TA", picAvatar.Size);
            }
            catch
            {
                picAvatar.Image = DrawInitialsImage("TA", picAvatar.Size);
            }

            // Заголовок
            var lblTitle = new Label
            {
                Text = "Авторизация",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(400, 40),
                Location = new Point((ClientSize.Width - 400) / 2, 50)
            };
            Controls.Add(lblTitle);

            // Label Login
            var lblLogin = new Label
            {
                Text = "Логин",
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Size = new Size(380, 20),
                Location = new Point((ClientSize.Width - 380) / 2, 120)
            };
            Controls.Add(lblLogin);

            // Username
            txtUser = new RoundedTextBox(10)
            {
                Size = new Size(380, 44),
                Location = new Point((ClientSize.Width - 380) / 2, 145),
                Icon = "👤",
                Placeholder = "Логин"
            };
            Controls.Add(txtUser);

            // Password
            var lblPass = new Label
            {
                Text = "Пароль",
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Size = new Size(380, 20),
                Location = new Point((ClientSize.Width - 380) / 2, 200)
            };
            Controls.Add(lblPass);

            txtPass = new RoundedTextBox(10)
            {
                Size = new Size(380, 44),
                Location = new Point((ClientSize.Width - 380) / 2, 225),
                Icon = "🔒",
                Placeholder = "Пароль",
                IsPassword = true
            };
            Controls.Add(txtPass);

            cbShow = new CheckBox
            {
                Text = "Показать пароль",
                AutoSize = true,
                Location = new Point((ClientSize.Width - 380) / 2, txtPass.Bottom + 8),
                ForeColor = Color.FromArgb(80, 80, 80),
                BackColor = Color.Transparent
            };
            cbShow.CheckedChanged += (_, __) => txtPass.UseSystemPasswordChar = !cbShow.Checked;
            Controls.Add(cbShow);

            lblError = new Label
            {
                ForeColor = Color.FromArgb(192, 57, 43),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(380, 26),
                Location = new Point((ClientSize.Width - 380) / 2, cbShow.Bottom + 8),
                Visible = false
            };
            Controls.Add(lblError);

            btnLogin = new GradientButton
            {
                Text = "Войти",
                Size = new Size(380, 45),
                Location = new Point((ClientSize.Width - 380) / 2, 300),
                Radius = 10
            };
            btnLogin.Click += async (s, e) => await TryLoginAsync();
            btnLogin.MouseEnter += (s, e) => AnimateButtonScale(1.02f);
            btnLogin.MouseLeave += (s, e) => AnimateButtonScale(1.0f);
            Controls.Add(btnLogin);

            btnRegister = new Button
            {
                Text = "Зарегистрироваться",
                BackColor = Color.FromArgb(41, 128, 185),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(380, 40),
                Location = new Point((ClientSize.Width - 380) / 2, 360)
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += (s, e) => MessageBox.Show("Откройте форму регистрации (реализуйте сами).", "Регистрация");
            Controls.Add(btnRegister);

            hoverTimer = new System.Windows.Forms.Timer { Interval = 12 };
            hoverTimer.Tick += HoverTimer_Tick;

            KeyPreview = true;
            KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) _ = TryLoginAsync(); };

            Font = new Font("Segoe UI", 9.75F);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            using var brush = new LinearGradientBrush(ClientRectangle, ColorTranslator.FromHtml("#1a2a6c"), ColorTranslator.FromHtml("#b21f1f"), 45f);
            e.Graphics.FillRectangle(brush, ClientRectangle);
        }

        private async Task TryLoginAsync()
        {
            lblError.Visible = false;
            btnLogin.Enabled = false;

            string user = txtUser.TextContent.Trim();
            string pass = txtPass.TextContent;

            await Task.Delay(250);
            bool success = (user == "admin" && pass == "admin");

            if (!success)
            {
                lblError.Text = "Неверный логин или пароль";
                lblError.Visible = true;
                btnLogin.Enabled = true;
                return;
            }

            await FadeOutAndOpenMainAsync();
        }

        private async Task FadeOutAndOpenMainAsync()
        {
            const int steps = 12;
            const int delay = 18;
            for (int i = 0; i < steps; i++)
            {
                await Task.Delay(delay);
                Opacity -= 1.0 / steps;
            }

            var main = new Form2();
            main.StartPosition = FormStartPosition.CenterScreen;
            main.Show();

            Close();
        }

        private void AnimateButtonScale(float target)
        {
            btnScale = target;
            if (!hoverTimer.Enabled) hoverTimer.Start();
        }

        private void HoverTimer_Tick(object? sender, EventArgs e)
        {
            const float speed = 0.08f;
            float cur = btnLogin.ScaleFactor;
            float diff = btnScale - cur;
            if (Math.Abs(diff) < 0.002f)
            {
                btnLogin.ScaleFactor = btnScale;
                hoverTimer.Stop();
                return;
            }
            btnLogin.ScaleFactor = cur + diff * speed;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            pnlCard.Location = new Point((ClientSize.Width - pnlCard.Width) / 2, (ClientSize.Height - pnlCard.Height) / 2);
            btnClose.Location = new Point(ClientSize.Width - 38, 6);
        }

        private void DrawCircleBorder(Graphics g, Rectangle rect, Color color, int width)
        {
            using var pen = new Pen(color, width);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(rect.Left + width / 2, rect.Top + width / 2, rect.Width - width, rect.Height - width);
            g.DrawEllipse(pen, r);
        }

        private GraphicsPath GetRoundedRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(r.Left, r.Top, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private Image DrawInitialsImage(string initials, Size size)
        {
            var bmp = new Bitmap(size.Width, size.Height);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            using var brush = new LinearGradientBrush(new Rectangle(0, 0, size.Width, size.Height), Color.FromArgb(52, 152, 219), Color.FromArgb(41, 128, 185), 45f);
            g.FillEllipse(brush, 0, 0, size.Width, size.Height);
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using var f = new Font("Segoe UI", 28F, FontStyle.Bold, GraphicsUnit.Pixel);
            g.DrawString(initials, f, Brushes.White, new RectangleF(0, 0, size.Width, size.Height), sf);
            return bmp;
        }
    }

    // Gradient button with custom paint and scale factor
    public class GradientButton : Button
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float ScaleFactor { get; set; } = 1.0f;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Radius { get; set; } = 8;
        private Color start = Color.FromArgb(52, 152, 219);
        private Color end = Color.FromArgb(41, 128, 185);

        public GradientButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            Height = 44;
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            pevent.Graphics.Clear(Parent?.BackColor ?? Color.White);

            int w = (int)(ClientSize.Width * ScaleFactor);
            int h = (int)(ClientSize.Height * ScaleFactor);
            int x = (ClientSize.Width - w) / 2;
            int y = (ClientSize.Height - h) / 2;
            var rect = new Rectangle(x, y, w, h);

            using var path = GetRoundedRect(rect, Radius);
            using var brush = new LinearGradientBrush(rect, start, end, 90f);
            pevent.Graphics.FillPath(brush, path);

            using var shadowBrush = new SolidBrush(Color.FromArgb(30, 0, 0, 0));
            var shadowRect = rect; shadowRect.Offset(0, 2);
            using var shadowPath = GetRoundedRect(shadowRect, Radius);
            pevent.Graphics.FillPath(shadowBrush, shadowPath);

            TextRenderer.DrawText(pevent.Graphics, Text, Font, rect, ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private GraphicsPath GetRoundedRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(r.Left, r.Top, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    // Panel with rounded corners
    public class RoundedPanel : Panel
    {
        private int _radius;
        public RoundedPanel(int radius)
        {
            _radius = radius;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = GetRoundedRect(ClientRectangle, _radius);
            Region = new Region(path);
        }

        private GraphicsPath GetRoundedRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(r.Left, r.Top, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    // Composite control: rounded textbox with an icon
    public class RoundedTextBox : UserControl
    {
        private readonly int _radius;
        private readonly Label lblIcon;
        private readonly TextBox tb;
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Icon { get => lblIcon.Text; set => lblIcon.Text = value; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Placeholder { get; set; } = string.Empty;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsPassword { get => tb.UseSystemPasswordChar; set { tb.UseSystemPasswordChar = value; } }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool UseSystemPasswordChar { get => tb.UseSystemPasswordChar; set => tb.UseSystemPasswordChar = value; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string TextContent { get => tb.Text; set => tb.Text = value; }

        public RoundedTextBox(int radius)
        {
            _radius = radius;
            Width = 300;
            Height = 40;
            BackColor = Color.White;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);

            lblIcon = new Label
            {
                Text = "👤",
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(40, 40),
                Location = new Point(6, 0),
                Font = new Font("Segoe UI", 12F)
            };
            Controls.Add(lblIcon);

            tb = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Location = new Point(lblIcon.Right + 6, 10),
                Width = Width - lblIcon.Width - 26,
                Font = new Font("Segoe UI", 10F),
            };
            tb.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
            tb.TextChanged += (s, e) => Invalidate();
            tb.GotFocus += (s, e) => Invalidate();
            tb.LostFocus += (s, e) => Invalidate();
            Controls.Add(tb);

            Resize += (s, e) =>
            {
                tb.Width = Width - lblIcon.Width - 26;
                lblIcon.Location = new Point(6, (Height - lblIcon.Height) / 2);
                tb.Location = new Point(lblIcon.Right + 6, (Height - tb.Height) / 2);
            };
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = ClientRectangle;
            rect.Inflate(-1, -1);
            using var path = GetRoundedRect(rect, _radius);
            using var brush = new SolidBrush(Color.White);
            e.Graphics.FillPath(brush, path);
            using var pen = new Pen(Color.FromArgb(220, 220, 220));
            e.Graphics.DrawPath(pen, path);

            if (string.IsNullOrEmpty(tb.Text) && !tb.Focused && !string.IsNullOrEmpty(Placeholder))
            {
                using var placeholderBrush = new SolidBrush(Color.FromArgb(160, 160, 160));
                var p = new PointF(tb.Location.X + 2, tb.Location.Y + 1);
                e.Graphics.DrawString(Placeholder, tb.Font, placeholderBrush, p);
            }
        }

        private GraphicsPath GetRoundedRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(r.Left, r.Top, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
