using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace LunarHubApp
{
    public partial class LunarWindow
    {
        private Border BuildSplashOverlay()
        {
            Border overlay = new Border
            {
                Background = BrDotMatrixCanvas(),
                CornerRadius = new CornerRadius(0, 0, 16, 16),
                ClipToBounds = true
            };

            Grid splashRoot = new Grid();

            // Subtle Electric Azure atmospheric halo centered behind the prism
            Ellipse backdropHalo = new Ellipse
            {
                Width = 420,
                Height = 420,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                IsHitTestVisible = false
            };
            RadialGradientBrush bgHaloBrush = new RadialGradientBrush();
            bgHaloBrush.GradientStops.Add(new GradientStop(Color.FromArgb(26, 14, 165, 233), 0.0));
            bgHaloBrush.GradientStops.Add(new GradientStop(Color.FromArgb(8, 0, 144, 255), 0.55));
            bgHaloBrush.GradientStops.Add(new GradientStop(Color.FromArgb(0, 0, 0, 0), 1.0));
            bgHaloBrush.Freeze();
            backdropHalo.Fill = bgHaloBrush;
            splashRoot.Children.Add(backdropHalo);

            StackPanel center = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                Width = 400
            };

            // Geometric N Prism Stage (168x168)
            Grid prismStage = new Grid
            {
                Width = 168,
                Height = 168,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 18)
            };

            splashCoronaHalo = new Ellipse
            {
                Width = 158,
                Height = 158,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Opacity = 0.45
            };
            RadialGradientBrush coronaGrad = new RadialGradientBrush();
            coronaGrad.GradientStops.Add(new GradientStop(Color.FromArgb(95, 14, 165, 233), 0.0));
            coronaGrad.GradientStops.Add(new GradientStop(Color.FromArgb(30, 0, 144, 255), 0.55));
            coronaGrad.GradientStops.Add(new GradientStop(Color.FromArgb(0, 0, 0, 0), 1.0));
            coronaGrad.Freeze();
            splashCoronaHalo.Fill = coronaGrad;
            prismStage.Children.Add(splashCoronaHalo);

            // Outer Counter-Rotating Dashed Precision Ring
            splashRingOuterRot = new RotateTransform(0, 84, 84);
            Canvas outerRingCanvas = new Canvas
            {
                Width = 168,
                Height = 168,
                RenderTransform = splashRingOuterRot
            };
            Ellipse outerRing = new Ellipse
            {
                Width = 152,
                Height = 152,
                Stroke = BorderLineBrush(),
                StrokeThickness = 1.2,
                StrokeDashArray = new DoubleCollection { 4, 6 }
            };
            Canvas.SetLeft(outerRing, 8);
            Canvas.SetTop(outerRing, 8);
            outerRingCanvas.Children.Add(outerRing);

            Ellipse outerSat = new Ellipse { Width = 6, Height = 6, Fill = BrAzure() };
            Canvas.SetLeft(outerSat, 81);
            Canvas.SetTop(outerSat, 5);
            outerRingCanvas.Children.Add(outerSat);
            prismStage.Children.Add(outerRingCanvas);

            // Inner Clockwise Rotating Azure Arc Ring
            splashRingInnerRot = new RotateTransform(0, 84, 84);
            Canvas innerRingCanvas = new Canvas
            {
                Width = 168,
                Height = 168,
                RenderTransform = splashRingInnerRot
            };
            Ellipse innerRing = new Ellipse
            {
                Width = 114,
                Height = 114,
                Stroke = BrAzureBorder(),
                StrokeThickness = 1.4
            };
            Canvas.SetLeft(innerRing, 27);
            Canvas.SetTop(innerRing, 27);
            innerRingCanvas.Children.Add(innerRing);

            Ellipse sat1 = new Ellipse { Width = 5, Height = 5, Fill = BrTextPrimary() };
            Canvas.SetLeft(sat1, 138.5);
            Canvas.SetTop(sat1, 81.5);
            innerRingCanvas.Children.Add(sat1);
            prismStage.Children.Add(innerRingCanvas);

            // Center Obsidian Disc + Geometric N Prism Mark
            Border coreDisc = new Border
            {
                Width = 76,
                Height = 76,
                CornerRadius = new CornerRadius(38),
                Background = BrSurfacePanel(),
                BorderBrush = BrAzureBorder(),
                BorderThickness = new Thickness(1.2),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            coreDisc.Effect = new DropShadowEffect { Color = Color.FromRgb(14, 165, 233), BlurRadius = 18, ShadowDepth = 0, Opacity = 0.35 };

            prismStageCanvas = new Canvas
            {
                Width = 36,
                Height = 36,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            Canvas prismMark = BuildNPrismVectorMark(36);
            prismStageCanvas.Children.Add(prismMark);
            coreDisc.Child = prismStageCanvas;
            prismStage.Children.Add(coreDisc);

            center.Children.Add(prismStage);

            TextBlock brandTitle = new TextBlock
            {
                Text = "N  T  W  E  A  K  S",
                FontSize = 18,
                FontWeight = FontWeights.ExtraBold,
                Foreground = BrTextPrimary(),
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 6)
            };
            center.Children.Add(brandTitle);

            txtMoonPhaseName = new TextBlock
            {
                Text = "Identificando hardware e sensores...",
                FontSize = 12,
                FontWeight = FontWeights.Medium,
                Foreground = BrTextSecondary(),
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 20)
            };
            center.Children.Add(txtMoonPhaseName);

            // Sleek Electric Azure Progress Bar (320px)
            Border trackBg = new Border
            {
                Width = 320,
                Height = 6,
                CornerRadius = new CornerRadius(3),
                Background = BrSurfacePanel(),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(1),
                HorizontalAlignment = HorizontalAlignment.Center
            };
            barSplashFill = new Border
            {
                Height = 4,
                Width = 0,
                CornerRadius = new CornerRadius(2),
                HorizontalAlignment = HorizontalAlignment.Left,
                Background = BrAzureGrad()
            };
            trackBg.Child = barSplashFill;
            center.Children.Add(trackBg);

            txtSplashPct = new TextBlock
            {
                Text = "0%",
                FontSize = 12,
                FontFamily = FontMono,
                FontWeight = FontWeights.Bold,
                Foreground = BrAzure(),
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 10, 0, 0)
            };
            center.Children.Add(txtSplashPct);

            splashRoot.Children.Add(center);
            overlay.Child = splashRoot;
            return overlay;
        }

        private async Task RunStartupIdentificationAsync()
        {
            Task<HardwareSnapshot> hwTask = Task.Run(() => CollectHardwareSnapshot());

            Stopwatch sw = Stopwatch.StartNew();
            double totalDurationSec = 1.35;

            while (true)
            {
                double t = Math.Min(1.0, sw.Elapsed.TotalSeconds / totalDurationSec);
                double eased = t < 0.5 ? 2.0 * t * t : 1.0 - Math.Pow(-2.0 * t + 2.0, 2.0) / 2.0;
                int pct = (int)Math.Round(eased * 100.0);

                if (splashRingInnerRot != null) splashRingInnerRot.Angle = sw.Elapsed.TotalSeconds * 75.0;
                if (splashRingOuterRot != null) splashRingOuterRot.Angle = -sw.Elapsed.TotalSeconds * 42.0;

                if (splashCoronaHalo != null)
                    splashCoronaHalo.Opacity = 0.35 + (eased * 0.45) + Math.Sin(sw.Elapsed.TotalSeconds * 5.0) * 0.06;

                barSplashFill.Width = Math.Max(0, eased * 318.0);
                txtSplashPct.Text = pct + "%";

                if (t >= 1.0) break;
                await Task.Delay(10);
            }

            currentSnap = await hwTask;
            ConfigureDetectedSystem(currentSnap);
            await RefreshLiveSystemStatesAsync(true);

            mainLayerGrid.Opacity = 0.0;
            mainLayerGrid.Visibility = Visibility.Visible;

            ScaleTransform splashZoom = new ScaleTransform(1.0, 1.0);
            splashOverlay.RenderTransformOrigin = new Point(0.5, 0.5);
            splashOverlay.RenderTransform = splashZoom;

            AnimateDouble(splashZoom, ScaleTransform.ScaleXProperty, 1.05, 280);
            AnimateDouble(splashZoom, ScaleTransform.ScaleYProperty, 1.05, 280);
            AnimateDouble(splashOverlay, UIElement.OpacityProperty, 0.0, 280);
            AnimateElementEntrance(mainLayerGrid);

            await Task.Delay(260);
            splashOverlay.Visibility = Visibility.Collapsed;

            popupOverlay.Visibility = Visibility.Visible;
            popupOverlay.Opacity = 0.0;
            AnimateDouble(popupOverlay, UIElement.OpacityProperty, 1.0, 220);
            AnimateElementEntrance(popupOverlay.Child);

            telemetryTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
            telemetryTimer.Tick += async (ts, te) => await RefreshTelemetryAsync();
            telemetryTimer.Start();

            // Pre-load SMART Disk health count in background for the left rail badge
            var _preloadSmart = RefreshSmartDisksAsync(false);
        }

        // ==========================================
        // SYSTEM IDENTIFIED POPUP (NOTEBOOK vs PC)
        // ==========================================
        private Border BuildSystemPopup()
        {
            Border backdrop = new Border
            {
                Background = FreezeBrush(215, 10, 10, 12),
                CornerRadius = new CornerRadius(0, 0, 16, 16),
                Visibility = Visibility.Collapsed
            };

            Border card = new Border
            {
                Width = 440,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                CornerRadius = new CornerRadius(16),
                Background = BrSurfacePanel(),
                BorderBrush = BrBentoRimBorder(),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(26, 24, 26, 24),
                ClipToBounds = true
            };
            card.Effect = new DropShadowEffect { Color = Colors.Black, BlurRadius = 28, ShadowDepth = 4, Opacity = 0.9 };

            StackPanel sp = new StackPanel();

            Border badgePill = new Border
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                CornerRadius = new CornerRadius(12),
                Background = BrAzureSubtle(),
                BorderBrush = BrAzureBorder(),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(12, 4, 12, 4),
                Margin = new Thickness(0, 0, 0, 12)
            };
            badgePill.Child = new TextBlock
            {
                Text = "● DETECÇÃO DE HARDWARE CONCLUÍDA",
                FontSize = 10,
                FontFamily = FontMono,
                FontWeight = FontWeights.Bold,
                Foreground = BrAzure()
            };
            sp.Children.Add(badgePill);

            txtPopupType = new TextBlock
            {
                Text = "PC Desktop Identificado",
                FontSize = 20,
                FontWeight = FontWeights.Bold,
                Foreground = BrTextPrimary(),
                HorizontalAlignment = HorizontalAlignment.Center,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap
            };
            sp.Children.Add(txtPopupType);

            Border infoWell = CreateInnerWell(12);
            infoWell.Margin = new Thickness(0, 14, 0, 20);
            StackPanel wellSp = new StackPanel();
            txtPopupModel = new TextBlock
            {
                Text = "Modelo",
                FontSize = 13.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = BrTextPrimary(),
                HorizontalAlignment = HorizontalAlignment.Center,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 4)
            };
            txtPopupOs = new TextBlock
            {
                Text = "Windows",
                FontSize = 11.5,
                FontFamily = FontMono,
                Foreground = BrTextSecondary(),
                HorizontalAlignment = HorizontalAlignment.Center,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                LineHeight = 18
            };
            wellSp.Children.Add(txtPopupModel);
            wellSp.Children.Add(txtPopupOs);
            infoWell.Child = wellSp;
            sp.Children.Add(infoWell);

            Button btnOk = CreateActionButton("Continuar");
            btnOk.Height = 38;
            btnOk.Click += (s, e) => popupOverlay.Visibility = Visibility.Collapsed;
            sp.Children.Add(btnOk);

            card.Child = sp;
            backdrop.Child = card;
            return backdrop;
        }

        // ==========================================
        // CONFIGURE DETECTED SYSTEM
        // ==========================================
        private void ConfigureDetectedSystem(HardwareSnapshot snap)
        {
            string model = snap.GetCleanModel();
            string winLabel = snap.GetWindowsLabel();

            txtSysDevice.Text = (snap.IsNotebook ? "Notebook · " : "PC · ") + model;
            txtSysOs.Text = winLabel;
            if (txtSysLiveTelemetry != null)
            {
                txtSysLiveTelemetry.Text = string.Format("CPU {0}% · RAM {1:0.0}/{2:0} GB",
                    snap.CpuLoad, snap.RamUsedGB, snap.RamTotalGB);
            }

            txtPopupType.Text = snap.IsNotebook ? "Notebook Identificado" : "PC Desktop Identificado";
            txtPopupModel.Text = model;
            txtPopupOs.Text = winLabel + "\nEstados reais de Tweaks verificados";

            if (txtNavTweaksLabel != null)
                txtNavTweaksLabel.Text = snap.IsNotebook ? "Tweaks Notebook" : "Tweaks PC";
            if (txtNavWindowsLabel != null)
                txtNavWindowsLabel.Text = snap.IsWin11 ? "Windows 11" : "Windows 10";

            UpdateHardwareTab(snap, true);
            RefreshBackupVaultStatus();

            tweaksHostGrid.Children.Clear();
            var hwDefs = snap.IsNotebook ? GetNotebookTweaks() : GetDesktopTweaks();
            tweaksHostGrid.Children.Add(BuildBulletTweakView(hwDefs, out hwTweaksCtrl));

            windowsHostGrid.Children.Clear();
            var winDefs = GetWindowsChrisTitusTweaks(snap);
            windowsHostGrid.Children.Add(BuildBulletTweakView(winDefs, out winTweaksCtrl));

            coolingHostGrid.Children.Clear();
            var coolDefs = GetCoolingThermalTweaks(snap);
            coolingHostGrid.Children.Add(BuildCoolingTabPanel(coolDefs, out coolingTweaksCtrl));
        }
    }
}
