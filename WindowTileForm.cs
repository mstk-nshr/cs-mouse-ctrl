using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

/// <summary>
/// タイルレイアウト選択 UI。
/// 12 種類のレイアウトをサムネイルで並べて表示し、マウスクリックまたは
/// キー（1〜9, 0, A, B）で選択する。Rect 外クリック・その他のキーでキャンセルする。
/// </summary>
sealed class WindowTileForm : Form
{
    // -----------------------------------------------------------------------
    // Win32 API
    // -----------------------------------------------------------------------

    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

    [DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter,
        int X, int Y, int cx, int cy, uint uFlags);

    [DllImport("user32.dll")]
    private static extern bool GetCursorPos(out Point lpPoint);

    private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
    private const uint SWP_NOACTIVATE = 0x0010;
    private const uint SWP_SHOWWINDOW = 0x0040;
    private const int GWL_EXSTYLE = -20;
    private const int WS_EX_TOPMOST = 0x00000008;
    private const int WS_EX_TOOLWINDOW = 0x00000080;
    private const int WS_EX_NOACTIVATE = 0x08000000;

    // -----------------------------------------------------------------------
    // レイアウト定義
    // -----------------------------------------------------------------------

    /// <summary>レイアウト 1 つ分の定義。Slots は作業領域に対する割合 (x, y, w, h)。</summary>
    public sealed record TileLayout(string Name, RectangleF[] Slots);

    /// <summary>選択可能なレイアウト一覧（キー 1〜9, 0, A, B に対応）。</summary>
    public static readonly TileLayout[] Layouts =
    {
        new("上下2分割", new[]
        {
            new RectangleF(0, 0,    1, 0.5f),
            new RectangleF(0, 0.5f, 1, 0.5f),
        }),
        new("左右2分割", new[]
        {
            new RectangleF(0,    0, 0.5f, 1),
            new RectangleF(0.5f, 0, 0.5f, 1),
        }),
        new("縦3分割", new[]
        {
            new RectangleF(0,         0, 1f / 3, 1),
            new RectangleF(1f / 3,    0, 1f / 3, 1),
            new RectangleF(2f / 3,    0, 1f / 3, 1),
        }),
        new("横3分割", new[]
        {
            new RectangleF(0, 0,         1, 1f / 3),
            new RectangleF(0, 1f / 3,    1, 1f / 3),
            new RectangleF(0, 2f / 3,    1, 1f / 3),
        }),
        new("左半分+右上下", new[]
        {
            new RectangleF(0,    0,    0.5f, 1),
            new RectangleF(0.5f, 0,    0.5f, 0.5f),
            new RectangleF(0.5f, 0.5f, 0.5f, 0.5f),
        }),
        new("右半分+左上下", new[]
        {
            new RectangleF(0.5f, 0,    0.5f, 1),
            new RectangleF(0,    0,    0.5f, 0.5f),
            new RectangleF(0,    0.5f, 0.5f, 0.5f),
        }),
        new("4分割", new[]
        {
            new RectangleF(0,    0,    0.5f, 0.5f),
            new RectangleF(0.5f, 0,    0.5f, 0.5f),
            new RectangleF(0,    0.5f, 0.5f, 0.5f),
            new RectangleF(0.5f, 0.5f, 0.5f, 0.5f),
        }),
        new("縦3・左上下", new[]
        {
            new RectangleF(0,      0,    1f / 3, 0.5f),
            new RectangleF(0,      0.5f, 1f / 3, 0.5f),
            new RectangleF(1f / 3, 0,    1f / 3, 1),
            new RectangleF(2f / 3, 0,    1f / 3, 1),
        }),
        new("縦3・中上下", new[]
        {
            new RectangleF(0,      0,    1f / 3, 1),
            new RectangleF(1f / 3, 0,    1f / 3, 0.5f),
            new RectangleF(1f / 3, 0.5f, 1f / 3, 0.5f),
            new RectangleF(2f / 3, 0,    1f / 3, 1),
        }),
        new("縦3・右上下", new[]
        {
            new RectangleF(0,      0,    1f / 3, 1),
            new RectangleF(1f / 3, 0,    1f / 3, 1),
            new RectangleF(2f / 3, 0,    1f / 3, 0.5f),
            new RectangleF(2f / 3, 0.5f, 1f / 3, 0.5f),
        }),
        new("上2・下3", new[]
        {
            new RectangleF(0,      0,    0.5f,   0.5f),
            new RectangleF(0.5f,   0,    0.5f,   0.5f),
            new RectangleF(0,      0.5f, 1f / 3, 0.5f),
            new RectangleF(1f / 3, 0.5f, 1f / 3, 0.5f),
            new RectangleF(2f / 3, 0.5f, 1f / 3, 0.5f),
        }),
        new("上3・下2", new[]
        {
            new RectangleF(0,      0,    1f / 3, 0.5f),
            new RectangleF(1f / 3, 0,    1f / 3, 0.5f),
            new RectangleF(2f / 3, 0,    1f / 3, 0.5f),
            new RectangleF(0,      0.5f, 0.5f,   0.5f),
            new RectangleF(0.5f,   0.5f, 0.5f,   0.5f),
        }),
    };

