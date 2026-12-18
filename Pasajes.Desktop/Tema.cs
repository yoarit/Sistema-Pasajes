using System.Drawing;
namespace Pasajes.Desktop;

internal static class Tema
{
    public static readonly Color Fondo = Color.FromArgb(22, 24, 30);
    public static readonly Color Cabecera = Color.FromArgb(14, 16, 20);
    public static readonly Color Panel = Color.FromArgb(35, 38, 47);
    public static readonly Color Grilla = Color.FromArgb(26, 28, 35);
    public static readonly Color GrillaAlterna = Color.FromArgb(33, 36, 45);
    public static readonly Color Borde = Color.FromArgb(50, 55, 67);
    public static readonly Color Texto = Color.FromArgb(163, 171, 192);
    public static readonly Color TextoSuave = Color.FromArgb(118, 126, 146);
    public static readonly Color Blanquish = Color.FromArgb(184, 191, 206);
    public static readonly Color Acento = Color.FromArgb(59, 120, 224);
    public static readonly Color AcentoClaro = Color.FromArgb(82, 143, 245);
    public static readonly Color AcentoOscuro = Color.FromArgb(46, 95, 184);
    public static readonly Color Peligro = Color.FromArgb(166, 71, 67);
    public static readonly Color PeligroClaro = Color.FromArgb(190, 90, 86);
    public static readonly Color PeligroOscuro = Color.FromArgb(137, 57, 54);

    public static Font Fuente(float tam = 9.5f, FontStyle estilo = FontStyle.Regular) => new("Segoe UI", tam, estilo);

    public static void AplicarFormulario(Form f)
    {
        f.BackColor = Fondo;
        f.ForeColor = Texto;
        f.Font = Fuente();
    }

    public static Label Etiqueta(string texto) => new()
    {
        Text = texto,
        AutoSize = true,
        ForeColor = TextoSuave,
        Font = Fuente(9),
        Margin = new Padding(6, 10, 4, 0)
    };

    public static Label Titulo(string texto) => new()
    {
        Text = texto,
        AutoSize = true,
        ForeColor = Blanquish,
        Font = Fuente(15, FontStyle.Bold)
    };

    static Button Base(string texto, Color fondo, Color hover, Color down) => new()
    {
        Text = texto,
        AutoSize = true,
        Height = 34,
        FlatStyle = FlatStyle.Flat,
        BackColor = fondo,
        ForeColor = Blanquish,
        Font = Fuente(),
        Cursor = Cursors.Hand,
        Padding = new Padding(12, 0, 12, 0),
        Margin = new Padding(4),
        FlatAppearance =
        {
            BorderSize = 0,
            MouseOverBackColor = hover,
            MouseDownBackColor = down
        }
    };

    public static Button Boton(string texto) => Base(texto, Acento, AcentoClaro, AcentoOscuro);

    public static Button BotonPeligro(string texto) => Base(texto, Peligro, PeligroClaro, PeligroOscuro);

    public static void CampoTexto(Control c)
    {
        c.BackColor = Panel;
        c.ForeColor = Texto;
        c.Font = Fuente();
        if (c is TextBox t)
        {
            t.BorderStyle = BorderStyle.FixedSingle;
            t.Height = 30;
        }
        else if (c is ComboBox cb)
        {
            cb.FlatStyle = FlatStyle.Flat;
            cb.Height = 30;
        }
        else if (c is NumericUpDown nud)
        {
            nud.BorderStyle = BorderStyle.FixedSingle;
        }
        else if (c is DateTimePicker dtp)
        {
            dtp.CalendarForeColor = Texto;
            dtp.CalendarMonthBackground = Panel;
            dtp.CalendarTitleForeColor = Blanquish;
            dtp.CalendarTitleBackColor = Cabecera;
            dtp.CalendarTrailingForeColor = TextoSuave;
        }
        else if (c is CheckBox chk)
        {
            chk.ForeColor = TextoSuave;
        }
    }

    public static DataGridView NuevaGrilla() => new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        BackgroundColor = Grilla,
        BorderStyle = BorderStyle.None,
        GridColor = Borde,
        RowHeadersVisible = false,
        EnableHeadersVisualStyles = false,
        Font = Fuente(),
        CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
        ColumnHeadersHeight = 36,
        RowTemplate = { Height = 32 },
        DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Grilla,
            ForeColor = Texto,
            SelectionBackColor = Acento,
            SelectionForeColor = Blanquish,
            Padding = new Padding(6, 0, 6, 0)
        },
        AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = GrillaAlterna,
            ForeColor = Texto,
            SelectionBackColor = AcentoClaro,
            SelectionForeColor = Blanquish
        },
        ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Cabecera,
            ForeColor = TextoSuave,
            Font = Fuente(9f, FontStyle.Bold),
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            Padding = new Padding(6, 0, 6, 0)
        }
    };

    public static FlowLayoutPanel Barra(int alto = 118) => new()
    {
        Dock = DockStyle.Top,
        Height = alto,
        AutoScroll = true,
        Padding = new Padding(10, 6, 10, 6),
        BackColor = Cabecera,
        WrapContents = true
    };

    public static Label Estado(string texto) => new()
    {
        Dock = DockStyle.Bottom,
        Height = 34,
        Text = texto,
        BackColor = Cabecera,
        ForeColor = TextoSuave,
        Font = Fuente(9),
        Padding = new Padding(14, 9, 0, 0)
    };

    public static void EstilarPestana(TabPage p)
    {
        p.BackColor = Fondo;
        p.ForeColor = Texto;
        p.Padding = new Padding(10);
        p.Font = Fuente();
    }

    public static void EstilarTabControl(TabControl t)
    {
        t.BackColor = Cabecera;
        t.ForeColor = Texto;
        t.Font = Fuente();
        t.Padding = new Point(16, 7);
        t.DrawMode = TabDrawMode.OwnerDrawFixed;
        t.ItemSize = new Size(120, 32);
        t.DrawItem += (_, e) =>
        {
            var seleccionada = e.Index == t.SelectedIndex;
            var rect = e.Bounds;
            using var fondo = new SolidBrush(seleccionada ? Fondo : Cabecera);
            e.Graphics.FillRectangle(fondo, rect);
            if (seleccionada)
            {
                using var marca = new SolidBrush(Acento);
                e.Graphics.FillRectangle(marca, rect.X, rect.Bottom - 3, rect.Width, 3);
            }
            using var texto = new SolidBrush(seleccionada ? Blanquish : TextoSuave);
            var fuente = Fuente(9.5f, seleccionada ? FontStyle.Bold : FontStyle.Regular);
            var tam = e.Graphics.MeasureString(t.TabPages[e.Index].Text, fuente);
            e.Graphics.DrawString(t.TabPages[e.Index].Text, fuente, texto,
                rect.X + (rect.Width - tam.Width) / 2, rect.Y + (rect.Height - tam.Height) / 2);
        };
    }
}
