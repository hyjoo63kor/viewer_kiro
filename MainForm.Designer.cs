namespace ViewerKiro;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            _currentImage?.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        // Toolbar
        _toolbar = new System.Windows.Forms.ToolStrip();
        _btnLoad = new System.Windows.Forms.ToolStripButton();
        _btnZoomOut = new System.Windows.Forms.ToolStripButton();
        _lblZoom = new System.Windows.Forms.ToolStripLabel();
        _btnZoomIn = new System.Windows.Forms.ToolStripButton();
        _btnReset = new System.Windows.Forms.ToolStripButton();
        _btnLeft = new System.Windows.Forms.ToolStripButton();
        _btnUp = new System.Windows.Forms.ToolStripButton();
        _btnDown = new System.Windows.Forms.ToolStripButton();
        _btnRight = new System.Windows.Forms.ToolStripButton();

        // StatusStrip
        _statusStrip = new System.Windows.Forms.StatusStrip();
        _statusLabel = new System.Windows.Forms.ToolStripStatusLabel();

        // Image panel
        _imagePanel = new System.Windows.Forms.Panel();
        _pictureBox = new System.Windows.Forms.PictureBox();

        // WebView2
        _webView = new Microsoft.Web.WebView2.WinForms.WebView2();

        _toolbar.SuspendLayout();
        _statusStrip.SuspendLayout();
        _imagePanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_pictureBox).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_webView).BeginInit();
        SuspendLayout();

        //
        // _toolbar
        //
        _toolbar.Items.AddRange(new System.Windows.Forms.ToolStripItem[]
        {
            _btnLoad,
            new System.Windows.Forms.ToolStripSeparator(),
            _btnZoomOut,
            _lblZoom,
            _btnZoomIn,
            _btnReset,
            new System.Windows.Forms.ToolStripSeparator(),
            _btnLeft,
            _btnUp,
            _btnDown,
            _btnRight,
        });
        _toolbar.Location = new System.Drawing.Point(0, 0);
        _toolbar.Name = "_toolbar";

        //
        // _btnLoad
        //
        _btnLoad.Name = "_btnLoad";
        _btnLoad.Text = "📂 Load";

        //
        // _btnZoomOut
        //
        _btnZoomOut.Name = "_btnZoomOut";
        _btnZoomOut.Text = "[−]";

        //
        // _lblZoom
        //
        _lblZoom.Name = "_lblZoom";
        _lblZoom.Text = "100%";

        //
        // _btnZoomIn
        //
        _btnZoomIn.Name = "_btnZoomIn";
        _btnZoomIn.Text = "[+]";

        //
        // _btnReset
        //
        _btnReset.Name = "_btnReset";
        _btnReset.Text = "Reset";

        //
        // _btnLeft
        //
        _btnLeft.Name = "_btnLeft";
        _btnLeft.Text = "←";

        //
        // _btnUp
        //
        _btnUp.Name = "_btnUp";
        _btnUp.Text = "↑";

        //
        // _btnDown
        //
        _btnDown.Name = "_btnDown";
        _btnDown.Text = "↓";

        //
        // _btnRight
        //
        _btnRight.Name = "_btnRight";
        _btnRight.Text = "→";

        //
        // _statusStrip
        //
        _statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[]
        {
            _statusLabel,
        });
        _statusStrip.Name = "_statusStrip";

        //
        // _statusLabel
        //
        _statusLabel.Name = "_statusLabel";
        _statusLabel.Text = "Ready";

        //
        // _imagePanel
        //
        _imagePanel.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
        _imagePanel.Controls.Add(_pictureBox);
        _imagePanel.Dock = System.Windows.Forms.DockStyle.Fill;
        _imagePanel.Name = "_imagePanel";

        //
        // _pictureBox
        //
        _pictureBox.BackColor = System.Drawing.Color.Transparent;
        _pictureBox.Dock = System.Windows.Forms.DockStyle.Fill;
        _pictureBox.Name = "_pictureBox";
        _pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        _pictureBox.TabStop = false;

        //
        // _webView
        //
        _webView.Dock = System.Windows.Forms.DockStyle.Fill;
        _webView.Name = "_webView";
        _webView.Visible = false;

        //
        // MainForm
        //
        AllowDrop = true;
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(984, 761);
        Controls.Add(_imagePanel);
        Controls.Add(_webView);
        Controls.Add(_toolbar);
        Controls.Add(_statusStrip);
        KeyPreview = true;
        Name = "MainForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Png/Svg/Pdf/Markdown Viewer ver.0.2.0";

        _toolbar.ResumeLayout(false);
        _toolbar.PerformLayout();
        _statusStrip.ResumeLayout(false);
        _statusStrip.PerformLayout();
        _imagePanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_pictureBox).EndInit();
        ((System.ComponentModel.ISupportInitialize)_webView).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.ToolStrip _toolbar;
    private System.Windows.Forms.ToolStripButton _btnLoad;
    private System.Windows.Forms.ToolStripButton _btnZoomOut;
    private System.Windows.Forms.ToolStripLabel _lblZoom;
    private System.Windows.Forms.ToolStripButton _btnZoomIn;
    private System.Windows.Forms.ToolStripButton _btnReset;
    private System.Windows.Forms.ToolStripButton _btnLeft;
    private System.Windows.Forms.ToolStripButton _btnUp;
    private System.Windows.Forms.ToolStripButton _btnDown;
    private System.Windows.Forms.ToolStripButton _btnRight;
    private System.Windows.Forms.StatusStrip _statusStrip;
    private System.Windows.Forms.ToolStripStatusLabel _statusLabel;
    private System.Windows.Forms.Panel _imagePanel;
    private System.Windows.Forms.PictureBox _pictureBox;
    private Microsoft.Web.WebView2.WinForms.WebView2 _webView;
}