    // -----------------------------------------------------------------------
    // 描画定数
    // -----------------------------------------------------------------------

    private const int Columns   = 4;
    private const int ThumbW    = 96;
    private const int ThumbH    = 60;
    private const int Gap       = 18;
    private const int PadX      = 16;
    private const int PadBottom = 14;
    private const int TitleH    = 36;
    private const int LabelH    = 20;
    private const int PreviewGap = 2;

    // -----------------------------------------------------------------------
    // フィールド
    // -----------------------------------------------------------------------

    private readonly Action<int> _onSelected;
    private readonly Action _onCancelled;
    private readonly Rectangle[] _thumbRects;
    private readonly Font _titleFont;
    private readonly Font _labelFont;
    private readonly Font _keyFont;
    private readonly Color _accentColor;
    private readonly System.Windows.Forms.Timer _hoverTimer;
    private int _hoverLayout = -1;

    protected override bool ShowWithoutActivation => true;

    public WindowTileForm(Action<int> onSelected, Action onCancelled)
    {
        _onSelected  = onSelected;
        _onCancelled = onCancelled;

        _accentColor = GetAccentColor();
        _titleFont   = new Font("Segoe UI", 9f, FontStyle.Regular, GraphicsUnit.Point);
        _labelFont   = new Font("Segoe UI", 8.5f, FontStyle.Regular, GraphicsUnit.Point);
        _keyFont     = new Font("Segoe UI", 8f, FontStyle.Bold, GraphicsUnit.Point);

        FormBorderStyle = FormBorderStyle.None;
        TopMost         = true;
        ShowInTaskbar   = false;
        StartPosition   = FormStartPosition.Manual;
        BackColor       = Color.FromArgb(30, 30, 30);
        DoubleBuffered  = true;

        int rows = (Layouts.Length + Columns - 1) / Columns;
        _thumbRects = new Rectangle[Layouts.Length];
        int top = TitleH + LabelH;
        for (int i = 0; i < Layouts.Length; i++)
        {
            int c = i % Columns, r = i / Columns;
            _thumbRects[i] = new Rectangle(
                PadX + c * (ThumbW + Gap),
                top + r * (ThumbH + LabelH + Gap),
                ThumbW, ThumbH);
        }
        ClientSize = new Size(
            PadX * 2 + Columns * ThumbW + (Columns - 1) * Gap,
            top + rows * ThumbH + (rows - 1) * (LabelH + Gap) + PadBottom);

        UpdatePosition();

        _hoverTimer = new System.Windows.Forms.Timer { Interval = 16 };
        _hoverTimer.Tick += HoverTimer_Tick;
        _hoverTimer.Start();

        MouseClick += OnMouseClick;
        Deactivate += (_, _) => _onCancelled();
    }

    // -----------------------------------------------------------------------
    // 位置・スタイル
    // -----------------------------------------------------------------------

