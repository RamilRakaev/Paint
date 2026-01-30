namespace Paint
{
    public partial class PaintForm : Form
    {
        private bool _painting = false;
        private Point _lastPoint;
        private Bitmap _canvas;
        private MenuStrip _menuStrip;

        public PaintForm()
        {
            InitializeComponent();
            this.Text = "Simple Paint";
            this.Width = 800;
            this.Height = 600;
            _canvas = new Bitmap(this.ClientSize.Width, this.ClientSize.Height);
            this.DoubleBuffered = true;
            this.BackColor = Color.White;

            this.MouseDown += PaintForm_MouseDown;
            this.MouseUp += PaintForm_MouseUp;
            this.MouseMove += PaintForm_MouseMove;
            this.Paint += PaintForm_Paint;
            this.Resize += PaintForm_Resize;

            _menuStrip = new MenuStrip();
            var fileMenu = new ToolStripMenuItem("Файл");
            var saveItem = new ToolStripMenuItem("Сохранить");
            saveItem.Click += (s, e) =>
            {
                using (var sfd = new SaveFileDialog())
                {
                    sfd.Filter = "PNG Image|*.png";
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        _canvas.Save(sfd.FileName, System.Drawing.Imaging.ImageFormat.Jpeg);
                    }
                }
            };
            fileMenu.DropDownItems.Add(saveItem);
            _menuStrip.Items.Add(fileMenu);
            this.MainMenuStrip = _menuStrip;
            this.Controls.Add(_menuStrip);
        }

        private void PaintForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _painting = true;
                _lastPoint = e.Location;
            }
        }

        private void PaintForm_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _painting = false;
            }
        }

        private void PaintForm_MouseMove(object sender, MouseEventArgs e)
        {
            if (_painting)
            {
                using (var g = Graphics.FromImage(_canvas))
                {
                    g.DrawLine(Pens.Black, _lastPoint, e.Location);
                }
                _lastPoint = e.Location;
                this.Invalidate();
            }
        }

        private void PaintForm_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawImage(_canvas, Point.Empty);
        }

        private void PaintForm_Resize(object sender, EventArgs e)
        {
            if (this.ClientSize.Width > 0 && this.ClientSize.Height > 0)
            {
                var newCanvas = new Bitmap(this.ClientSize.Width, this.ClientSize.Height);
                using (var g = Graphics.FromImage(newCanvas))
                {
                    g.Clear(Color.White);
                    g.DrawImage(_canvas, Point.Empty);
                }
                _canvas = newCanvas;
            }
        }
    }
}
