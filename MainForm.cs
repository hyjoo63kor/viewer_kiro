using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Markdig;
using Microsoft.Web.WebView2.WinForms;

namespace ViewerKiro;

public partial class MainForm : Form
{
    private static readonly string AppTitle = "Png/Svg/Pdf/Markdown Viewer ver.0.2.0";
    private static readonly string[] SupportedExtensions =
        { ".png", ".jpg", ".jpeg", ".svg", ".bmp", ".gif", ".pdf", ".md", ".markdown" };

    private float _zoomFactor = 1.0f;
    private Image? _currentImage;
    private string? _currentFilePath;
    private bool _isPanning;
    private Point _panStart;
    private PointF _panOffset = PointF.Empty;

    public MainForm()
    {
        InitializeComponent();

        // Icon
        var iconPath = Path.Combine(AppContext.BaseDirectory, "assets", "icon.ico");
        if (File.Exists(iconPath))
            Icon = new Icon(iconPath);

        // Enable double buffering on the image panel to prevent flicker
        _imagePanel.GetType().GetProperty("DoubleBuffered",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .SetValue(_imagePanel, true);

        // Wire up events
        _btnLoad.Click += (_, _) => OpenFileDialog();
        _btnZoomOut.Click += (_, _) => ZoomOut();
        _btnZoomIn.Click += (_, _) => ZoomIn();
        _btnReset.Click += (_, _) => ResetZoom();
        _btnLeft.Click += (_, _) => Pan(-50, 0);
        _btnUp.Click += (_, _) => Pan(0, -50);
        _btnDown.Click += (_, _) => Pan(0, 50);
        _btnRight.Click += (_, _) => Pan(50, 0);

        _pictureBox.Paint += OnPictureBoxPaint;
        _pictureBox.MouseDown += OnImageMouseDown;
        _pictureBox.MouseMove += OnImageMouseMove;
        _pictureBox.MouseUp += OnImageMouseUp;
        _pictureBox.MouseEnter += (_, _) => { if (_imagePanel.Visible) _pictureBox.Focus(); };

        DragEnter += OnDragEnter;
        DragDrop += OnDragDrop;
        MouseWheel += OnImageMouseWheel;
        KeyDown += OnKeyDown;

        InitializeWebView();
    }

    private async void InitializeWebView()
    {
        try
        {
            await _webView.EnsureCoreWebView2Async();

            // Allow drops on WebView2 but intercept navigation to load files
            // in our app instead of letting WebView2 handle them.
            _webView.AllowExternalDrop = true;

            _webView.CoreWebView2.NavigationStarting += (_, args) =>
            {
                if (args.Uri.StartsWith("file://", StringComparison.OrdinalIgnoreCase))
                {
                    var uri = new Uri(args.Uri);
                    var droppedPath = uri.LocalPath;

                    if (_currentFilePath == null ||
                        !string.Equals(droppedPath, _currentFilePath, StringComparison.OrdinalIgnoreCase))
                    {
                        var ext = Path.GetExtension(droppedPath).ToLowerInvariant();
                        if (Array.IndexOf(SupportedExtensions, ext) >= 0)
                        {
                            args.Cancel = true;
                            BeginInvoke(() => LoadFile(droppedPath));
                        }
                    }
                }
            };

            _webView.CoreWebView2.NewWindowRequested += (_, args) =>
            {
                if (args.Uri.StartsWith("file://", StringComparison.OrdinalIgnoreCase))
                {
                    var uri = new Uri(args.Uri);
                    var droppedPath = uri.LocalPath;
                    var ext = Path.GetExtension(droppedPath).ToLowerInvariant();
                    if (Array.IndexOf(SupportedExtensions, ext) >= 0)
                    {
                        args.Handled = true;
                        BeginInvoke(() => LoadFile(droppedPath));
                    }
                }
            };
        }
        catch (Exception ex)
        {
            _statusLabel.Text = $"WebView2 init failed: {ex.Message}";
        }
    }

    private void UpdateZoomLabel()
    {
        _lblZoom.Text = $"{(int)(_zoomFactor * 100)}%";
    }

    private void OpenFileDialog()
    {
        using var dlg = new OpenFileDialog
        {
            Title = "Open File",
            Filter = "Supported Files|*.png;*.jpg;*.jpeg;*.svg;*.bmp;*.gif;*.pdf;*.md;*.markdown|" +
                     "Images|*.png;*.jpg;*.jpeg;*.svg;*.bmp;*.gif|" +
                     "PDF|*.pdf|" +
                     "Markdown|*.md;*.markdown|" +
                     "All Files|*.*",
        };

        if (dlg.ShowDialog() == DialogResult.OK)
            LoadFile(dlg.FileName);
    }

    public void LoadFile(string filePath)
    {
        var ext = Path.GetExtension(filePath).ToLowerInvariant();

        if (Array.IndexOf(SupportedExtensions, ext) < 0)
        {
            var msg = $"'{ext}' is not a supported format. Supported: {string.Join(", ", SupportedExtensions)}";
            MessageBox.Show(msg, "Unsupported Format", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _statusLabel.Text = $"Error: {msg}";
            return;
        }

        _currentFilePath = filePath;

        if (ext is ".pdf")
        {
            ShowWebView();
            _webView.ZoomFactor = 1.0;
            _zoomFactor = 1.0f;
            UpdateZoomLabel();
            _webView.CoreWebView2?.Navigate(new Uri(filePath).AbsoluteUri);
        }
        else if (ext is ".svg")
        {
            ShowWebView();
            _webView.ZoomFactor = 1.0;
            _zoomFactor = 1.0f;
            UpdateZoomLabel();
            LoadSvg(filePath);
        }
        else if (ext is ".md" or ".markdown")
        {
            ShowWebView();
            _webView.ZoomFactor = 1.0;
            _zoomFactor = 1.0f;
            UpdateZoomLabel();
            LoadMarkdown(filePath);
        }
        else
        {
            ShowImageView();
            LoadImage(filePath);
        }

        Text = $"{AppTitle} - {Path.GetFileName(filePath)}";
        _statusLabel.Text = $"Loaded: {filePath}";
    }

    private void LoadImage(string filePath)
    {
        _currentImage?.Dispose();
        _currentImage = Image.FromFile(filePath);
        _zoomFactor = 1.0f;
        _panOffset = PointF.Empty;
        ApplyZoom();
    }

    private void LoadSvg(string filePath)
    {
        var svgContent = File.ReadAllText(filePath);
        var fullHtml = $@"<!DOCTYPE html>
<html><head><meta charset=""utf-8"">
<style>
html, body {{ margin: 0; padding: 0; width: 100%; height: 100%; overflow: hidden;
             background: #2d2d30; }}
#container {{ width: 100%; height: 100%; display: flex; align-items: center;
             justify-content: center; overflow: hidden; }}
#svgWrap {{ transform-origin: center center; }}
</style></head><body>
<div id=""container"">
  <div id=""svgWrap"">{svgContent}</div>
</div>
<script>
let scale = 1, panX = 0, panY = 0, isPanning = false, startX, startY;
const wrap = document.getElementById('svgWrap');
function applyTransform() {{
  wrap.style.transform = `translate(${{panX}}px, ${{panY}}px) scale(${{scale}})`;
}}
function zoomIn() {{ scale *= 1.2; applyTransform(); return scale; }}
function zoomOut() {{ scale /= 1.2; applyTransform(); return scale; }}
function resetZoom() {{ scale = 1; panX = 0; panY = 0; applyTransform(); return scale; }}
function panBy(dx, dy) {{ panX += dx; panY += dy; applyTransform(); }}
function getScale() {{ return scale; }}

document.addEventListener('wheel', function(e) {{
  e.preventDefault();
  if (e.deltaY < 0) scale *= 1.1; else scale /= 1.1;
  applyTransform();
}}, {{ passive: false }});

document.addEventListener('mousedown', function(e) {{
  if (e.button === 0) {{ isPanning = true; startX = e.clientX - panX; startY = e.clientY - panY; }}
}});
document.addEventListener('mousemove', function(e) {{
  if (isPanning) {{ panX = e.clientX - startX; panY = e.clientY - startY; applyTransform(); }}
}});
document.addEventListener('mouseup', function(e) {{
  if (e.button === 0) isPanning = false;
}});
</script>
</body></html>";

        _webView.CoreWebView2?.NavigateToString(fullHtml);
    }

    private void LoadMarkdown(string filePath)
    {
        var mdText = File.ReadAllText(filePath);
        var pipeline = new MarkdownPipelineBuilder()
            .UseAdvancedExtensions()
            .Build();
        var htmlBody = Markdown.ToHtml(mdText, pipeline);

        var fullHtml = $@"<!DOCTYPE html>
<html><head><meta charset=""utf-8"">
<style>
body {{ font-family: -apple-system, 'Segoe UI', Helvetica, Arial, sans-serif;
       font-size: 15px; line-height: 1.6; color: #24292e;
       padding: 20px 32px; max-width: 900px; margin: 0 auto; }}
h1, h2 {{ border-bottom: 1px solid #eaecef; padding-bottom: 0.3em; }}
code {{ background: #f6f8fa; border-radius: 3px; padding: 0.2em 0.4em;
        font-family: Consolas, monospace; font-size: 85%; }}
pre {{ background: #f6f8fa; border-radius: 6px; padding: 16px; overflow: auto; }}
pre code {{ background: transparent; padding: 0; }}
blockquote {{ border-left: 4px solid #dfe2e5; color: #6a737d; padding: 0 16px; margin: 0; }}
table {{ border-collapse: collapse; width: 100%; }}
th, td {{ border: 1px solid #dfe2e5; padding: 6px 13px; }}
th {{ background: #f6f8fa; }}
a {{ color: #0366d6; }}
</style></head><body>{htmlBody}</body></html>";

        _webView.CoreWebView2?.NavigateToString(fullHtml);
    }

    private void ShowImageView()
    {
        _imagePanel.Visible = true;
        _imagePanel.BringToFront();
        _webView.Visible = false;
    }

    private void ShowWebView()
    {
        _webView.Visible = true;
        _webView.BringToFront();
        _imagePanel.Visible = false;
    }

    private void ApplyZoom()
    {
        if (_currentImage == null) return;
        _pictureBox.Image = null;
        _pictureBox.Invalidate();
        UpdateZoomLabel();
    }

    private void OnPictureBoxPaint(object? sender, PaintEventArgs e)
    {
        if (_currentImage == null) return;

        var g = e.Graphics;
        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

        var imgW = _currentImage.Width * _zoomFactor;
        var imgH = _currentImage.Height * _zoomFactor;

        var x = (_pictureBox.Width - imgW) / 2f + _panOffset.X;
        var y = (_pictureBox.Height - imgH) / 2f + _panOffset.Y;

        g.DrawImage(_currentImage, x, y, imgW, imgH);
    }

    private bool IsSvgLoaded => _webView.Visible && _currentFilePath != null &&
        Path.GetExtension(_currentFilePath).Equals(".svg", StringComparison.OrdinalIgnoreCase);

    private void ZoomIn()
    {
        if (IsSvgLoaded)
        {
            _webView.CoreWebView2?.ExecuteScriptAsync("zoomIn()");
            _zoomFactor *= 1.2f;
        }
        else if (_webView.Visible && _webView.CoreWebView2 != null)
        {
            _webView.ZoomFactor *= 1.2;
            _zoomFactor = (float)_webView.ZoomFactor;
        }
        else
        {
            _zoomFactor *= 1.2f;
            ApplyZoom();
        }
        UpdateZoomLabel();
    }

    private void ZoomOut()
    {
        if (IsSvgLoaded)
        {
            _webView.CoreWebView2?.ExecuteScriptAsync("zoomOut()");
            _zoomFactor /= 1.2f;
        }
        else if (_webView.Visible && _webView.CoreWebView2 != null)
        {
            _webView.ZoomFactor /= 1.2;
            _zoomFactor = (float)_webView.ZoomFactor;
        }
        else
        {
            _zoomFactor /= 1.2f;
            ApplyZoom();
        }
        UpdateZoomLabel();
    }

    private void ResetZoom()
    {
        if (IsSvgLoaded)
        {
            _webView.CoreWebView2?.ExecuteScriptAsync("resetZoom()");
        }
        else if (_webView.Visible && _webView.CoreWebView2 != null)
        {
            _webView.ZoomFactor = 1.0;
        }
        _zoomFactor = 1.0f;
        _panOffset = PointF.Empty;
        ApplyZoom();
        UpdateZoomLabel();
    }

    private void Pan(int dx, int dy)
    {
        if (IsSvgLoaded)
        {
            _webView.CoreWebView2?.ExecuteScriptAsync($"panBy({-dx}, {-dy})");
        }
        else if (_imagePanel.Visible)
        {
            _panOffset.X -= dx;
            _panOffset.Y -= dy;
            _pictureBox.Invalidate();
        }
    }

    // --- Events ---

    private void OnDragEnter(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
            e.Effect = DragDropEffects.Copy;
    }

    private void OnDragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0)
            LoadFile(files[0]);
    }

    private void OnImageMouseWheel(object? sender, MouseEventArgs e)
    {
        if (!_imagePanel.Visible) return;
        if (e.Delta > 0) ZoomIn();
        else ZoomOut();
    }

    private void OnImageMouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            _isPanning = true;
            _panStart = e.Location;
            _pictureBox.Cursor = Cursors.SizeAll;
        }
    }

    private void OnImageMouseMove(object? sender, MouseEventArgs e)
    {
        if (_isPanning)
        {
            _panOffset.X += e.X - _panStart.X;
            _panOffset.Y += e.Y - _panStart.Y;
            _panStart = e.Location;
            _pictureBox.Invalidate();
        }
    }

    private void OnImageMouseUp(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            _isPanning = false;
            _pictureBox.Cursor = Cursors.Default;
        }
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.PageDown:
                if (_webView.Visible)
                    _webView.CoreWebView2?.ExecuteScriptAsync("window.scrollBy(0, 300)");
                else
                    Pan(0, 300);
                e.Handled = true;
                break;
            case Keys.PageUp:
                if (_webView.Visible)
                    _webView.CoreWebView2?.ExecuteScriptAsync("window.scrollBy(0, -300)");
                else
                    Pan(0, -300);
                e.Handled = true;
                break;
        }
    }
}