    private void UpdatePosition()
    {
        GetCursorPos(out Point cur);
        Rectangle wa = Screen.FromPoint(cur).WorkingArea;
        int x = Math.Clamp(cur.X - Width / 2, wa.Left, Math.Max(wa.Left, wa.Right - Width));
        int y = Math.Clamp(cur.Y - Height / 2, wa.Top, Math.Max(wa.Top, wa.Bottom - Height));
        Location = new Point(x, y);
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        int exStyle = GetWindowLong(Handle, GWL_EXSTYLE);
        exStyle |= WS_EX_TOPMOST | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE;
        SetWindowLong(Handle, GWL_EXSTYLE, exStyle);
        SetWindowPos(Handle, HWND_TOPMOST, Left, Top, Width, Height, SWP_NOACTIVATE | SWP_SHOWWINDOW);
    }

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ExStyle |= WS_EX_TOPMOST | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE;
            return cp;
        }
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        SetWindowPos(Handle, HWND_TOPMOST, Left, Top, Width, Height, SWP_NOACTIVATE | SWP_SHOWWINDOW);
    }

    // -----------------------------------------------------------------------
    // 描画
    // -----------------------------------------------------------------------

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        using var sf = new StringFormat
        {
            Alignment     = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
        };
        using var white      = new SolidBrush(Color.White);
        using var labelBrush = new SolidBrush(Color.FromArgb(180, 180, 180));
        using var bgBrush    = new SolidBrush(Color.FromArgb(45, 45, 45));
        using var normal     = new SolidBrush(Color.FromArgb(80, 80, 80));
        using var dim        = new SolidBrush(Color.FromArgb(55, 55, 55));
        using var hoverBrush = new SolidBrush(_accentColor);
        using var border     = new Pen(Color.FromArgb(110, 110, 110), 1f);
        using var hoverPen   = new Pen(Color.White, 1f);

        g.DrawString($"Window Tile  (click / 1-9, 0, A-B / {AppConfig.TileKey}: 自動)", _titleFont, white,
            new Rectangle(0, 0, Width, TitleH), sf);

        for (int i = 0; i < Layouts.Length; i++)
        {
            Rectangle tr = _thumbRects[i];
            bool layoutHovered = _hoverLayout == i;

            g.DrawString($"{GetKeyLabel(i)}: {Layouts[i].Name}", _labelFont, labelBrush,
                new Rectangle(tr.Left - Gap / 2, tr.Top - LabelH, tr.Width + Gap, LabelH), sf);

            g.FillRectangle(bgBrush, tr);

            for (int s = 0; s < Layouts[i].Slots.Length; s++)
            {
                RectangleF f = Layouts[i].Slots[s];
                int x1 = tr.Left + (int)Math.Round(f.Left * tr.Width);
                int y1 = tr.Top  + (int)Math.Round(f.Top * tr.Height);
                int x2 = tr.Left + (int)Math.Round(f.Right * tr.Width);
                int y2 = tr.Top  + (int)Math.Round(f.Bottom * tr.Height);
                var cell = Rectangle.FromLTRB(
                    x1 + PreviewGap, y1 + PreviewGap, x2 - PreviewGap, y2 - PreviewGap);

                // レイアウト全体で 1 つのボタン: ホバー時は全スロットを同時に強調
                g.FillRectangle(layoutHovered ? hoverBrush : normal, cell);
                g.DrawRectangle(layoutHovered ? hoverPen : border, cell);
            }
        }

        using var outer = new Pen(Color.FromArgb(80, 80, 80), 1);
        g.DrawRectangle(outer, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
    }

    // -----------------------------------------------------------------------
    // ホバー・クリック
    // -----------------------------------------------------------------------

    private void HoverTimer_Tick(object? sender, EventArgs e)
    {
        if (!IsHandleCreated || IsDisposed) return;
        GetCursorPos(out Point sp);
        HitTest(PointToClient(sp), out int layout);
        if (layout != _hoverLayout)
        {
            _hoverLayout = layout;
            Invalidate();
        }
    }

    private void HitTest(Point pt, out int layout)
    {
        layout = -1;
        for (int i = 0; i < _thumbRects.Length; i++)
        {
            if (_thumbRects[i].Contains(pt)) { layout = i; return; }
        }
    }

    private void OnMouseClick(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) { _onCancelled(); return; }
        HitTest(e.Location, out int layout);
        if (layout < 0) { _onCancelled(); return; }
        _onSelected(layout);
    }

    // -----------------------------------------------------------------------
    // キー選択（フックから呼ばれる）
    // -----------------------------------------------------------------------

    private static string GetKeyLabel(int index) => index switch
    {
        >= 0 and <= 8 => (index + 1).ToString(),
        9 => "0",
        _ => ((char)('A' + (index - 10))).ToString(),
    };

    /// <summary>キー 1〜9, 0（メイン・テンキー）および A〜B に対応するレイアウトを選択する。対応外なら false。</summary>
    public bool TrySelectByKey(Keys key)
    {
        int idx = key switch
        {
            >= Keys.D1 and <= Keys.D9 => key - Keys.D1,
            >= Keys.NumPad1 and <= Keys.NumPad9 => key - Keys.NumPad1,
            Keys.D0 or Keys.NumPad0 => 9,
            >= Keys.A and <= Keys.Z => 10 + (key - Keys.A),
            _ => -1,
        };
        if (idx < 0 || idx >= Layouts.Length) return false;
        _onSelected(idx);
        return true;
    }

    // -----------------------------------------------------------------------

    private static Color GetAccentColor()
    {
        try
        {
            using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\DWM");
            if (key?.GetValue("AccentColor") is int abgr)
                return Color.FromArgb(255, (byte)(abgr & 0xFF), (byte)((abgr >> 8) & 0xFF), (byte)((abgr >> 16) & 0xFF));
        }
        catch { }
        return Color.FromArgb(0, 120, 215);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _hoverTimer.Stop();
            _hoverTimer.Dispose();
            _titleFont.Dispose();
            _labelFont.Dispose();
            _keyFont.Dispose();
        }
        base.Dispose(disposing);
    }
}
