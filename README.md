# Png/Svg/Pdf/Markdown Viewer (C# WinForms)

A lightweight desktop file viewer built with C# .NET 9 WinForms.  
Supports PNG, JPG, SVG, BMP, GIF, PDF, and Markdown files in a single window.

**Version:** 0.2.0

## Features

- **Multi-format support** — PNG, JPG, BMP, GIF (custom paint rendering), SVG, PDF & Markdown (WebView2)
- **Zoom & Pan** — Mouse wheel zoom, drag-to-pan, toolbar buttons for zoom in/out/reset and directional pan
- **Drag & Drop** — Drop any supported file onto the window, including over WebView2 content
- **Keyboard navigation** — PgUp/PgDn for scrolling
- **SVG interactive controls** — JavaScript-based zoom/pan with mouse wheel and drag support
- **Status bar** — Displays loaded file path or error messages
- **Custom app icon** — Window and executable icon

## Supported Formats

| Format | Renderer | Extensions |
|--------|----------|------------|
| Raster images | GDI+ (custom paint) | `.png`, `.jpg`, `.jpeg`, `.bmp`, `.gif` |
| SVG | WebView2 (HTML/JS) | `.svg` |
| PDF | WebView2 (built-in) | `.pdf` |
| Markdown | WebView2 (Markdig) | `.md`, `.markdown` |

## Requirements

- .NET 9 SDK
- Windows 10+ (WebView2 runtime required for SVG/PDF/Markdown)

## Build & Run

```bash
dotnet build
dotnet run
```

## Release Build

```bash
dotnet build -c Release
```

## Publish (single exe)

```bash
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
```

## Controls

| Input | Action |
|-------|--------|
| Mouse Wheel | Zoom in/out (Image & SVG) |
| Mouse Drag | Pan (Image & SVG) |
| PgDn | Scroll/Pan down |
| PgUp | Scroll/Pan up |
| Toolbar [+] / [−] | Zoom in/out |
| Toolbar Reset | Reset zoom and pan to default |
| Toolbar ←↑↓→ | Directional pan |
| Toolbar 📂 Load | Open file dialog |
| Drag & Drop | Load file by dropping onto window |

## Project Structure

```
├── assets/
│   ├── icon.ico
│   └── icon.svg
├── MainForm.cs          # Main window with all viewer logic
├── Program.cs           # Entry point
├── ViewerKiro.csproj    # Project configuration
└── README.md
```

## Dependencies

- [Microsoft.Web.WebView2](https://www.nuget.org/packages/Microsoft.Web.WebView2) — PDF/SVG/Markdown rendering
- [Markdig](https://www.nuget.org/packages/Markdig) — Markdown to HTML conversion
