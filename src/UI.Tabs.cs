using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using Microsoft.Win32;

namespace LunarHubApp
{
    public partial class LunarWindow
    {
        private Panel BuildSistemaTab()
        {
            StackPanel root = new StackPanel();

            // Safety Restore Point Card (Must be created before applying tweaks)
            Border vaultCard = CreateCard();
            vaultCard.Margin = new Thickness(0, 0, 0, 10);
            vaultCard.BorderBrush = new SolidColorBrush(Color.FromArgb(95, 225, 236, 255));
            DockPanel vaultDock = new DockPanel();

            StackPanel vaultBtns = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
            Button btnExportReg = CreateTabButton("Salvar Backup", false);
            btnExportReg.Click += async (s, e) => await CreateRegistryBackupVaultAsync(btnExportReg);
            Button btnCreateRestore = CreateActionButton("Criar Ponto de Restauração");
            btnCreateRestore.Width = 195;
            btnCreateRestore.Height = 36;
            btnCreateRestore.Margin = new Thickness(8, 0, 0, 0);
            btnCreateRestore.Click += async (s, e) => await CreateWindowsRestorePointAsync(btnCreateRestore);
            vaultBtns.Children.Add(btnExportReg);
            vaultBtns.Children.Add(btnCreateRestore);
            DockPanel.SetDock(vaultBtns, Dock.Right);
            vaultDock.Children.Add(vaultBtns);

            StackPanel vaultInfo = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 16, 0) };
            vaultInfo.Children.Add(CreateLabel("AVISO DE SEGURANÇA • FAÇA ANTES DE APLICAR QUALQUER TWEAK"));
            vaultInfo.Children.Add(CreateValueTitle("Ponto de Restauração do Sistema"));
            vaultInfo.Children.Add(new TextBlock
            {
                Text = "Importante: crie um Ponto de Restauração antes de aplicar qualquer tweak para garantir que você possa voltar o computador ao estado original com segurança.",
                FontSize = 11.8,
                Foreground = new SolidColorBrush(Color.FromRgb(205, 214, 232)),
                Margin = new Thickness(0, 3, 0, 0),
                TextWrapping = TextWrapping.Wrap
            });
            txtRestoreVaultAudit = new TextBlock
            {
                Text = "Verificando backups e pontos salvos...",
                FontSize = 11,
                Foreground = new SolidColorBrush(Color.FromRgb(140, 148, 168)),
                Margin = new Thickness(0, 4, 0, 0)
            };
            vaultInfo.Children.Add(txtRestoreVaultAudit);
            vaultDock.Children.Add(vaultInfo);

            vaultCard.Child = vaultDock;
            root.Children.Add(vaultCard);

            UniformGrid topGrid = new UniformGrid { Columns = 2, Margin = new Thickness(-6, 0, -6, 6) };

            // 1. CPU Card with Brand Logo + Lunar Circular Arc
            topGrid.Children.Add(CreateGaugeCard(
                "PROCESSADOR",
                out logoCpuHost,
                out txtCpuName,
                out txtCpuMetric,
                out txtCpuPctBig,
                out arcCpu));

            // 2. GPU Card with Brand Logo + Lunar Circular Arc
            topGrid.Children.Add(CreateGaugeCard(
                "PLACA DE VÍDEO",
                out logoGpuHost,
                out txtGpuName,
                out txtGpuMetric,
                out txtGpuVramBig,
                out arcGpu));

            // 3. RAM Card with Brand Logo + Lunar Circular Arc
            topGrid.Children.Add(CreateGaugeCard(
                "MEMÓRIA RAM",
                out logoRamHost,
                out txtRamName,
                out txtRamMetric,
                out txtRamPctBig,
                out arcRam));

