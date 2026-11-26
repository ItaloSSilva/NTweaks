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
                Background = GameThemeBackdropGrad(),
                CornerRadius = new CornerRadius(0, 0, 16, 16),
                ClipToBounds = true
            };

            Grid splashRoot = new Grid();

            // Subtle Ambient Stars + Shooting Star Streaks on Splash Backdrop
            Canvas splashSky = new Canvas { IsHitTestVisible = false };
            Random rng = new Random(77);
            for (int i = 0; i < 46; i++)
            {
                double sz = (i % 6 == 0) ? 2.5 : 1.4;
                Ellipse st = new Ellipse
                {
                    Width = sz,
                    Height = sz,
                    Fill = new SolidColorBrush(Color.FromArgb((byte)rng.Next(45, 160), 235, 242, 255))
                };
                Canvas.SetLeft(st, rng.Next(20, 1020));
                Canvas.SetTop(st, rng.Next(20, 680));
                splashSky.Children.Add(st);
            }

            // Diagonal Shooting Star Streaks
            Line streak1 = new Line
            {
                X1 = 120, Y1 = 110, X2 = 230, Y2 = 175,
                Stroke = new LinearGradientBrush(Color.FromArgb(0, 255, 255, 255), Color.FromArgb(90, 235, 245, 255), 0),
                StrokeThickness = 1.2
            };
            Line streak2 = new Line
            {
                X1 = 890, Y1 = 95, X2 = 770, Y2 = 165,
                Stroke = new LinearGradientBrush(Color.FromArgb(0, 255, 255, 255), Color.FromArgb(80, 220, 235, 255), 0),
                StrokeThickness = 1.1
            };
            splashSky.Children.Add(streak1);
            splashSky.Children.Add(streak2);
            splashRoot.Children.Add(splashSky);

            StackPanel center = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                Width = 420
            };

            // Astrolabe Moon Stage (220x220) with Corona Halo + Dual Counter-Rotating Orbital Rings + Moon Canvas
            Grid astrolabeStage = new Grid
            {
                Width = 220,
                Height = 220,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 14)
            };

            // 1. Pulsing Eclipse Corona Halo behind the Moon
            splashCoronaHalo = new Ellipse
            {
                Width = 210,
                Height = 210,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Opacity = 0.45
            };
            RadialGradientBrush coronaGrad = new RadialGradientBrush();
            coronaGrad.GradientStops.Add(new GradientStop(Color.FromArgb(135, 225, 238, 255), 0.0));
            coronaGrad.GradientStops.Add(new GradientStop(Color.FromArgb(55, 130, 165, 255), 0.48));
            coronaGrad.GradientStops.Add(new GradientStop(Color.FromArgb(0, 0, 0, 0), 1.0));
            splashCoronaHalo.Fill = coronaGrad;
            astrolabeStage.Children.Add(splashCoronaHalo);

            // 2. Outer Counter-Rotating Dashed Astrolabe Ring
            splashRingOuterRot = new RotateTransform(0, 110, 110);
            Canvas outerRingCanvas = new Canvas
            {
                Width = 220,
                Height = 220,
                RenderTransform = splashRingOuterRot
            };
            Ellipse outerRing = new Ellipse
            {
                Width = 196,
                Height = 196,
                Stroke = new SolidColorBrush(Color.FromArgb(55, 210, 226, 255)),
                StrokeThickness = 1.1,
                StrokeDashArray = new DoubleCollection { 4, 6 }
            };
            Canvas.SetLeft(outerRing, 12);
            Canvas.SetTop(outerRing, 12);
            outerRingCanvas.Children.Add(outerRing);

            // Orbiting star satellite on outer ring
            Ellipse outerStar = new Ellipse
            {
                Width = 6,
                Height = 6,
                Fill = Brushes.White
            };
            outerStar.Effect = new DropShadowEffect { Color = Colors.White, BlurRadius = 10, ShadowDepth = 0, Opacity = 0.9 };
            Canvas.SetLeft(outerStar, 107);
            Canvas.SetTop(outerStar, 9);
            outerRingCanvas.Children.Add(outerStar);
            astrolabeStage.Children.Add(outerRingCanvas);

            // 3. Inner Clockwise Rotating Astrolabe Ring with 2 Satellite Nodes
            splashRingInnerRot = new RotateTransform(0, 110, 110);
            Canvas innerRingCanvas = new Canvas
            {
                Width = 220,
                Height = 220,
                RenderTransform = splashRingInnerRot
            };
            Ellipse innerRing = new Ellipse
            {
                Width = 148,
                Height = 148,
                Stroke = new SolidColorBrush(Color.FromArgb(85, 235, 242, 255)),
                StrokeThickness = 1.2
            };
            Canvas.SetLeft(innerRing, 36);
            Canvas.SetTop(innerRing, 36);
            innerRingCanvas.Children.Add(innerRing);

            Ellipse sat1 = new Ellipse { Width = 5, Height = 5, Fill = Brushes.White };
            sat1.Effect = new DropShadowEffect { Color = Colors.White, BlurRadius = 8, ShadowDepth = 0 };
            Canvas.SetLeft(sat1, 181.5);
            Canvas.SetTop(sat1, 107.5);
            innerRingCanvas.Children.Add(sat1);

            Ellipse sat2 = new Ellipse { Width = 3.5, Height = 3.5, Fill = new SolidColorBrush(Color.FromRgb(185, 205, 255)) };
            Canvas.SetLeft(sat2, 34.5);
            Canvas.SetTop(sat2, 108.2);
            innerRingCanvas.Children.Add(sat2);
            astrolabeStage.Children.Add(innerRingCanvas);

            // 4. Center Moon Phase Canvas (106x106)
            moonPhaseCanvas = new Canvas
            {
                Width = 106,
                Height = 106,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            astrolabeStage.Children.Add(moonPhaseCanvas);

            center.Children.Add(astrolabeStage);

            // Spaced Brand Wordmark
            TextBlock brandTitle = new TextBlock
            {
                Text = "N  T  W  E  A  K  S",
                FontSize = 18,
                FontWeight = FontWeights.ExtraBold,
                Foreground = WhiteGrad(),
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 6)
            };
            brandTitle.Effect = new DropShadowEffect { Color = Colors.White, BlurRadius = 14, ShadowDepth = 0, Opacity = 0.35 };
            center.Children.Add(brandTitle);

            // Clean Status Text
            txtMoonPhaseName = new TextBlock
            {
                Text = "Identificando sistema...",
                FontSize = 12.5,
                FontWeight = FontWeights.Medium,
                Foreground = new SolidColorBrush(Color.FromRgb(165, 175, 200)),
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 22)
            };
            center.Children.Add(txtMoonPhaseName);

            // Comet Progress Bar (0% to 100%)
            Canvas barCanvas = new Canvas
            {
                Width = 320,
                Height = 16,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            Border trackBg = new Border
            {
                Width = 320,
                Height = 6,
                CornerRadius = new CornerRadius(3),
                Background = new SolidColorBrush(Color.FromArgb(26, 255, 255, 255))
            };
            Canvas.SetTop(trackBg, 5);
            barCanvas.Children.Add(trackBg);

            barSplashFill = new Border
            {
                Height = 6,
                Width = 0,
                CornerRadius = new CornerRadius(3),
                Background = new LinearGradientBrush(
                    Color.FromRgb(140, 175, 255),
                    Color.FromRgb(255, 255, 255),
                    0)
            };
            barSplashFill.Effect = new DropShadowEffect { Color = Colors.White, BlurRadius = 12, ShadowDepth = 0, Opacity = 0.7 };
            Canvas.SetTop(barSplashFill, 5);
            barCanvas.Children.Add(barSplashFill);

            barCometHead = new Ellipse
            {
                Width = 12,
                Height = 12,
                Fill = Brushes.White
            };
            barCometHead.Effect = new DropShadowEffect { Color = Colors.White, BlurRadius = 14, ShadowDepth = 0, Opacity = 1.0 };
            Canvas.SetLeft(barCometHead, -6);
            Canvas.SetTop(barCometHead, 2);
            barCanvas.Children.Add(barCometHead);

            center.Children.Add(barCanvas);

            txtSplashPct = new TextBlock
            {
                Text = "0%",
                FontSize = 12.5,
                FontWeight = FontWeights.Bold,
                Foreground = WhiteGrad(),
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 8, 0, 0)
            };
            center.Children.Add(txtSplashPct);

            splashRoot.Children.Add(center);
            overlay.Child = splashRoot;
            return overlay;
        }

        private void DrawMoonPhase(double phase)
        {
            moonPhaseCanvas.Children.Clear();
            double size = 96;
            double r = size / 2.0;
            double cx = 53;
            double cy = 53;

            // Unlit lunar sphere with subtle atmospheric rim
            Ellipse darkBase = new Ellipse
            {
                Width = size,
                Height = size,
                Fill = new RadialGradientBrush(Color.FromRgb(18, 20, 32), Color.FromRgb(7, 8, 14)),
                Stroke = new SolidColorBrush(Color.FromArgb(65, 220, 232, 255)),
                StrokeThickness = 1.1
            };
            Canvas.SetLeft(darkBase, cx - r);
            Canvas.SetTop(darkBase, cy - r);
            moonPhaseCanvas.Children.Add(darkBase);

            double angle = phase * 2.0 * Math.PI;
            double cosTerm = Math.Cos(angle);
            bool isWaxing = (phase <= 0.5);

            int steps = 56;
            StreamGeometry geom = new StreamGeometry();
            using (StreamGeometryContext ctx = geom.Open())
            {
                ctx.BeginFigure(new Point(cx, cy - r), true, true);
                for (int i = 1; i <= steps; i++)
                {
                    double theta = -Math.PI / 2.0 + (Math.PI * i / steps);
                    double sinT = Math.Sin(theta);
                    double cosT = Math.Cos(theta);
                    double xLimb = isWaxing ? (cx + r * cosT) : (cx - r * cosT);
                    double yLimb = cy + r * sinT;
                    ctx.LineTo(new Point(xLimb, yLimb), true, true);
                }

                for (int i = steps - 1; i >= 0; i--)
                {
                    double theta = -Math.PI / 2.0 + (Math.PI * i / steps);
                    double sinT = Math.Sin(theta);
                    double cosT = Math.Cos(theta);
                    double xTerm = isWaxing
                        ? (cx + r * cosT * cosTerm)
                        : (cx - r * cosT * cosTerm);
                    double yTerm = cy + r * sinT;
                    ctx.LineTo(new Point(xTerm, yTerm), true, true);
                }
            }
            geom.Freeze();

            // Lit lunar surface clipped with subtle crater texture
            Canvas litContainer = new Canvas { Width = 106, Height = 106, Clip = geom };

            System.Windows.Shapes.Path litPath = new System.Windows.Shapes.Path
            {
                Data = geom,
                Fill = WhiteGrad()
            };
            litContainer.Children.Add(litPath);

            // Subtle moon craters inside the illuminated area
            double[,] craters = new double[,] { { 36, 34, 16 }, { 62, 46, 12 }, { 46, 66, 14 }, { 68, 28, 8 }, { 32, 58, 9 } };
            for (int c = 0; c < craters.GetLength(0); c++)
            {
                Ellipse cr = new Ellipse
                {
                    Width = craters[c, 2],
                    Height = craters[c, 2],
                    Fill = new SolidColorBrush(Color.FromArgb(24, 95, 110, 145))
                };
                Canvas.SetLeft(cr, craters[c, 0]);
                Canvas.SetTop(cr, craters[c, 1]);
                litContainer.Children.Add(cr);
            }

            litContainer.Effect = new DropShadowEffect { Color = Colors.White, BlurRadius = 18, ShadowDepth = 0, Opacity = 0.65 };
            moonPhaseCanvas.Children.Add(litContainer);
        }

        private async Task RunStartupIdentificationAsync()
        {
            Task<HardwareSnapshot> hwTask = Task.Run(() => CollectHardwareSnapshot());

            // 120 FPS smooth astrolabe + moon phase + comet bar startup sequence (~2.2s)
            Stopwatch sw = Stopwatch.StartNew();
            double totalDurationSec = 2.15;

            while (true)
            {
                double t = Math.Min(1.0, sw.Elapsed.TotalSeconds / totalDurationSec);
                // Smooth ease-in-out curve for bar & moon progression
                double eased = t < 0.5 ? 2.0 * t * t : 1.0 - Math.Pow(-2.0 * t + 2.0, 2.0) / 2.0;
                int pct = (int)Math.Round(eased * 100.0);

                // Rotate astrolabe rings smoothly in opposite directions
                if (splashRingInnerRot != null) splashRingInnerRot.Angle = sw.Elapsed.TotalSeconds * 58.0;
                if (splashRingOuterRot != null) splashRingOuterRot.Angle = -sw.Elapsed.TotalSeconds * 34.0;

                // Pulse eclipse corona brightness as loading approaches 100%
                if (splashCoronaHalo != null)
                    splashCoronaHalo.Opacity = 0.35 + (eased * 0.55) + Math.Sin(sw.Elapsed.TotalSeconds * 5.0) * 0.08;

                // Moon phase sweep + comet progress bar
                DrawMoonPhase(eased * 0.88);
                double barW = eased * 320.0;
                barSplashFill.Width = barW;
                if (barCometHead != null) Canvas.SetLeft(barCometHead, barW - 6.0);
                txtSplashPct.Text = pct + "%";

                if (t >= 1.0) break;
                await Task.Delay(10); // ~100-120fps update cadence
            }

            currentSnap = await hwTask;
            ConfigureDetectedSystem(currentSnap);
            await RefreshLiveSystemStatesAsync(true);

            // Cinematic 100% Transition: Lunar Flash Pulse + Smooth Zoom/Fade-Out of Splash + Dashboard Reveal (120 FPS)
            mainLayerGrid.Opacity = 0.0;
            mainLayerGrid.Visibility = Visibility.Visible;

            ScaleTransform moonPulse = new ScaleTransform(1.0, 1.0);
            moonPhaseCanvas.RenderTransformOrigin = new Point(0.5, 0.5);
            moonPhaseCanvas.RenderTransform = moonPulse;

            ScaleTransform splashZoom = new ScaleTransform(1.0, 1.0);
            splashOverlay.RenderTransformOrigin = new Point(0.5, 0.5);
            splashOverlay.RenderTransform = splashZoom;

            // Step 1: Soft lunar pulse + corona flash at 100%
            AnimateDouble(moonPulse, ScaleTransform.ScaleXProperty, 1.18, 220);
            AnimateDouble(moonPulse, ScaleTransform.ScaleYProperty, 1.18, 220);
            if (splashCoronaHalo != null) AnimateDouble(splashCoronaHalo, UIElement.OpacityProperty, 1.0, 180);
            await Task.Delay(180);

            // Step 2: Splash smoothly zooms & fades out while Main Dashboard glides in
            AnimateDouble(splashZoom, ScaleTransform.ScaleXProperty, 1.08, 440);
            AnimateDouble(splashZoom, ScaleTransform.ScaleYProperty, 1.08, 440);
            AnimateDouble(splashOverlay, UIElement.OpacityProperty, 0.0, 440);
            AnimateElementEntrance(mainLayerGrid);

            await Task.Delay(360);
            splashOverlay.Visibility = Visibility.Collapsed;

            // Step 3: System Identified Popup glides in smoothly
            popupOverlay.Visibility = Visibility.Visible;
            popupOverlay.Opacity = 0.0;
            AnimateDouble(popupOverlay, UIElement.OpacityProperty, 1.0, 260);
            AnimateElementEntrance(popupOverlay.Child);

            telemetryTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
            telemetryTimer.Tick += async (ts, te) => await RefreshTelemetryAsync();
            telemetryTimer.Start();
        }

        // ==========================================
        // MINIMAL POPUP: NOTEBOOK vs PC
        // ==========================================
        private Border BuildSystemPopup()
        {
            Border backdrop = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(210, 2, 2, 4)),
                CornerRadius = new CornerRadius(0, 0, 16, 16),
                Visibility = Visibility.Collapsed
            };

            Border card = new Border
            {
                Width = 440,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                CornerRadius = new CornerRadius(14),
                Background = new SolidColorBrush(Color.FromRgb(10, 10, 15)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(100, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(28, 24, 28, 24),
                ClipToBounds = true
            };

            StackPanel sp = new StackPanel();

            txtPopupType = new TextBlock
            {
                Text = "PC Desktop Identificado",
                FontSize = 20,
                FontWeight = FontWeights.Bold,
                Foreground = WhiteGrad(),
                HorizontalAlignment = HorizontalAlignment.Center,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap
            };
            sp.Children.Add(txtPopupType);

            txtPopupModel = new TextBlock
            {
                Text = "Modelo",
                FontSize = 13.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(Color.FromRgb(200, 206, 220)),
                HorizontalAlignment = HorizontalAlignment.Center,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 6, 0, 4)
            };
            sp.Children.Add(txtPopupModel);

            txtPopupOs = new TextBlock
            {
                Text = "Windows",
                FontSize = 12,
                Foreground = new SolidColorBrush(Color.FromRgb(130, 136, 152)),
                HorizontalAlignment = HorizontalAlignment.Center,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                LineHeight = 18,
                Margin = new Thickness(0, 0, 0, 22)
            };
            sp.Children.Add(txtPopupOs);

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

            txtSysDevice.Text = (snap.IsNotebook ? "Notebook • " : "PC • ") + model;
            txtSysOs.Text = winLabel;

            txtPopupType.Text = snap.IsNotebook ? "Notebook Identificado" : "PC Desktop Identificado";
            txtPopupModel.Text = model;
            txtPopupOs.Text = winLabel + "\nEstados reais de Tweaks verificados";

            btnTabTweaks.Content = snap.IsNotebook ? "Tweaks Notebook" : "Tweaks PC";
            btnTabWindows.Content = snap.IsWin11 ? "Windows 11" : "Windows 10";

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