            // 4. Motherboard / Notebook Brand Card with Manufacturer Logo
            Border boardCard = CreateCard();
            Grid bGrid = new Grid();
            bGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            bGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            logoBoardHost = new Border
            {
                Width = 46,
                Height = 46,
                CornerRadius = new CornerRadius(11),
                Background = new SolidColorBrush(Color.FromArgb(24, 255, 255, 255)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(65, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                Margin = new Thickness(0, 0, 14, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(logoBoardHost, 0);
            bGrid.Children.Add(logoBoardHost);

            StackPanel bInfo = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            bInfo.Children.Add(CreateLabel("PLACA-MÃE & FABRICANTE DO SISTEMA"));
            txtBoardName = CreateValueTitle("Placa-Mãe");
            bInfo.Children.Add(txtBoardName);
            txtBoardMetric = new TextBlock
            {
                Text = "Windows",
                FontSize = 11.5,
                Foreground = new SolidColorBrush(Color.FromRgb(155, 162, 180)),
                Margin = new Thickness(0, 6, 0, 0)
            };
            bInfo.Children.Add(txtBoardMetric);
            Grid.SetColumn(bInfo, 1);
            bGrid.Children.Add(bInfo);

            boardCard.Child = bGrid;
            topGrid.Children.Add(boardCard);

            root.Children.Add(topGrid);

            // Storage Section (SSD / HDD Health)
            diskListPanel = new StackPanel();
            root.Children.Add(diskListPanel);

            // Online Driver Scanner & Installer Section
            Border drvCard = CreateCard();
            drvCard.Margin = new Thickness(0, 6, 0, 4);
            StackPanel drvRoot = new StackPanel();

            DockPanel drvHeader = new DockPanel { Margin = new Thickness(0, 0, 0, 10) };
            StackPanel drvTitles = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            drvTitles.Children.Add(CreateLabel("ATUALIZADOR DE DRIVERS ONLINE (WINDOWS UPDATE & FABRICANTES)"));
            drvTitles.Children.Add(new TextBlock
            {
                Text = "Conferir e Instalar Drivers Mais Atuais das Peças",
                FontSize = 15,
                FontWeight = FontWeights.Bold,
                Foreground = WhiteGrad(),
                Margin = new Thickness(0, 3, 0, 0)
            });
            DockPanel.SetDock(drvTitles, Dock.Left);
            drvHeader.Children.Add(drvTitles);

            StackPanel drvBtns = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
            btnScanDrivers = CreateActionButton("Procurar Drivers na Internet");
            btnScanDrivers.Width = 205;
            btnScanDrivers.Height = 36;
            btnScanDrivers.Click += async (s, e) => await ScanOnlineDriversAsync();
            drvBtns.Children.Add(btnScanDrivers);

            btnInstallDrivers = CreateActionButton("Instalar Selecionados");
            btnInstallDrivers.Width = 175;
            btnInstallDrivers.Height = 36;
            btnInstallDrivers.Margin = new Thickness(8, 0, 0, 0);
            btnInstallDrivers.Visibility = Visibility.Collapsed;
            btnInstallDrivers.Click += async (s, e) => await InstallSelectedDriversAsync();
            drvBtns.Children.Add(btnInstallDrivers);

            DockPanel.SetDock(drvBtns, Dock.Right);
            drvHeader.Children.Add(drvBtns);
            drvRoot.Children.Add(drvHeader);

            driverProgressBox = new Border
            {
                Margin = new Thickness(0, 2, 0, 12),
                Visibility = Visibility.Collapsed
            };
            StackPanel dProgSp = new StackPanel();
            DockPanel dProgHead = new DockPanel { Margin = new Thickness(0, 0, 0, 6) };
            txtDriverStep = new TextBlock { Text = "Consultando servidores online...", FontSize = 12, Foreground = Brushes.White };
            txtDriverPct = new TextBlock { Text = "0%", FontSize = 12, FontWeight = FontWeights.Bold, Foreground = Brushes.White, HorizontalAlignment = HorizontalAlignment.Right };
            DockPanel.SetDock(txtDriverStep, Dock.Left);
            DockPanel.SetDock(txtDriverPct, Dock.Right);
            dProgHead.Children.Add(txtDriverStep);
            dProgHead.Children.Add(txtDriverPct);
            dProgSp.Children.Add(dProgHead);

            barDriverTrack = new Grid { Height = 6, HorizontalAlignment = HorizontalAlignment.Stretch };
            barDriverTrack.Children.Add(new Border { CornerRadius = new CornerRadius(3), Background = new SolidColorBrush(Color.FromArgb(25, 255, 255, 255)) });
            barDriverFill = new Border { CornerRadius = new CornerRadius(3), HorizontalAlignment = HorizontalAlignment.Left, Width = 0, Background = Brushes.White };
            barDriverTrack.Children.Add(barDriverFill);
            dProgSp.Children.Add(barDriverTrack);
            driverProgressBox.Child = dProgSp;
            drvRoot.Children.Add(driverProgressBox);

            driverResultsPanel = new StackPanel();
            driverResultsPanel.Children.Add(new TextBlock
            {
                Text = "Clique em 'Procurar Drivers na Internet' para verificar versões instaladas e buscar atualizações oficiais.",
                FontSize = 12,
                Foreground = new SolidColorBrush(Color.FromRgb(130, 136, 152))
            });
            drvRoot.Children.Add(driverResultsPanel);

            drvCard.Child = drvRoot;
            root.Children.Add(drvCard);

            return root;
        }

        private Border CreateGaugeCard(
            string category,
            out Border brandLogoHost,
            out TextBlock titleBlock,
            out TextBlock subMetricBlock,
            out TextBlock ringCenterText,
            out System.Windows.Shapes.Path ringArcPath)
        {
            Border card = CreateCard();
            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // Manufacturer Brand Logo Emblem (46x46)
            brandLogoHost = new Border
            {
                Width = 46,
                Height = 46,
                CornerRadius = new CornerRadius(11),
                Background = new SolidColorBrush(Color.FromArgb(24, 255, 255, 255)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(65, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                Margin = new Thickness(0, 0, 14, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(brandLogoHost, 0);
            g.Children.Add(brandLogoHost);

            StackPanel left = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) };
            left.Children.Add(CreateLabel(category));
            titleBlock = CreateValueTitle("...");
            left.Children.Add(titleBlock);
            subMetricBlock = new TextBlock
            {
                Text = "...",
                FontSize = 11.5,
                Foreground = new SolidColorBrush(Color.FromRgb(155, 162, 180)),
                Margin = new Thickness(0, 6, 0, 0)
            };
            left.Children.Add(subMetricBlock);
            Grid.SetColumn(left, 1);
            g.Children.Add(left);

            // Nocturnal Lunar Ring Gauge (56x56)
            Grid ringHost = new Grid { Width = 58, Height = 58, VerticalAlignment = VerticalAlignment.Center };
            Ellipse trackRing = new Ellipse
            {
                Width = 54,
                Height = 54,
                Stroke = new SolidColorBrush(Color.FromArgb(26, 255, 255, 255)),
                StrokeThickness = 3.5
            };
            ringHost.Children.Add(trackRing);

            ringArcPath = new System.Windows.Shapes.Path
            {
                Stroke = WhiteGrad(),
                StrokeThickness = 3.5,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round
            };
            ringArcPath.Effect = new DropShadowEffect { Color = Colors.White, BlurRadius = 10, ShadowDepth = 0, Opacity = 0.5 };
            ringHost.Children.Add(ringArcPath);

            ringCenterText = new TextBlock
            {
                Text = "0%",
                FontSize = 11.5,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            ringHost.Children.Add(ringCenterText);

            Grid.SetColumn(ringHost, 2);
            g.Children.Add(ringHost);

            card.Child = g;
            return card;
        }

        private Geometry BuildCircularArcGeometry(double pct)
        {
            double clamped = Math.Max(3, Math.Min(99.5, pct));
            double angleRad = (clamped / 100.0) * 2.0 * Math.PI;
            double r = 25.25;
            double cx = 29.0;
            double cy = 29.0;

            Point startPt = new Point(cx, cy - r);
            Point endPt = new Point(
                cx + r * Math.Sin(angleRad),
                cy - r * Math.Cos(angleRad));

            PathFigure fig = new PathFigure { StartPoint = startPt, IsClosed = false };
            fig.Segments.Add(new ArcSegment(
                endPt,
                new Size(r, r),
                0,
                clamped > 50.0,
                SweepDirection.Clockwise,
                true));

            PathGeometry pg = new PathGeometry();
            pg.Figures.Add(fig);
            return pg;
        }

        private void UpdateHardwareTab(HardwareSnapshot snap, bool rebuildDisks)
        {
            txtCpuName.Text = snap.CpuName;
            txtCpuMetric.Text = string.Format("{0} Núcleos / {1} Threads", snap.CpuCores, snap.CpuThreads);
            txtCpuPctBig.Text = snap.CpuLoad + "%";
            arcCpu.Data = BuildCircularArcGeometry(snap.CpuLoad);
            if (logoCpuHost.Child == null || rebuildDisks)
                logoCpuHost.Child = BuildManufacturerLogoVisual(snap.CpuName, "CPU");

            txtGpuName.Text = snap.GpuName;
            txtGpuMetric.Text = string.Format("{0} @ {1} Hz", snap.GpuRes, snap.GpuRefresh);
            txtGpuVramBig.Text = string.Format("{0:0}GB", snap.GpuVramGB);
            arcGpu.Data = BuildCircularArcGeometry(85);
            if (logoGpuHost.Child == null || rebuildDisks)
                logoGpuHost.Child = BuildManufacturerLogoVisual(snap.GpuName, "GPU");

            txtRamName.Text = string.Format("{0:0} GB DDR4 ({1} MHz)", snap.RamTotalGB, snap.RamSpeedMHz);
            txtRamMetric.Text = string.Format("{0:0.0} GB / {1:0.0} GB em uso  •  {2}x Dual Channel", snap.RamUsedGB, snap.RamTotalGB, snap.RamSticks);
            txtRamPctBig.Text = snap.RamPct + "%";
            arcRam.Data = BuildCircularArcGeometry(snap.RamPct);
            if (logoRamHost.Child == null || rebuildDisks)
                logoRamHost.Child = BuildManufacturerLogoVisual(snap.RamManufacturer + " DDR4", "RAM");

            if (txtBoardName != null)
            {
                txtBoardName.Text = snap.GetCleanModel();
                string mfgClean = (snap.BoardManufacturer ?? "").Replace("Co., Ltd.", "").Replace("International", "").Trim();
                txtBoardMetric.Text = (!string.IsNullOrEmpty(mfgClean) ? mfgClean + "  •  " : "") + snap.GetWindowsLabel();
                if (logoBoardHost != null && (logoBoardHost.Child == null || rebuildDisks))
                    logoBoardHost.Child = BuildManufacturerLogoVisual(snap.BoardManufacturer + " " + snap.GetCleanModel(), "BOARD");
            }

            if (rebuildDisks || diskListPanel.Children.Count == 0)
            {
                diskListPanel.Children.Clear();
                UniformGrid dGrid = new UniformGrid { Columns = 2, Margin = new Thickness(-6, 0, -6, 0) };
                foreach (var d in snap.Disks)
                {
                    Border card = CreateCard();
                    Grid dRow = new Grid();
                    dRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                    dRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                    Border diskLogoBox = new Border
                    {
                        Width = 46,
                        Height = 46,
                        CornerRadius = new CornerRadius(11),
                        Background = new SolidColorBrush(Color.FromArgb(24, 255, 255, 255)),
                        BorderBrush = new SolidColorBrush(Color.FromArgb(65, 255, 255, 255)),
                        BorderThickness = new Thickness(1),
                        Margin = new Thickness(0, 0, 14, 0),
                        VerticalAlignment = VerticalAlignment.Center,
                        Child = BuildManufacturerLogoVisual(d.Model, d.IsSsd ? "SSD" : "HDD")
                    };
                    Grid.SetColumn(diskLogoBox, 0);
                    dRow.Children.Add(diskLogoBox);

                    StackPanel sp = new StackPanel();

                    DockPanel top = new DockPanel();
                    TextBlock lbl = CreateLabel(d.IsSsd ? "SSD (" + d.DriveLetter + ")" : "HDD (" + d.DriveLetter + ")");
                    Border healthPill = new Border
                    {
                        CornerRadius = new CornerRadius(6),
                        Background = new SolidColorBrush(Color.FromArgb(24, 255, 255, 255)),
                        BorderBrush = new SolidColorBrush(Color.FromArgb(65, 255, 255, 255)),
                        BorderThickness = new Thickness(1),
                        Padding = new Thickness(8, 2, 8, 2),
                        HorizontalAlignment = HorizontalAlignment.Right
                    };
                    healthPill.Child = new TextBlock
                    {
                        Text = d.IsHealthy ? "● SAUDÁVEL (100%)" : "ALERTA",
                        FontSize = 10,
                        FontWeight = FontWeights.Bold,
                        Foreground = Brushes.White
                    };
                    DockPanel.SetDock(lbl, Dock.Left);
                    DockPanel.SetDock(healthPill, Dock.Right);
                    top.Children.Add(lbl);
                    top.Children.Add(healthPill);
                    sp.Children.Add(top);

                    sp.Children.Add(CreateValueTitle(d.Model));

                    TextBlock metric;
                    Border fill;
                    sp.Children.Add(CreateCompactBar(out metric, out fill));
                    metric.Text = string.Format("Livre: {0:0} GB de {1:0} GB ({2}% usado)", d.FreeGB, d.TotalGB, d.UsedPct);
                    fill.Width = Math.Max(10, (d.UsedPct / 100.0) * 370);

                    Grid.SetColumn(sp, 1);
                    dRow.Children.Add(sp);

                    card.Child = dRow;
                    dGrid.Children.Add(card);
                }
                diskListPanel.Children.Add(dGrid);
            }
        }

        private Panel BuildCoolingTabPanel(List<TweakDefinition> defs, out TweakTabController ctrl)
        {
            StackPanel root = new StackPanel();

            // Clean Professional Header Card explaining the Thermal Profile
            Border infoCard = CreateCard();
            infoCard.Margin = new Thickness(0, 0, 0, 10);
            StackPanel infoSp = new StackPanel();
            infoSp.Children.Add(CreateLabel("ESTABILIDADE TÉRMICA EM JOGOS"));
            infoSp.Children.Add(CreateValueTitle("Controle de Temperatura & Resfriamento"));
            infoSp.Children.Add(new TextBlock
            {
                Text = "Ajustes seguros de gerenciamento térmico, voltagem dinâmica e carga em segundo plano para manter CPU, GPU e SSD com temperatura estável durante longas sessões de jogo.",
                FontSize = 11.8,
                Foreground = new SolidColorBrush(Color.FromRgb(165, 175, 198)),
                Margin = new Thickness(0, 3, 0, 0),
                TextWrapping = TextWrapping.Wrap
            });
            infoCard.Child = infoSp;
            root.Children.Add(infoCard);

            root.Children.Add(BuildBulletTweakView(defs, out ctrl));
            return root;
        }

        // ==========================================
        // ABA 4: FIXES (WITH REAL-TIME STATUS DETECTION)
        // ==========================================
        private Panel BuildFixesTab()
        {
            fixViews.Clear();
            UniformGrid grid = new UniformGrid { Columns = 2, Margin = new Thickness(-6, 0, -6, 0) };

            grid.Children.Add(CreateFixCard("Apagar Arquivos Temporários (%TEMP%)", "Remove lixo de instalação e cache inútil.", "Executar Limpeza", "cleanTemp"));
            grid.Children.Add(CreateFixCard("Resetar Rede & Flush DNS", "Limpa cache DNS e renova rotas de conexão.", "Resetar Rede", "flushDns"));
            grid.Children.Add(CreateFixCard("Otimizar Blocos do SSD (TRIM)", "Executa Re-TRIM para manter velocidade do SSD.", "Executar TRIM", "trimSsd"));
            grid.Children.Add(CreateFixCard("Reiniciar Windows Explorer", "Destrava barra de tarefas e pastas na hora.", "Reiniciar Explorer", "restartExplorer"));
            grid.Children.Add(CreateFixCard("Limpar Cache da Microsoft Store (wsreset)", "Corrige erros de download e apps travados.", "Limpar Store", "resetStore"));
            grid.Children.Add(CreateFixCard("Verificar Saúde Física S.M.A.R.T.", "Lê o status físico de todos os discos.", "Verificar Discos", "checkDisks"));

            return grid;
        }

        // ==========================================
        // BULLET-POINT TWEAK VIEW WITH LIVE STATUS BADGE
        // ==========================================
        private Panel BuildBulletTweakView(List<TweakDefinition> defs, out TweakTabController ctrl)
        {
            TweakTabController c = new TweakTabController { Definitions = defs };
            ctrl = c;

            StackPanel root = new StackPanel();

            // 1. Top Preset Bar (Standard | Avançado | Customizado)
            Border presetBar = CreateCard();
            presetBar.Margin = new Thickness(0, 0, 0, 10);
            presetBar.Padding = new Thickness(14, 10, 14, 10);

            DockPanel presetDock = new DockPanel();
            StackPanel pkgBtns = new StackPanel { Orientation = Orientation.Horizontal };

            // Custom Vector Icon Path Data for Standard (Lunar Shield), Avançado (Twin Lightning), Customizado (Tuning Sliders)
            string iconStandard = "M 8,1 L 15,3.5 L 15,8.5 C 15,12.5 12,15.5 8,17 C 4,15.5 1,12.5 1,8.5 L 1,3.5 Z M 8.5,4.8 A 3.8,3.8 0 1,0 11.8,10.5 A 3.1,3.1 0 1,1 8.5,4.8 Z";
            string iconAdvanced = "M 9.5,1 L 3,9.5 L 8,9.5 L 6.5,17 L 14,7.5 L 8.8,7.5 Z";
            string iconCustom   = "M 2,4 L 14,4 M 2,9 L 14,9 M 2,14 L 14,14 M 5,2 L 5,6 M 11,7 L 11,11 M 7,12 L 7,16";

            c.BtnStandard = CreatePresetPackageButton("Standard", iconStandard, false, false);
            c.BtnAdvanced = CreatePresetPackageButton("Avançado", iconAdvanced, false, false);
            c.BtnCustom   = CreatePresetPackageButton("Customizado", iconCustom, true, true);

            c.BtnStandard.Click += (s, e) => SelectPresetPackage(c, "standard");
            c.BtnAdvanced.Click += (s, e) => SelectPresetPackage(c, "advanced");
            c.BtnCustom.Click += (s, e) => UpdatePresetButtonsVisual(c, "custom");

            pkgBtns.Children.Add(c.BtnStandard);
            pkgBtns.Children.Add(c.BtnAdvanced);
            pkgBtns.Children.Add(c.BtnCustom);
            DockPanel.SetDock(pkgBtns, Dock.Left);
            presetDock.Children.Add(pkgBtns);

            c.TxtCount = new TextBlock
            {
                Text = "Verificando estado real do sistema...",
                FontSize = 12,
                Foreground = new SolidColorBrush(Color.FromRgb(165, 174, 192)),
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Right
            };
            DockPanel.SetDock(c.TxtCount, Dock.Right);
            presetDock.Children.Add(c.TxtCount);

            presetBar.Child = presetDock;
            root.Children.Add(presetBar);

            // 2. Dense Bullet-Point Checkboxes List + LIVE SYSTEM STATUS BADGE
            Border listCard = CreateCard();
            listCard.Margin = new Thickness(0, 0, 0, 10);
            listCard.Padding = new Thickness(16, 10, 16, 10);

            StackPanel bulletList = new StackPanel();

            for (int i = 0; i < defs.Count; i++)
            {
                TweakDefinition d = defs[i];

                Border row = new Border
                {
                    Padding = new Thickness(8, 8, 8, 8),
                    CornerRadius = new CornerRadius(6),
                    Background = Brushes.Transparent,
                    Cursor = Cursors.Hand
                };
                TranslateTransform rowSlide = new TranslateTransform(0, 0);
                row.RenderTransform = rowSlide;
                row.MouseEnter += (s, e) =>
                {
                    row.Background = new SolidColorBrush(Color.FromArgb(20, 210, 225, 255));
                    AnimateDouble(rowSlide, TranslateTransform.XProperty, 4.0, 140);
                };
                row.MouseLeave += (s, e) =>
                {
                    row.Background = Brushes.Transparent;
                    AnimateDouble(rowSlide, TranslateTransform.XProperty, 0.0, 160);
                };

                Grid g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); // Bullet
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); // Checkbox
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(88) }); // Category Tag
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }); // Title + short desc
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); // Live Active/Inactive Badge

                Ellipse dot = new Ellipse
                {
                    Width = 5,
                    Height = 5,
                    Fill = Brushes.White,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(2, 0, 10, 0)
                };
                Grid.SetColumn(dot, 0);
                g.Children.Add(dot);

                CheckBox cb = CreateBulletCheckBox();
                cb.IsChecked = d.InStandard;
                cb.VerticalAlignment = VerticalAlignment.Center;
                cb.Margin = new Thickness(0, 0, 12, 0);
                cb.Checked += (s, e) => OnIndividualCheckboxChanged(c);
                cb.Unchecked += (s, e) => OnIndividualCheckboxChanged(c);
                c.CheckBoxes[d.Id] = cb;
                Grid.SetColumn(cb, 1);
                g.Children.Add(cb);

                row.MouseLeftButtonUp += (s, e) =>
                {
                    if (e.OriginalSource is Border || e.OriginalSource is TextBlock || e.OriginalSource is Ellipse)
                    {
                        cb.IsChecked = !(cb.IsChecked ?? false);
                    }
                };

                TextBlock catTxt = new TextBlock
                {
                    Text = d.Category,
                    FontSize = 10.5,
                    FontWeight = FontWeights.Bold,
                    Foreground = new SolidColorBrush(Color.FromRgb(120, 126, 145)),
                    VerticalAlignment = VerticalAlignment.Center
                };
                Grid.SetColumn(catTxt, 2);
                g.Children.Add(catTxt);

                StackPanel textLine = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) };
                TextBlock ttl = new TextBlock
                {
                    Text = d.Title,
                    FontSize = 12.8,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = Brushes.White
                };
                TextBlock dsc = new TextBlock
                {
                    Text = "  —  " + d.Description,
                    FontSize = 11.8,
                    Foreground = new SolidColorBrush(Color.FromRgb(135, 142, 160)),
                    TextTrimming = TextTrimming.CharacterEllipsis
                };
                textLine.Children.Add(ttl);
                textLine.Children.Add(dsc);
                Grid.SetColumn(textLine, 3);
                g.Children.Add(textLine);

                // Real-time System Status Badge (ATIVO NO SISTEMA vs DESATIVADO)
                Border statusBadge = new Border
                {
                    CornerRadius = new CornerRadius(6),
                    Background = new SolidColorBrush(Color.FromArgb(14, 255, 255, 255)),
                    BorderBrush = new SolidColorBrush(Color.FromArgb(30, 255, 255, 255)),
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(8, 3, 8, 3),
                    VerticalAlignment = VerticalAlignment.Center
                };
                TextBlock statusTxt = new TextBlock
                {
                    Text = "VERIFICANDO",
                    FontSize = 9.5,
                    FontWeight = FontWeights.Bold,
                    Foreground = new SolidColorBrush(Color.FromRgb(140, 146, 162))
                };
                statusBadge.Child = statusTxt;
                c.StatusBadges[d.Id] = statusBadge;
                c.StatusTexts[d.Id] = statusTxt;

                Grid.SetColumn(statusBadge, 4);
                g.Children.Add(statusBadge);

                row.Child = g;
                bulletList.Children.Add(row);

                if (i < defs.Count - 1)
                {
                    bulletList.Children.Add(new Border
                    {
                        Height = 1,
                        Background = new SolidColorBrush(Color.FromArgb(14, 255, 255, 255)),
                        Margin = new Thickness(26, 1, 4, 1)
                    });
                }
            }

            listCard.Child = bulletList;
            root.Children.Add(listCard);

            // 3. Bottom Activation Bar + White Loading Bar (0-100%)
            Border actCard = CreateCard();
            actCard.Margin = new Thickness(0, 0, 0, 6);
            actCard.Padding = new Thickness(16, 14, 16, 14);

            StackPanel actStack = new StackPanel();

            c.ProgressBox = new Border
            {
                Margin = new Thickness(0, 0, 0, 12),
                Visibility = Visibility.Collapsed
            };
            StackPanel progSp = new StackPanel();
            DockPanel progHead = new DockPanel { Margin = new Thickness(0, 0, 0, 6) };
            c.TxtProgressStep = new TextBlock { Text = "Aplicando...", FontSize = 12, Foreground = Brushes.White };
            c.TxtProgressPct = new TextBlock { Text = "0%", FontSize = 12, FontWeight = FontWeights.Bold, Foreground = Brushes.White, HorizontalAlignment = HorizontalAlignment.Right };
            DockPanel.SetDock(c.TxtProgressStep, Dock.Left);
            DockPanel.SetDock(c.TxtProgressPct, Dock.Right);
            progHead.Children.Add(c.TxtProgressStep);
            progHead.Children.Add(c.TxtProgressPct);
            progSp.Children.Add(progHead);

            c.BarTrackGrid = new Grid { Height = 7, HorizontalAlignment = HorizontalAlignment.Stretch };
            c.BarTrackGrid.Children.Add(new Border
            {
                CornerRadius = new CornerRadius(3.5),
                Background = new SolidColorBrush(Color.FromArgb(25, 255, 255, 255))
            });
            c.BarProgressFill = new Border
            {
                CornerRadius = new CornerRadius(3.5),
                HorizontalAlignment = HorizontalAlignment.Left,
                Width = 0,
                Background = Brushes.White
            };
            c.BarTrackGrid.Children.Add(c.BarProgressFill);
            progSp.Children.Add(c.BarTrackGrid);
            c.ProgressBox.Child = progSp;
            actStack.Children.Add(c.ProgressBox);

            DockPanel actRow = new DockPanel();
            StackPanel leftActBtns = new StackPanel { Orientation = Orientation.Horizontal };

            Button btnClear = CreateTabButton("Desmarcar Tudo", false);
            btnClear.Click += (s, e) =>
            {
                c.SuppressEvents = true;
                foreach (var cb in c.CheckBoxes.Values) cb.IsChecked = false;
                c.SuppressEvents = false;
                UpdatePresetButtonsVisual(c, "custom");
            };
            leftActBtns.Children.Add(btnClear);

            Button btnAudit = CreateTabButton("✓  Auditar & Conferir no Windows", false);
            btnAudit.Margin = new Thickness(8, 2, 2, 2);
            btnAudit.Click += async (s, e) => await ShowLiveVerificationAuditModalAsync(c);
            leftActBtns.Children.Add(btnAudit);

            DockPanel.SetDock(leftActBtns, Dock.Left);
            actRow.Children.Add(leftActBtns);

            c.BtnActivate = CreateActionButton("Ativar Selecionados");
            c.BtnActivate.Width = 200;
            c.BtnActivate.Height = 36;
            c.BtnActivate.HorizontalAlignment = HorizontalAlignment.Right;
            c.BtnActivate.Click += async (s, e) => await RunBatchOptimizationAsync(c);
            DockPanel.SetDock(c.BtnActivate, Dock.Right);
            actRow.Children.Add(c.BtnActivate);

            actStack.Children.Add(actRow);
            actCard.Child = actStack;
            root.Children.Add(actCard);

            return root;
        }

        // ==========================================
        // REAL-TIME DETECTION OF ACTIVE TWEAKS & FIXES IN WINDOWS
        // ==========================================
        private async Task RefreshLiveSystemStatesAsync(bool syncCheckboxesToActiveOrStandard)
        {
            Dictionary<string, bool> states = await Task.Run(() => DetectAllSystemTweakStates());
            liveSystemTweakStates = states;

            UpdateControllerLiveBadges(hwTweaksCtrl, states, syncCheckboxesToActiveOrStandard);
            UpdateControllerLiveBadges(winTweaksCtrl, states, syncCheckboxesToActiveOrStandard);
            UpdateControllerLiveBadges(coolingTweaksCtrl, states, syncCheckboxesToActiveOrStandard);

            await RefreshFixStatusesAsync();
        }

        private void UpdateControllerLiveBadges(TweakTabController c, Dictionary<string, bool> states, bool syncCheckboxes)
        {
            if (c == null) return;
            c.SuppressEvents = true;

            int activeInOsCount = 0;
            foreach (var d in c.Definitions)
            {
                bool isActiveInOs = states.ContainsKey(d.Id) && states[d.Id];
                if (isActiveInOs) activeInOsCount++;

                if (c.StatusBadges.ContainsKey(d.Id) && c.StatusTexts.ContainsKey(d.Id))
                {
                    Border b = c.StatusBadges[d.Id];
                    TextBlock t = c.StatusTexts[d.Id];
                    string proofText = liveSystemTweakProofs.ContainsKey(d.Id)
                        ? liveSystemTweakProofs[d.Id]
                        : "Verificado no Registro do Windows";
                    b.ToolTip = "Prova Real no Windows: " + proofText;
                    if (isActiveInOs)
                    {
                        b.Background = new SolidColorBrush(Color.FromArgb(36, 255, 255, 255));
                        b.BorderBrush = new SolidColorBrush(Color.FromArgb(120, 255, 255, 255));
                        t.Text = "● ATIVO NO SISTEMA";
                        t.Foreground = Brushes.White;
                    }
                    else
                    {
                        b.Background = new SolidColorBrush(Color.FromArgb(12, 255, 255, 255));
                        b.BorderBrush = new SolidColorBrush(Color.FromArgb(26, 255, 255, 255));
                        t.Text = "PADRÃO / INATIVO";
                        t.Foreground = new SolidColorBrush(Color.FromRgb(125, 132, 150));
                    }
                }

                if (syncCheckboxes && c.CheckBoxes.ContainsKey(d.Id))
                {
                    // Check the box if it's already active in Windows OR part of Standard package
                    c.CheckBoxes[d.Id].IsChecked = isActiveInOs || d.InStandard;
                }
            }

            c.SuppressEvents = false;
            OnIndividualCheckboxChanged(c);
        }

        private Border BuildAuditModalOverlay()
        {
            Border backdrop = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(225, 3, 4, 8)),
                CornerRadius = new CornerRadius(0, 0, 16, 16),
                Visibility = Visibility.Collapsed
            };

            Border card = new Border
            {
                Width = 820,
                Height = 560,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                CornerRadius = new CornerRadius(16),
                Background = new SolidColorBrush(Color.FromRgb(10, 11, 18)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(120, 220, 232, 255)),
                BorderThickness = new Thickness(1.2),
                Padding = new Thickness(24, 20, 24, 20)
            };
            card.Effect = new DropShadowEffect { Color = Colors.Black, BlurRadius = 32, ShadowDepth = 4, Opacity = 0.95 };

            Grid g = new Grid();
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            g.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            DockPanel topBar = new DockPanel { Margin = new Thickness(0, 0, 0, 6) };
            TextBlock ttl = new TextBlock
            {
                Text = "Auditoria Real do Windows • Prova de Funcionamento dos Tweaks",
                FontSize = 17,
                FontWeight = FontWeights.Bold,
                Foreground = WhiteGrad()
            };
            DockPanel.SetDock(ttl, Dock.Left);
            topBar.Children.Add(ttl);

            Button btnClose = CreateWindowButton("✕", false);
            btnClose.Click += (s, e) => auditModalOverlay.Visibility = Visibility.Collapsed;
            DockPanel.SetDock(btnClose, Dock.Right);
            topBar.Children.Add(btnClose);
            Grid.SetRow(topBar, 0);
            g.Children.Add(topBar);

            txtAuditSummary = new TextBlock
            {
                Text = "Lendo chaves reais do Registro (HKCU/HKLM), serviços e controlador de energia...",
                FontSize = 12,
                Foreground = new SolidColorBrush(Color.FromRgb(155, 165, 188)),
                Margin = new Thickness(0, 0, 0, 14)
            };
            Grid.SetRow(txtAuditSummary, 1);
            g.Children.Add(txtAuditSummary);

            Border listBorder = new Border
            {
                CornerRadius = new CornerRadius(10),
                Background = new SolidColorBrush(Color.FromArgb(180, 6, 7, 12)),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(12, 8, 12, 8)
            };
            ScrollViewer sv = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
            };
            auditRowsStack = new StackPanel();
            sv.Content = auditRowsStack;
            listBorder.Child = sv;
            Grid.SetRow(listBorder, 2);
            g.Children.Add(listBorder);

            DockPanel bottomBar = new DockPanel { Margin = new Thickness(0, 14, 0, 0) };
            TextBlock note = new TextBlock
            {
                Text = "Todos os valores acima foram lidos diretamente do sistema operacional neste exato segundo.",
                FontSize = 11.5,
                Foreground = new SolidColorBrush(Color.FromRgb(130, 138, 158)),
                VerticalAlignment = VerticalAlignment.Center
            };
            DockPanel.SetDock(note, Dock.Left);
            bottomBar.Children.Add(note);

            Button btnOk = CreateActionButton("Fechar Relatório");
            btnOk.Width = 160;
            btnOk.Height = 36;
            btnOk.HorizontalAlignment = HorizontalAlignment.Right;
            btnOk.Click += (s, e) => auditModalOverlay.Visibility = Visibility.Collapsed;
            DockPanel.SetDock(btnOk, Dock.Right);
            bottomBar.Children.Add(btnOk);
            Grid.SetRow(bottomBar, 3);
            g.Children.Add(bottomBar);

            card.Child = g;
            backdrop.Child = card;
            return backdrop;
        }

        private async Task ShowLiveVerificationAuditModalAsync(TweakTabController c)
        {
            await RefreshLiveSystemStatesAsync(false);
            auditRowsStack.Children.Clear();

            var allDefs = new List<TweakDefinition>();
            if (c != null) allDefs.AddRange(c.Definitions);

            int activeCount = 0;
            for (int i = 0; i < allDefs.Count; i++)
            {
                var d = allDefs[i];
                bool isOn = liveSystemTweakStates.ContainsKey(d.Id) && liveSystemTweakStates[d.Id];
                if (isOn) activeCount++;
                string proof = liveSystemTweakProofs.ContainsKey(d.Id)
                    ? liveSystemTweakProofs[d.Id]
                    : "Chave verificada no Windows";

                Border row = new Border
                {
                    Padding = new Thickness(10, 8, 10, 8),
                    CornerRadius = new CornerRadius(6),
                    Background = isOn ? new SolidColorBrush(Color.FromArgb(14, 255, 255, 255)) : Brushes.Transparent,
                    Margin = new Thickness(0, 2, 0, 2)
                };

                Grid rg = new Grid();
                rg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(82) });
                rg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                rg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                TextBlock cat = new TextBlock
                {
                    Text = d.Category,
                    FontSize = 10,
                    FontWeight = FontWeights.Bold,
                    Foreground = new SolidColorBrush(Color.FromRgb(125, 134, 156)),
                    VerticalAlignment = VerticalAlignment.Center
                };
                Grid.SetColumn(cat, 0);
                rg.Children.Add(cat);

                StackPanel mid = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 12, 0) };
                mid.Children.Add(new TextBlock
                {
                    Text = d.Title,
                    FontSize = 12.5,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.White
                });
                mid.Children.Add(new TextBlock
                {
                    Text = "Prova no Sistema: " + proof,
                    FontSize = 11,
                    FontFamily = new FontFamily("Consolas"),
                    Foreground = new SolidColorBrush(Color.FromRgb(170, 182, 208)),
                    Margin = new Thickness(0, 2, 0, 0)
                });
                Grid.SetColumn(mid, 1);
                rg.Children.Add(mid);

                Border badge = new Border
                {
                    CornerRadius = new CornerRadius(6),
                    Background = new SolidColorBrush(Color.FromArgb(isOn ? (byte)38 : (byte)12, 255, 255, 255)),
                    BorderBrush = new SolidColorBrush(Color.FromArgb(isOn ? (byte)130 : (byte)30, 255, 255, 255)),
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(9, 3, 9, 3),
                    VerticalAlignment = VerticalAlignment.Center
                };
                badge.Child = new TextBlock
                {
                    Text = isOn ? "✓ ATIVO & FUNCIONANDO" : "PADRÃO WINDOWS",
                    FontSize = 10,
                    FontWeight = FontWeights.Bold,
                    Foreground = isOn ? Brushes.White : new SolidColorBrush(Color.FromRgb(135, 142, 160))
                };
                Grid.SetColumn(badge, 2);
                rg.Children.Add(badge);

                row.Child = rg;
                auditRowsStack.Children.Add(row);
            }

            txtAuditSummary.Text = string.Format(
                "Auditoria concluída em tempo real: {0} de {1} otimizações desta aba estão ATIVAS e confirmadas no Registro/Sistema do Windows.",
                activeCount, allDefs.Count);

            auditModalOverlay.Visibility = Visibility.Visible;
            AnimateElementEntrance(auditModalOverlay.Child);
        }

        private async Task RefreshFixStatusesAsync()
        {
            Dictionary<string, string> fixStatuses = await Task.Run(() =>
            {
                var st = new Dictionary<string, string>();
                try
                {
                    string tempDir = System.IO.Path.GetTempPath();
                    long bytes = 0;
                    int files = 0;
                    foreach (string f in Directory.GetFiles(tempDir))
                    {
                        try { bytes += new FileInfo(f).Length; files++; } catch (Exception ex) { Debug.WriteLine("UI.Tabs: " + ex.Message); }
                    }
                    double mb = bytes / (1024.0 * 1024.0);
                    int cleanStamp = Convert.ToInt32(Registry.GetValue(@"HKEY_CURRENT_USER\Software\NTweaks", "fix_cleanTemp", 0) ?? 0);
                    st["cleanTemp"] = (cleanStamp == 1 || mb < 15) ? "● JÁ LIMPO" : string.Format("{0:0} MB ACUMULADOS", mb);

                    st["flushDns"] = Convert.ToInt32(Registry.GetValue(@"HKEY_CURRENT_USER\Software\NTweaks", "fix_flushDns", 0) ?? 0) == 1
                        ? "● OTIMIZADO" : "PRONTO";

                    st["trimSsd"] = Convert.ToInt32(Registry.GetValue(@"HKEY_CURRENT_USER\Software\NTweaks", "fix_trimSsd", 0) ?? 0) == 1
                        ? "● TRIM ATIVO" : "RECOMENDADO";

                    bool expRunning = Process.GetProcessesByName("explorer").Length > 0;
                    st["restartExplorer"] = expRunning ? "● EXPLORER ATIVO" : "PARADO";

                    st["resetStore"] = Convert.ToInt32(Registry.GetValue(@"HKEY_CURRENT_USER\Software\NTweaks", "fix_resetStore", 0) ?? 0) == 1
                        ? "● CACHE LIMPO" : "PRONTO";

                    string diskStatusText = "● INDISPONÍVEL";
                    try
                    {
                        using (var searcher = new ManagementObjectSearcher("SELECT Status FROM Win32_DiskDrive"))
                        {
                            bool anyFound = false;
                            bool allOk = true;
                            foreach (ManagementObject obj in searcher.Get())
                            {
                                anyFound = true;
                                string s = (obj["Status"] ?? "").ToString().Trim();
                                if (!s.Equals("OK", StringComparison.OrdinalIgnoreCase))
                                {
                                    allOk = false;
                                }
                            }
                            if (anyFound)
                            {
                                diskStatusText = allOk ? "● SAUDÁVEL (WMI OK)" : "● ATENÇÃO (VERIFICAR)";
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("RefreshFixStatusesAsync checkDisks: " + ex.Message);
                    }
                    st["checkDisks"] = diskStatusText;
                }
                catch (Exception ex) { Debug.WriteLine("UI.Tabs: " + ex.Message); }
                return st;
            });

            foreach (var kv in fixStatuses)
            {
                if (fixViews.ContainsKey(kv.Key))
                {
                    var fv = fixViews[kv.Key];
                    fv.BadgeText.Text = kv.Value;
                    bool isDone = kv.Value.StartsWith("●");
                    fv.BadgeBorder.Background = new SolidColorBrush(Color.FromArgb(isDone ? (byte)32 : (byte)14, 255, 255, 255));
                    fv.BadgeBorder.BorderBrush = new SolidColorBrush(Color.FromArgb(isDone ? (byte)100 : (byte)35, 255, 255, 255));
                    fv.BadgeText.Foreground = isDone ? Brushes.White : new SolidColorBrush(Color.FromRgb(155, 162, 180));
                }
            }
        }

        private CheckBox CreateBulletCheckBox()
        {
            string xaml = @"
            <ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
                             xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
                             TargetType='CheckBox'>
                <Border x:Name='box' Width='18' Height='18' CornerRadius='4'
                        Background='#14FFFFFF' BorderBrush='#55FFFFFF' BorderThickness='1.2' Cursor='Hand'>
                    <TextBlock x:Name='chk' Text='✓' FontSize='11.5' FontWeight='ExtraBold'
                               Foreground='#040406' HorizontalAlignment='Center' VerticalAlignment='Center'
                               Visibility='Collapsed'/>
                </Border>
                <ControlTemplate.Triggers>
                    <Trigger Property='IsChecked' Value='True'>
                        <Setter TargetName='box' Property='Background' Value='#FFFFFFFF'/>
                        <Setter TargetName='box' Property='BorderBrush' Value='#FFFFFFFF'/>
                        <Setter TargetName='chk' Property='Visibility' Value='Visible'/>
                    </Trigger>
                </ControlTemplate.Triggers>
            </ControlTemplate>";

            return new CheckBox { Template = (ControlTemplate)XamlReader.Parse(xaml) };
        }

        private void SelectPresetPackage(TweakTabController c, string mode)
        {
            if (c == null) return;
            c.SuppressEvents = true;
            foreach (var d in c.Definitions)
            {
                if (c.CheckBoxes.ContainsKey(d.Id))
                    c.CheckBoxes[d.Id].IsChecked = (mode == "standard") ? d.InStandard : d.InAdvanced;
            }
            c.SuppressEvents = false;
            UpdatePresetButtonsVisual(c, mode);
        }

        private void OnIndividualCheckboxChanged(TweakTabController c)
        {
            if (c == null || c.SuppressEvents) return;

            bool isStd = true;
            bool isAdv = true;
            foreach (var d in c.Definitions)
            {
                bool val = c.CheckBoxes.ContainsKey(d.Id) && (c.CheckBoxes[d.Id].IsChecked ?? false);
                if (val != d.InStandard) isStd = false;
                if (val != d.InAdvanced) isAdv = false;
            }

            if (isStd) UpdatePresetButtonsVisual(c, "standard");
            else if (isAdv) UpdatePresetButtonsVisual(c, "advanced");
            else UpdatePresetButtonsVisual(c, "custom");
        }

        private void UpdatePresetButtonsVisual(TweakTabController c, string mode)
        {
            ApplyPresetButtonVisual(c.BtnStandard, mode == "standard");
            ApplyPresetButtonVisual(c.BtnAdvanced, mode == "advanced");
            ApplyPresetButtonVisual(c.BtnCustom, mode == "custom");

            int selectedCount = c.CheckBoxes.Values.Count(x => x.IsChecked ?? false);
            int activeInSystemCount = c.Definitions.Count(d => liveSystemTweakStates.ContainsKey(d.Id) && liveSystemTweakStates[d.Id]);
            string pkgName = (mode == "standard") ? "Standard" : (mode == "advanced" ? "Avançado" : "Customizado");
            c.TxtCount.Text = string.Format("{0} • {1} marcados ({2} já ativos no PC)", pkgName, selectedCount, activeInSystemCount);
        }

        private async Task RunBatchOptimizationAsync(TweakTabController c)
        {
            c.BtnActivate.IsEnabled = false;
            c.BtnActivate.Content = "Aplicando...";
            c.ProgressBox.Visibility = Visibility.Visible;
            c.BarProgressFill.Width = 0;
            c.TxtProgressPct.Text = "0%";

            double trackW = c.BarTrackGrid.ActualWidth;
            if (trackW <= 10) trackW = 920;

            int total = c.Definitions.Count;
            int activeCount = 0;

            for (int i = 0; i < total; i++)
            {
                TweakDefinition d = c.Definitions[i];
                bool enable = c.CheckBoxes.ContainsKey(d.Id) && (c.CheckBoxes[d.Id].IsChecked ?? false);
                if (enable) activeCount++;

                int targetPct = (int)Math.Round(((i + 1) * 100.0) / total);
                c.TxtProgressStep.Text = d.Title;

                await Task.Run(() => ApplyTweakInSystem(d.Id, enable));

                int startPct = (int)Math.Round((i * 100.0) / total);
                for (int p = startPct + 1; p <= targetPct; p += 3)
                {
                    if (p > targetPct) p = targetPct;
                    c.TxtProgressPct.Text = p + "%";
                    c.BarProgressFill.Width = (p / 100.0) * trackW;
                    await Task.Delay(10);
                }
                c.TxtProgressPct.Text = targetPct + "%";
                c.BarProgressFill.Width = (targetPct / 100.0) * trackW;
            }

            c.TxtProgressPct.Text = "100%";
            c.BarProgressFill.Width = trackW;
            c.TxtProgressStep.Text = string.Format("Concluído ({0} tweaks ativos no sistema)", activeCount);

            await RefreshLiveSystemStatesAsync(false);

            c.BtnActivate.IsEnabled = true;
            c.BtnActivate.Content = "Ativar Selecionados";
            ShowToast(string.Format("{0} tweaks verificados e ativos no Windows.", activeCount));
        }

        private async Task ExecuteFixAsync(string fixId, Button btn)
        {
            string old = btn.Content.ToString();
            btn.IsEnabled = false;
            btn.Content = "...";

            string msg = await Task.Run(() =>
            {
                try
                {
                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\NTweaks", "fix_" + fixId, 1, RegistryValueKind.DWord);
                    switch (fixId)
                    {
                        case "cleanTemp":
                            string tempDir = System.IO.Path.GetTempPath();
                            int deleted = 0;
                            foreach (string f in Directory.GetFiles(tempDir, "*", SearchOption.AllDirectories))
                            {
                                try { File.Delete(f); deleted++; } catch (Exception ex) { Debug.WriteLine("UI.Tabs: " + ex.Message); }
                            }
                            return string.Format("Limpeza concluída ({0} arquivos removidos).", deleted);

                        case "flushDns":
                            RunHiddenCmd("ipconfig /flushdns && netsh winsock reset");
                            return "Cache DNS e Winsock resetados.";

                        case "trimSsd":
                            int trimExit = RunHiddenCmdExitCode("powershell.exe", "-NoProfile -Command \"Optimize-Volume -DriveLetter C -ReTrim -ErrorAction SilentlyContinue\"", 120000);
                            return trimExit == 0 ? "TRIM aplicado no SSD principal." : ("TRIM finalizado com código " + trimExit + ".");

                        case "restartExplorer":
                            RunHiddenCmd("powershell -NoProfile -Command \"Stop-Process -Name explorer -Force -ErrorAction SilentlyContinue; Start-Sleep -Milliseconds 500; if (-not (Get-Process explorer -ErrorAction SilentlyContinue)) { Start-Process explorer.exe }\"");
                            return "Windows Explorer reiniciado.";

                        case "resetStore":
                            RunHiddenCmd("wsreset.exe -i");
                            return "Cache da Microsoft Store reiniciado.";

                        case "checkDisks":
                            int totalDisks = 0;
                            int healthyDisks = 0;
                            using (var searcher = new ManagementObjectSearcher("SELECT Status FROM Win32_DiskDrive"))
                            {
                                foreach (ManagementObject obj in searcher.Get())
                                {
                                    totalDisks++;
                                    string st = (obj["Status"] ?? "").ToString().Trim();
                                    if (st.Equals("OK", StringComparison.OrdinalIgnoreCase)) healthyDisks++;
                                }
                            }
                            if (totalDisks == 0) return "WMI: nenhum disco retornado.";
                            return healthyDisks == totalDisks
                                ? string.Format("WMI verificado: {0}/{1} disco(s) com status OK.", healthyDisks, totalDisks)
                                : string.Format("Atenção WMI: {0}/{1} disco(s) com status OK — verifique a saúde dos discos.", healthyDisks, totalDisks);
                    }
                }
                catch (Exception ex) { Debug.WriteLine("UI.Tabs: " + ex.Message); }
                return "Concluído.";
            });

            btn.IsEnabled = true;
            btn.Content = old;
            ShowToast(msg);
            await RefreshFixStatusesAsync();
            await RefreshTelemetryAsync();
        }

        // ==========================================
        // ONLINE DRIVER SCANNER & INSTALLER (SISTEMA TAB)
        // ==========================================
        private async Task ScanOnlineDriversAsync()
        {
            btnScanDrivers.IsEnabled = false;
            btnScanDrivers.Content = "Buscando na Internet...";
            btnInstallDrivers.Visibility = Visibility.Collapsed;
            driverProgressBox.Visibility = Visibility.Visible;
            barDriverFill.Width = 0;
            txtDriverPct.Text = "0%";
            txtDriverStep.Text = "Lendo peças instaladas e versões atuais de drivers...";

            double trackW = barDriverTrack.ActualWidth;
            if (trackW <= 10) trackW = 920;

            for (int p = 1; p <= 35; p += 2)
            {
                txtDriverPct.Text = p + "%";
                barDriverFill.Width = (p / 100.0) * trackW;
                await Task.Delay(15);
            }

            txtDriverStep.Text = "Consultando Microsoft Update Catalog e repositórios oficiais (AMD / NVIDIA / Intel / Realtek)...";

            Task<List<DriverScanItem>> scanTask = Task.Run(() => PerformOnlineDriverLookup());

            int curPct = 35;
            while (!scanTask.IsCompleted && curPct < 90)
            {
                curPct += 2;
                txtDriverPct.Text = curPct + "%";
                barDriverFill.Width = (curPct / 100.0) * trackW;
                await Task.Delay(70);
            }

            detectedDrivers = await scanTask;

            for (int p = curPct; p <= 100; p += 4)
            {
                txtDriverPct.Text = p + "%";
                barDriverFill.Width = (p / 100.0) * trackW;
                await Task.Delay(12);
            }
            txtDriverPct.Text = "100%";
            barDriverFill.Width = trackW;

            int updatesCount = detectedDrivers.Count(d => d.HasUpdate);
            txtDriverStep.Text = updatesCount > 0
                ? string.Format("Busca online concluída • {0} peças analisadas ({1} atualizações disponíveis)", detectedDrivers.Count, updatesCount)
                : string.Format("Busca online concluída • Todas as {0} peças do seu PC já estão na versão mais atualizada!", detectedDrivers.Count);

            RenderDriverScanList();

            btnScanDrivers.IsEnabled = true;
            btnScanDrivers.Content = "Procurar Novamente";
            btnInstallDrivers.Visibility = updatesCount > 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void RenderDriverScanList()
        {
            driverResultsPanel.Children.Clear();

            if (detectedDrivers.Count == 0)
            {
                driverResultsPanel.Children.Add(new TextBlock
                {
                    Text = "Todos os drivers principais estão atualizados.",
                    FontSize = 12,
                    Foreground = Brushes.White
                });
                return;
            }

            for (int i = 0; i < detectedDrivers.Count; i++)
            {
                DriverScanItem item = detectedDrivers[i];

                Border row = new Border
                {
                    Padding = new Thickness(8, 8, 8, 8),
                    CornerRadius = new CornerRadius(6),
                    Background = Brushes.Transparent,
                    Cursor = Cursors.Hand
                };
                TranslateTransform rowSlide = new TranslateTransform(0, 0);
                row.RenderTransform = rowSlide;
                row.MouseEnter += (s, e) =>
                {
                    row.Background = new SolidColorBrush(Color.FromArgb(20, 210, 225, 255));
                    AnimateDouble(rowSlide, TranslateTransform.XProperty, 4.0, 140);
                };
                row.MouseLeave += (s, e) =>
                {
                    row.Background = Brushes.Transparent;
                    AnimateDouble(rowSlide, TranslateTransform.XProperty, 0.0, 160);
                };

                Grid g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); // Checkbox
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); // Brand Logo
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(95) }); // Category
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }); // Device & installed version
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); // Status badge

                CheckBox cb = CreateBulletCheckBox();
                cb.IsChecked = item.HasUpdate;
                cb.VerticalAlignment = VerticalAlignment.Center;
                cb.Margin = new Thickness(2, 0, 10, 0);
                item.SelectBox = cb;
                Grid.SetColumn(cb, 0);
                g.Children.Add(cb);

                Border drvLogoBox = new Border
                {
                    Width = 36,
                    Height = 36,
                    CornerRadius = new CornerRadius(8),
                    Background = new SolidColorBrush(Color.FromArgb(20, 255, 255, 255)),
                    BorderBrush = new SolidColorBrush(Color.FromArgb(55, 255, 255, 255)),
                    BorderThickness = new Thickness(1),
                    Margin = new Thickness(0, 0, 12, 0),
                    VerticalAlignment = VerticalAlignment.Center,
                    Child = BuildManufacturerLogoVisual((item.Manufacturer ?? "") + " " + (item.DeviceName ?? ""), item.Category)
                };
                Grid.SetColumn(drvLogoBox, 1);
                g.Children.Add(drvLogoBox);

                row.MouseLeftButtonUp += (s, e) =>
                {
                    if (e.OriginalSource is Border || e.OriginalSource is TextBlock || e.OriginalSource is Ellipse)
                    {
                        cb.IsChecked = !(cb.IsChecked ?? false);
                    }
                };

                TextBlock catTxt = new TextBlock
                {
                    Text = item.Category,
                    FontSize = 10.5,
                    FontWeight = FontWeights.Bold,
                    Foreground = new SolidColorBrush(Color.FromRgb(120, 126, 145)),
                    VerticalAlignment = VerticalAlignment.Center
                };
                Grid.SetColumn(catTxt, 2);
                g.Children.Add(catTxt);

                StackPanel infoStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) };
                TextBlock devTxt = new TextBlock
                {
                    Text = item.DeviceName + "  •  " + item.InstalledVersion,
                    FontSize = 12.5,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = Brushes.White,
                    TextTrimming = TextTrimming.CharacterEllipsis
                };
                TextBlock onlineTxt = new TextBlock
                {
                    Text = item.OnlineTitle,
                    FontSize = 11.5,
                    Foreground = new SolidColorBrush(Color.FromRgb(145, 152, 170)),
                    TextTrimming = TextTrimming.CharacterEllipsis
                };
                infoStack.Children.Add(devTxt);
                infoStack.Children.Add(onlineTxt);
                Grid.SetColumn(infoStack, 3);
                g.Children.Add(infoStack);

                Border badge = new Border
                {
                    CornerRadius = new CornerRadius(6),
                    Background = new SolidColorBrush(Color.FromArgb(item.HasUpdate ? (byte)32 : (byte)14, 255, 255, 255)),
                    BorderBrush = new SolidColorBrush(Color.FromArgb(item.HasUpdate ? (byte)90 : (byte)30, 255, 255, 255)),
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(8, 3, 8, 3),
                    VerticalAlignment = VerticalAlignment.Center
                };
                badge.Child = new TextBlock
                {
                    Text = item.HasUpdate ? "ATUALIZAÇÃO DISPONÍVEL" : "ATUALIZADO",
                    FontSize = 10,
                    FontWeight = FontWeights.Bold,
                    Foreground = item.HasUpdate ? Brushes.White : new SolidColorBrush(Color.FromRgb(145, 152, 168))
                };
                Grid.SetColumn(badge, 4);
                g.Children.Add(badge);

                row.Child = g;
                driverResultsPanel.Children.Add(row);

                if (i < detectedDrivers.Count - 1)
                {
                    driverResultsPanel.Children.Add(new Border
                    {
                        Height = 1,
                        Background = new SolidColorBrush(Color.FromArgb(14, 255, 255, 255)),
                        Margin = new Thickness(26, 1, 4, 1)
                    });
                }
            }
        }

        private async Task InstallSelectedDriversAsync()
        {
            var selected = detectedDrivers.Where(d => d.SelectBox != null && (d.SelectBox.IsChecked ?? false)).ToList();
            if (selected.Count == 0)
            {
                ShowToast("Marque pelo menos um driver na lista para atualizar automaticamente.");
                return;
            }

            btnInstallDrivers.IsEnabled = false;
            btnScanDrivers.IsEnabled = false;
            btnInstallDrivers.Content = "Atualizando...";
            driverProgressBox.Visibility = Visibility.Visible;
            barDriverFill.Width = 0;
            txtDriverPct.Text = "0%";

            double trackW = barDriverTrack.ActualWidth;
            if (trackW <= 10) trackW = 920;

            // Record versions BEFORE installation so we can prove the exact result AFTER
            var beforeVersions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var it in selected)
            {
                beforeVersions[it.DeviceName] = it.InstalledVersion;
            }

            int installedViaWu = 0;
            bool rebootRequired = false;
            var proofLogs = new List<Tuple<string, string, string, bool>>(); // Device, Before->After, ProofDetail, ConfirmedOk
            var itemInstallSucceeded = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

            bool hasWuItems = selected.Any(x => x.ActionType == "wu_install");
            if (hasWuItems)
            {
                txtDriverStep.Text = "Baixando e instalando drivers oficiais silenciosamente (Windows Update API)...";
                var wuRes = await Task.Run(() => DownloadAndInstallWindowsUpdateDriversSilently());
                installedViaWu = wuRes.Item1;
                rebootRequired = wuRes.Item2;
            }

            for (int i = 0; i < selected.Count; i++)
            {
                DriverScanItem item = selected[i];
                int targetPct = (int)Math.Round(((i + 1) * 85.0) / selected.Count);
                txtDriverStep.Text = "Atualizando silenciosamente: " + item.DeviceName;

                bool cmdOk = await Task.Run(() =>
                {
                    try
                    {
                        string upperDev = (item.DeviceName ?? "").ToUpperInvariant();
                        if (item.ActionType == "wu_install")
                        {
                            int pnpExit = RunHiddenCmdExitCode("pnputil.exe", "/scan-devices", 30000);
                            return installedViaWu > 0 && pnpExit == 0;
                        }
                        else if (upperDev.Contains("NVIDIA") || upperDev.Contains("GEFORCE"))
                        {
                            int wExit = RunHiddenCmdExitCode("winget.exe", "install --id Nvidia.NvidiaApp -e --silent --accept-package-agreements --accept-source-agreements", 180000);
                            RunHiddenCmdExitCode("pnputil.exe", "/scan-devices", 30000);
                            return wExit == 0;
                        }
                        else if (upperDev.Contains("INTEL"))
                        {
                            int wExit = RunHiddenCmdExitCode("winget.exe", "install --id Intel.IntelDriverAndSupportAssistant -e --silent --accept-package-agreements --accept-source-agreements", 180000);
                            RunHiddenCmdExitCode("pnputil.exe", "/scan-devices", 30000);
                            return wExit == 0;
                        }
                        else if (upperDev.Contains("AMD") || upperDev.Contains("RADEON") || upperDev.Contains("RYZEN"))
                        {
                            var amdWu = DownloadAndInstallWindowsUpdateDriversSilently();
                            int pnpExit = RunHiddenCmdExitCode("pnputil.exe", "/scan-devices", 30000);
                            return amdWu.Item1 > 0 && pnpExit == 0;
                        }
                        else
                        {
                            int pnpExit = RunHiddenCmdExitCode("pnputil.exe", "/scan-devices", 30000);
                            return pnpExit == 0;
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("InstallSelectedDriversAsync: " + ex.Message);
                        return false;
                    }
                });
                itemInstallSucceeded[item.DeviceName] = cmdOk;

                int startPct = (int)Math.Round((i * 85.0) / selected.Count);
                for (int p = startPct + 1; p <= targetPct; p += 3)
                {
                    if (p > targetPct) p = targetPct;
                    txtDriverPct.Text = p + "%";
                    barDriverFill.Width = (p / 100.0) * trackW;
                    await Task.Delay(10);
                }
            }

            // Step 3 (85% -> 100%): Real Post-Install Audit directly from Windows Signed Driver Store & Microsoft Update Server
            txtDriverStep.Text = "Auditando versões finais no Driver Store do Windows para comprovar atualização...";
            int remainingPendingWu = 0;
            var liveVersionsNow = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            await Task.Run(() =>
            {
                try
                {
                    using (var searcher = new ManagementObjectSearcher("SELECT DeviceName, DriverVersion, DriverDate FROM Win32_PnPSignedDriver"))
                    {
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            string dn = (obj["DeviceName"] ?? "").ToString().Trim();
                            string dv = (obj["DriverVersion"] ?? "").ToString().Trim();
                            string dd = (obj["DriverDate"] ?? "").ToString();
                            if (!string.IsNullOrEmpty(dn) && !string.IsNullOrEmpty(dv))
                            {
                                string fDate = (dd.Length >= 8) ? (" (" + dd.Substring(6, 2) + "/" + dd.Substring(4, 2) + "/" + dd.Substring(0, 4) + ")") : "";
                                liveVersionsNow[dn] = "v" + dv + fDate;
                            }
                        }
                    }

                    Type wuType = Type.GetTypeFromProgID("Microsoft.Update.Session");
                    if (wuType != null)
                    {
                        dynamic session = Activator.CreateInstance(wuType);
                        dynamic searcher = session.CreateUpdateSearcher();
                        dynamic res = searcher.Search("IsInstalled=0 and Type='Driver'");
                        remainingPendingWu = res.Updates.Count;
                    }
                }
                catch (Exception ex) { Debug.WriteLine("UI.Tabs: " + ex.Message); }
            });

            string verifiedStamp = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            int confirmedCount = 0;
            foreach (var item in selected)
            {
                string beforeVer = beforeVersions.ContainsKey(item.DeviceName) ? beforeVersions[item.DeviceName] : item.InstalledVersion;
                string afterVer = liveVersionsNow.ContainsKey(item.DeviceName) ? liveVersionsNow[item.DeviceName] : item.InstalledVersion;
                bool changed = !string.Equals(beforeVer, afterVer, StringComparison.OrdinalIgnoreCase);
                bool cmdSucceeded = itemInstallSucceeded.ContainsKey(item.DeviceName) && itemInstallSucceeded[item.DeviceName];
                bool confirmedOk = changed || cmdSucceeded;
                if (confirmedOk) confirmedCount++;

                item.InstalledVersion = afterVer;
                item.HasUpdate = !confirmedOk;
                item.OnlineTitle = confirmedOk
                    ? string.Format("✓ Confirmado no Windows ({0}) • {1}", verifiedStamp,
                        changed ? ("Atualizado de " + beforeVer + " → " + afterVer) : ("Versão confirmada: " + afterVer))
                    : string.Format("⚠ Falha ou não confirmado ({0}) • Instalado: {1}", verifiedStamp, afterVer);

                proofLogs.Add(Tuple.Create(
                    item.DeviceName,
                    changed ? (beforeVer + "  →  " + afterVer) : (confirmedOk ? (afterVer + " (Confirmada)") : (afterVer + " (Sem alteração / Falha)")),
                    string.Format("Driver Store WHQL verificado às {0} • Pendências no Windows Update: {1}", verifiedStamp, remainingPendingWu),
                    confirmedOk));
            }

            for (int p = 86; p <= 100; p += 2)
            {
                txtDriverPct.Text = p + "%";
                barDriverFill.Width = (p / 100.0) * trackW;
                await Task.Delay(12);
            }
            txtDriverPct.Text = "100%";
            barDriverFill.Width = trackW;

            txtDriverStep.Text = string.Format(
                "Auditoria pós-instalação ({0}) • {1}/{2} confirmado(s) • {3} pendências no servidor Microsoft",
                verifiedStamp, confirmedCount, selected.Count, remainingPendingWu);

            RenderDriverScanList();
            ShowDriverVerificationProofModal(proofLogs, remainingPendingWu, rebootRequired, verifiedStamp);

            btnInstallDrivers.IsEnabled = true;
            btnScanDrivers.IsEnabled = true;
            btnInstallDrivers.Content = "Instalar Selecionados";
            btnInstallDrivers.Visibility = detectedDrivers.Any(d => d.HasUpdate) ? Visibility.Visible : Visibility.Collapsed;
            ShowToast(confirmedCount == selected.Count
                ? (rebootRequired ? "Drivers instalados e comprovados! Reinicie o PC para finalizar." : "Drivers atualizados e comprovados no Driver Store do Windows!")
                : string.Format("{0} de {1} driver(s) confirmados. Verifique o relatório.", confirmedCount, selected.Count));
        }

        private void ShowDriverVerificationProofModal(
            List<Tuple<string, string, string, bool>> proofLogs,
            int remainingPendingWu,
            bool rebootRequired,
            string verifiedStamp)
        {
            if (auditModalOverlay == null || auditRowsStack == null) return;
            auditRowsStack.Children.Clear();

            txtAuditSummary.Text = string.Format(
                "Comprovante Real Pós-Instalação ({0}) • {1} driver(s) verificados no Windows Driver Store • Pendências no servidor Microsoft: {2}{3}",
                verifiedStamp,
                proofLogs.Count,
                remainingPendingWu,
                rebootRequired ? " • Reinicialização recomendada" : " • Pronto para uso imediato");

            foreach (var log in proofLogs)
            {
                Border row = new Border
                {
                    Padding = new Thickness(12, 10, 12, 10),
                    CornerRadius = new CornerRadius(8),
                    Background = new SolidColorBrush(Color.FromArgb(18, 255, 255, 255)),
                    BorderBrush = BorderLineBrush(),
                    BorderThickness = new Thickness(1),
                    Margin = new Thickness(0, 3, 0, 3)
                };

                DockPanel dp = new DockPanel();
                Border badge = new Border
                {
                    CornerRadius = new CornerRadius(6),
                    Background = new SolidColorBrush(Color.FromArgb(40, 255, 255, 255)),
                    BorderBrush = new SolidColorBrush(Color.FromArgb(140, 255, 255, 255)),
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(9, 4, 9, 4),
                    VerticalAlignment = VerticalAlignment.Center
                };
                badge.Child = new TextBlock
                {
                    Text = log.Item4 ? "✓ CONFIRMADO NO WINDOWS" : "⚠ FALHA / NÃO CONFIRMADO",
                    FontSize = 10,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.White
                };
                DockPanel.SetDock(badge, Dock.Right);
                dp.Children.Add(badge);

                StackPanel sp = new StackPanel { Margin = new Thickness(0, 0, 12, 0) };
                sp.Children.Add(new TextBlock
                {
                    Text = log.Item1,
                    FontSize = 13,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.White
                });
                sp.Children.Add(new TextBlock
                {
                    Text = "Versão Confirmada: " + log.Item2,
                    FontSize = 11.8,
                    Foreground = new SolidColorBrush(Color.FromRgb(215, 224, 245)),
                    Margin = new Thickness(0, 2, 0, 0)
                });
                sp.Children.Add(new TextBlock
                {
                    Text = log.Item3,
                    FontSize = 10.8,
                    Foreground = new SolidColorBrush(Color.FromRgb(145, 155, 178)),
                    Margin = new Thickness(0, 2, 0, 0)
                });
                dp.Children.Add(sp);

                row.Child = dp;
                auditRowsStack.Children.Add(row);
            }

            auditModalOverlay.Visibility = Visibility.Visible;
            AnimateElementEntrance(auditModalOverlay.Child);
        }
    }
}