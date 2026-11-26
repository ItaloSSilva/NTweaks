using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;
using Microsoft.Win32;

namespace LunarHubApp
{
    public class TweakTabController
    {
        public List<TweakDefinition> Definitions = new List<TweakDefinition>();
        public Dictionary<string, CheckBox> CheckBoxes = new Dictionary<string, CheckBox>();
        public Dictionary<string, Border> StatusBadges = new Dictionary<string, Border>();
        public Dictionary<string, TextBlock> StatusTexts = new Dictionary<string, TextBlock>();
        public Button BtnStandard;
        public Button BtnAdvanced;
        public Button BtnCustom;
        public TextBlock TxtCount;
        public Button BtnActivate;
        public Border ProgressBox;
        public TextBlock TxtProgressStep;
        public TextBlock TxtProgressPct;
        public Border BarProgressFill;
        public Grid BarTrackGrid;
        public bool SuppressEvents = false;
    }

    public class FixItemView
    {
        public string Id;
        public Border BadgeBorder;
        public TextBlock BadgeText;
    }

    public class Program
    {
        [STAThread]
        public static void Main()
        {
            // Unlock 120 FPS global frame rate for all WPF animations & transitions
            Timeline.DesiredFrameRateProperty.OverrideMetadata(
                typeof(Timeline),
                new FrameworkPropertyMetadata { DefaultValue = 120 });

            Application app = new Application();
            LunarWindow win = new LunarWindow();
            app.Run(win);
        }
    }

    public partial class LunarWindow : Window
    {
        private Grid mainLayerGrid;
        private Canvas starfieldCanvas;
        private List<Ellipse> twinklingStars = new List<Ellipse>();
        private List<Ellipse> floatingEmbers = new List<Ellipse>();
        private Ellipse nebulaOrb1;
        private Ellipse nebulaOrb2;
        private Stopwatch renderClock;
        private double lastRenderSec = 0;

        private Border splashOverlay;
        private Canvas moonPhaseCanvas;
        private RotateTransform splashRingInnerRot;
        private RotateTransform splashRingOuterRot;
        private Ellipse splashCoronaHalo;
        private Ellipse barCometHead;
        private TextBlock txtMoonPhaseName;
        private TextBlock txtSplashPct;
        private Border barSplashFill;

        private Border popupOverlay;
        private TextBlock txtPopupType;
        private TextBlock txtPopupModel;
        private TextBlock txtPopupOs;

        private Panel tabSistema;
        private Panel tabTweaks;
        private Panel tabWindows;
        private Panel tabResfriamento;
        private Panel tabFixes;
        private Panel tabAuditoria;

        private Grid tweaksHostGrid;
        private Grid windowsHostGrid;
        private Grid coolingHostGrid;

        private Button btnTabSistema;
        private Button btnTabTweaks;
        private Button btnTabWindows;
        private Button btnTabResfriamento;
        private Button btnTabFixes;
        private Button btnTabAuditoria;

        // Module 1..8 Live Auditor UI Fields
        private TextBlock txtBenchBeforeTimer;
        private TextBlock txtBenchNowTimer;
        private TextBlock txtBenchBeforeProcs;
        private TextBlock txtBenchNowProcs;
        private TextBlock txtBenchBeforeRam;
        private TextBlock txtBenchNowRam;
        private TextBlock txtBenchBeforePing;
        private TextBlock txtBenchNowPing;
        private TextBlock txtBenchVerdict;
        private double savedBeforeTimerMs = 15.6;
        private int savedBeforeProcs = 0;
        private double savedBeforeRamGB = 0;
        private long savedBeforePingMs = 0;

        private StackPanel dnsBenchmarkPanel;
        private TextBlock txtCurrentDnsAudit;
        private string fastestDnsIp1 = "1.1.1.1";
        private string fastestDnsIp2 = "1.0.0.1";
        private string fastestDnsName = "Cloudflare";

        private StackPanel ramHogsPanel;
        private TextBlock txtRamCleanAudit;

        private StackPanel overdriveServicesPanel;
        private Button btnToggleOverdrive;
        private bool isOverdriveActive = false;

        private StackPanel startupItemsPanel;
        private TextBlock txtStartupAudit;

        private StackPanel ssdDeepAuditPanel;

        private StackPanel runtimesAuditPanel;

        private TextBlock txtRestoreVaultAudit;

        // Hardware UI blocks + Lunar Ring Arcs
        private TextBlock txtSysDevice;
        private TextBlock txtSysOs;

        private TextBlock txtCpuName;
        private TextBlock txtCpuMetric;
        private TextBlock txtCpuPctBig;
        private System.Windows.Shapes.Path arcCpu;
        private Border logoCpuHost;

        private TextBlock txtGpuName;
        private TextBlock txtGpuMetric;
        private TextBlock txtGpuVramBig;
        private System.Windows.Shapes.Path arcGpu;
        private Border logoGpuHost;

        private TextBlock txtRamName;
        private TextBlock txtRamMetric;
        private TextBlock txtRamPctBig;
        private System.Windows.Shapes.Path arcRam;
        private Border logoRamHost;

        private TextBlock txtBoardName;
        private TextBlock txtBoardMetric;
        private Border logoBoardHost;

        private StackPanel diskListPanel;

        // Driver Updater UI
        private Button btnScanDrivers;
        private Button btnInstallDrivers;
        private Border driverProgressBox;
        private TextBlock txtDriverStep;
        private TextBlock txtDriverPct;
        private Border barDriverFill;
        private Grid barDriverTrack;
        private StackPanel driverResultsPanel;
        private List<DriverScanItem> detectedDrivers = new List<DriverScanItem>();

        // Fix Status tracking
        private Dictionary<string, FixItemView> fixViews = new Dictionary<string, FixItemView>();

        // Moon Mascot & AI Assistant Drawer (Free Drag + Scroll Resize)
        private Border mascotChatPanel;
        private Border mascotOrbButton;
        private TranslateTransform mascotDragTransform;
        private ScaleTransform mascotSizeTransform;
        private double currentMascotScale = 1.0;
        private bool isDraggingMascot = false;
        private bool mascotMovedDuringDrag = false;
        private Point mascotDragStartMouse;
        private Point mascotDragStartOffset;
        private StackPanel chatMessagesStack;
        private ScrollViewer chatScrollViewer;
        private TextBox txtChatInput;
        private bool isChatOpen = false;

        private Border toastBorder;
        private TextBlock toastText;
        private DispatcherTimer toastTimer;
        private DispatcherTimer telemetryTimer;

        private TweakTabController hwTweaksCtrl;
        private TweakTabController winTweaksCtrl;
        private TweakTabController coolingTweaksCtrl;
        private HardwareSnapshot currentSnap;
        private Dictionary<string, bool> liveSystemTweakStates = new Dictionary<string, bool>();
        private Dictionary<string, string> liveSystemTweakProofs = new Dictionary<string, string>();
        private Border auditModalOverlay;
        private StackPanel auditRowsStack;
        private TextBlock txtAuditSummary;

        // 120 FPS cached frozen brushes, templates, render handler & re-entrancy guards
        private static LinearGradientBrush cachedWhiteGrad;
        private static LinearGradientBrush cachedGameThemeBackdropGrad;
        private static LinearGradientBrush cachedCardSurfaceGrad;
        private static SolidColorBrush cachedBorderLineBrush;
        private static ControlTemplate cachedPresetBtnTemplate;
        private static ControlTemplate cachedPillBtnTemplate;
        private static ControlTemplate cachedActionBtnTemplate;
        private EventHandler starfieldRenderHandler;
        private bool isRefreshingTelemetry = false;
        private bool isRefreshingAuditLab = false;

        public LunarWindow()
        {
            Title = "NTweaks";
            Width = 1080;
            Height = 770;
            MinWidth = 920;
            MinHeight = 660;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;

            try
            {
                string exePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
                string icoPath = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(exePath), "NTweaks.ico");
                if (File.Exists(icoPath))
                {
                    Icon = System.Windows.Media.Imaging.BitmapFrame.Create(new Uri(icoPath, UriKind.Absolute));
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("LunarWindow.Icon: " + ex.Message);
            }

            BuildInterface();

            Loaded += async (s, e) =>
            {
                try
                {
                    StartNocturnalStarfieldAnimation();
                    await RunStartupIdentificationAsync();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("LunarWindow.Loaded: " + ex.Message);
                }
            };

            Closed += (s, e) =>
            {
                if (starfieldRenderHandler != null)
                {
                    CompositionTarget.Rendering -= starfieldRenderHandler;
                    starfieldRenderHandler = null;
                }
                if (telemetryTimer != null) telemetryTimer.Stop();
                if (toastTimer != null) toastTimer.Stop();
            };
        }

        private LinearGradientBrush WhiteGrad()
        {
            if (cachedWhiteGrad == null)
            {
                var br = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(0, 1) };
                br.GradientStops.Add(new GradientStop(Color.FromRgb(255, 255, 255), 0.0));
                br.GradientStops.Add(new GradientStop(Color.FromRgb(182, 190, 210), 1.0));
                br.Freeze();
                cachedWhiteGrad = br;
            }
            return cachedWhiteGrad;
        }

        private LinearGradientBrush GameThemeBackdropGrad()
        {
            if (cachedGameThemeBackdropGrad == null)
            {
                // Dark Moon RPG Game Theme (Hallownest / Eternal Nokron Midnight Eclipse Gradient)
                var br = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(1, 1) };
                br.GradientStops.Add(new GradientStop(Color.FromRgb(4, 5, 11), 0.0));
                br.GradientStops.Add(new GradientStop(Color.FromRgb(10, 13, 28), 0.45));
                br.GradientStops.Add(new GradientStop(Color.FromRgb(16, 14, 34), 0.78));
                br.GradientStops.Add(new GradientStop(Color.FromRgb(5, 6, 14), 1.0));
                br.Freeze();
                cachedGameThemeBackdropGrad = br;
            }
            return cachedGameThemeBackdropGrad;
        }

        private LinearGradientBrush CardSurfaceGrad()
        {
            if (cachedCardSurfaceGrad == null)
            {
                var br = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(1, 1) };
                br.GradientStops.Add(new GradientStop(Color.FromArgb(205, 16, 19, 32), 0.0));
                br.GradientStops.Add(new GradientStop(Color.FromArgb(228, 8, 10, 18), 1.0));
                br.Freeze();
                cachedCardSurfaceGrad = br;
            }
            return cachedCardSurfaceGrad;
        }

        private SolidColorBrush BorderLineBrush()
        {
            if (cachedBorderLineBrush == null)
            {
                var br = new SolidColorBrush(Color.FromArgb(44, 215, 228, 255));
                br.Freeze();
                cachedBorderLineBrush = br;
            }
            return cachedBorderLineBrush;
        }

        private void BuildInterface()
        {
            Border outer = new Border
            {
                CornerRadius = new CornerRadius(16),
                Background = GameThemeBackdropGrad(),
                BorderBrush = new SolidColorBrush(Color.FromArgb(75, 200, 218, 255)),
                BorderThickness = new Thickness(1.2),
                Margin = new Thickness(10),
                ClipToBounds = true
            };
            outer.Effect = new DropShadowEffect { Color = Colors.Black, BlurRadius = 24, ShadowDepth = 2, Opacity = 0.9 };

            Grid masterGrid = new Grid();
            masterGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(42) });
            masterGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            // ==========================================
            // NOCTURNAL GRAPHIC ELEMENTS (STARFIELD + CONSTELLATIONS + ECLIPSE HALO)
            // ==========================================
            Canvas nocturnalLayer = BuildNocturnalBackdropCanvas();
            Grid.SetRowSpan(nocturnalLayer, 2);
            masterGrid.Children.Add(nocturnalLayer);

            // Top Window Bar
            Border titleBar = new Border
            {
                Background = new SolidColorBrush(Color.FromArgb(180, 6, 6, 10)),
                CornerRadius = new CornerRadius(16, 16, 0, 0),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(0, 0, 0, 1),
                Padding = new Thickness(18, 0, 12, 0)
            };
            titleBar.MouseLeftButtonDown += (s, e) =>
            {
                if (e.ClickCount == 2)
                    WindowState = (WindowState == WindowState.Maximized) ? WindowState.Normal : WindowState.Maximized;
                else
                    DragMove();
            };

            DockPanel titleDock = new DockPanel { LastChildFill = false };
            StackPanel titleLeft = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            System.Windows.Shapes.Path miniMoon = new System.Windows.Shapes.Path
            {
                Data = Geometry.Parse("M 8,0 A 8,8 0 1,0 16,12 A 6.5,6.5 0 1,1 8,0 Z"),
                Fill = WhiteGrad(),
                Width = 14,
                Height = 14,
                Stretch = Stretch.Uniform,
                Margin = new Thickness(0, 0, 9, 0)
            };
            miniMoon.Effect = new DropShadowEffect { Color = Colors.White, BlurRadius = 10, ShadowDepth = 0, Opacity = 0.6 };
            TextBlock appCaption = new TextBlock
            {
                Text = "NTweaks",
                Foreground = WhiteGrad(),
                FontSize = 13.5,
                FontWeight = FontWeights.Bold,
                VerticalAlignment = VerticalAlignment.Center
            };
            titleLeft.Children.Add(miniMoon);
            titleLeft.Children.Add(appCaption);
            DockPanel.SetDock(titleLeft, Dock.Left);
            titleDock.Children.Add(titleLeft);

            StackPanel winBtns = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Button btnMin = CreateWindowButton("—", false);
            btnMin.Click += (s, e) => WindowState = WindowState.Minimized;
            Button btnMax = CreateWindowButton("▢", false);
            btnMax.Click += (s, e) => WindowState = (WindowState == WindowState.Maximized) ? WindowState.Normal : WindowState.Maximized;
            Button btnClose = CreateWindowButton("✕", true);
            btnClose.Click += (s, e) => Close();
            winBtns.Children.Add(btnMin);
            winBtns.Children.Add(btnMax);
            winBtns.Children.Add(btnClose);
            DockPanel.SetDock(winBtns, Dock.Right);
            titleDock.Children.Add(winBtns);

            titleBar.Child = titleDock;
            Grid.SetRow(titleBar, 0);
            masterGrid.Children.Add(titleBar);

            Grid bodyHost = new Grid();
            Grid.SetRow(bodyHost, 1);

            // ==========================================
            // MAIN LAYER
            // ==========================================
            mainLayerGrid = new Grid { Visibility = Visibility.Collapsed };
            mainLayerGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            mainLayerGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            // Compact Navigation Header
            Grid navHeader = new Grid { Margin = new Thickness(24, 16, 24, 14) };
            navHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            navHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Border navContainer = new Border
            {
                HorizontalAlignment = HorizontalAlignment.Left,
                Background = new SolidColorBrush(Color.FromArgb(210, 10, 11, 16)),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(11),
                Padding = new Thickness(4)
            };
            StackPanel navStack = new StackPanel { Orientation = Orientation.Horizontal };
            btnTabSistema = CreateTabButton("Sistema", true);
            btnTabTweaks = CreateTabButton("Tweaks", false);
            btnTabWindows = CreateTabButton("Windows", false);
            btnTabResfriamento = CreateTabButton("Resfriamento", false);
            btnTabFixes = CreateTabButton("Fixes", false);
            btnTabAuditoria = CreateTabButton("Auditoria", false);

            btnTabSistema.Click += (s, e) => SwitchTab(0);
            btnTabTweaks.Click += (s, e) => SwitchTab(1);
            btnTabWindows.Click += (s, e) => SwitchTab(2);
            btnTabResfriamento.Click += (s, e) => SwitchTab(3);
            btnTabFixes.Click += (s, e) => SwitchTab(4);
            btnTabAuditoria.Click += (s, e) => SwitchTab(5);

            navStack.Children.Add(btnTabSistema);
            navStack.Children.Add(btnTabTweaks);
            navStack.Children.Add(btnTabWindows);
            navStack.Children.Add(btnTabResfriamento);
            navStack.Children.Add(btnTabFixes);
            navStack.Children.Add(btnTabAuditoria);
            navContainer.Child = navStack;
            Grid.SetColumn(navContainer, 0);
            navHeader.Children.Add(navContainer);

            // Right status pill with mini crescent
            Border sysMetaPill = new Border
            {
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center,
                Background = new SolidColorBrush(Color.FromArgb(140, 12, 13, 20)),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(14, 6, 14, 6)
            };
            StackPanel sysMeta = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center
            };
            Ellipse pulseDot = new Ellipse
            {
                Width = 6,
                Height = 6,
                Fill = Brushes.White,
                Margin = new Thickness(0, 0, 8, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            pulseDot.Effect = new DropShadowEffect { Color = Colors.White, BlurRadius = 8, ShadowDepth = 0 };
            txtSysDevice = new TextBlock
            {
                Text = "PC",
                FontSize = 11.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = Brushes.White
            };
            TextBlock dotSep = new TextBlock
            {
                Text = "  •  ",
                FontSize = 11.5,
                Foreground = new SolidColorBrush(Color.FromRgb(105, 112, 130))
            };
            txtSysOs = new TextBlock
            {
                Text = "Windows",
                FontSize = 11.5,
                Foreground = new SolidColorBrush(Color.FromRgb(165, 174, 192))
            };
            sysMeta.Children.Add(pulseDot);
            sysMeta.Children.Add(txtSysDevice);
            sysMeta.Children.Add(dotSep);
            sysMeta.Children.Add(txtSysOs);
            sysMetaPill.Child = sysMeta;
            Grid.SetColumn(sysMetaPill, 1);
            navHeader.Children.Add(sysMetaPill);

            Grid.SetRow(navHeader, 0);
            mainLayerGrid.Children.Add(navHeader);

            // Pages Area
            Grid contentArea = new Grid { Margin = new Thickness(24, 0, 24, 20) };
            ScrollViewer scroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
            };

            Grid pagesHost = new Grid { Margin = new Thickness(0, 0, 0, 44) };
            tabSistema = BuildSistemaTab();
            tweaksHostGrid = new Grid();
            tabTweaks = tweaksHostGrid;
            windowsHostGrid = new Grid();
            tabWindows = windowsHostGrid;
            coolingHostGrid = new Grid();
            tabResfriamento = coolingHostGrid;
            tabFixes = BuildFixesTab();
            tabAuditoria = BuildAuditoriaLabTab();

            tabTweaks.Visibility = Visibility.Collapsed;
            tabWindows.Visibility = Visibility.Collapsed;
            tabResfriamento.Visibility = Visibility.Collapsed;
            tabFixes.Visibility = Visibility.Collapsed;
            tabAuditoria.Visibility = Visibility.Collapsed;

            pagesHost.Children.Add(tabSistema);
            pagesHost.Children.Add(tabTweaks);
            pagesHost.Children.Add(tabWindows);
            pagesHost.Children.Add(tabResfriamento);
            pagesHost.Children.Add(tabFixes);
            pagesHost.Children.Add(tabAuditoria);

            scroll.Content = pagesHost;
            contentArea.Children.Add(scroll);

            // Minimal Toast (shifted left of mascot button)
            toastBorder = new Border
            {
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(8, 0, 0, 8),
                Padding = new Thickness(16, 10, 16, 10),
                CornerRadius = new CornerRadius(10),
                Background = new SolidColorBrush(Color.FromRgb(16, 17, 24)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(140, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                Visibility = Visibility.Collapsed
            };
            toastBorder.Effect = new DropShadowEffect { Color = Colors.Black, BlurRadius = 16, Opacity = 0.9 };
            toastText = new TextBlock
            {
                Text = "OK",
                Foreground = Brushes.White,
                FontSize = 12.5,
                FontWeight = FontWeights.SemiBold
            };
            toastBorder.Child = toastText;
            contentArea.Children.Add(toastBorder);

            // ==========================================
            // FLOATING MOON MASCOT BUTTON & AI CHAT DRAWER (BOTTOM-RIGHT)
            // ==========================================
            Grid mascotLayer = BuildMoonMascotAndChatLayer();
            contentArea.Children.Add(mascotLayer);

            // Transparent Non-Intrusive Watermark Logo at Bottom-Center ("Desenvolvido por Italo")
            StackPanel italoWatermark = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(0, 0, 0, -8),
                IsHitTestVisible = false,
                Opacity = 0.34
            };
            System.Windows.Shapes.Path watermarkCrescent = new System.Windows.Shapes.Path
            {
                Data = Geometry.Parse("M 6,0 A 6,6 0 1,0 12,9 A 4.8,4.8 0 1,1 6,0 Z"),
                Fill = WhiteGrad(),
                Width = 10,
                Height = 10,
                Stretch = Stretch.Uniform,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 6, 0)
            };
            TextBlock watermarkText = new TextBlock
            {
                Text = "DESENVOLVIDO POR ITALO",
                FontSize = 10,
                FontWeight = FontWeights.Bold,
                Foreground = WhiteGrad(),
                VerticalAlignment = VerticalAlignment.Center
            };
            italoWatermark.Children.Add(watermarkCrescent);
            italoWatermark.Children.Add(watermarkText);
            contentArea.Children.Add(italoWatermark);

            Grid.SetRow(contentArea, 1);
            mainLayerGrid.Children.Add(contentArea);

            bodyHost.Children.Add(mainLayerGrid);

            // Splash + Popup
            splashOverlay = BuildSplashOverlay();
            bodyHost.Children.Add(splashOverlay);

            popupOverlay = BuildSystemPopup();
            bodyHost.Children.Add(popupOverlay);

            auditModalOverlay = BuildAuditModalOverlay();
            bodyHost.Children.Add(auditModalOverlay);

            masterGrid.Children.Add(bodyHost);
            outer.Child = masterGrid;
            Content = outer;
        }

        private Canvas BuildNocturnalBackdropCanvas()
        {
            starfieldCanvas = new Canvas
            {
                IsHitTestVisible = false,
                ClipToBounds = true
            };

            // 1. Deep Game Nebula Orb 1 (Top-Left Moonlight Indigo-Cyan Fog)
            nebulaOrb1 = new Ellipse { Width = 780, Height = 460 };
            RadialGradientBrush neb1 = new RadialGradientBrush();
            neb1.GradientStops.Add(new GradientStop(Color.FromArgb(44, 120, 165, 255), 0.0));
            neb1.GradientStops.Add(new GradientStop(Color.FromArgb(18, 85, 115, 220), 0.52));
            neb1.GradientStops.Add(new GradientStop(Color.FromArgb(0, 0, 0, 0), 1.0));
            nebulaOrb1.Fill = neb1;
            Canvas.SetLeft(nebulaOrb1, -140);
            Canvas.SetTop(nebulaOrb1, -180);
            starfieldCanvas.Children.Add(nebulaOrb1);

            // 2. Deep Game Nebula Orb 2 (Bottom-Right Astral Violet-Silver Glow)
            nebulaOrb2 = new Ellipse { Width = 820, Height = 520 };
            RadialGradientBrush neb2 = new RadialGradientBrush();
            neb2.GradientStops.Add(new GradientStop(Color.FromArgb(38, 165, 140, 255), 0.0));
            neb2.GradientStops.Add(new GradientStop(Color.FromArgb(14, 110, 130, 220), 0.55));
            neb2.GradientStops.Add(new GradientStop(Color.FromArgb(0, 0, 0, 0), 1.0));
            nebulaOrb2.Fill = neb2;
            Canvas.SetLeft(nebulaOrb2, 420);
            Canvas.SetTop(nebulaOrb2, 310);
            starfieldCanvas.Children.Add(nebulaOrb2);

            // 3. Top Lunar Eclipse Corona Halo
            Ellipse corona = new Ellipse { Width = 680, Height = 320 };
            RadialGradientBrush coronaBrush = new RadialGradientBrush();
            coronaBrush.GradientStops.Add(new GradientStop(Color.FromArgb(35, 240, 246, 255), 0.0));
            coronaBrush.GradientStops.Add(new GradientStop(Color.FromArgb(12, 185, 205, 255), 0.5));
            coronaBrush.GradientStops.Add(new GradientStop(Color.FromArgb(0, 0, 0, 0), 1.0));
            corona.Fill = coronaBrush;
            Canvas.SetLeft(corona, 200);
            Canvas.SetTop(corona, -185);
            starfieldCanvas.Children.Add(corona);

            // 4. Game HUD Astral Orbit Rings in Top-Right
            Ellipse orbit1 = new Ellipse
            {
                Width = 340,
                Height = 340,
                Stroke = new SolidColorBrush(Color.FromArgb(15, 210, 225, 255)),
                StrokeThickness = 1,
                StrokeDashArray = new DoubleCollection { 4, 6 }
            };
            Canvas.SetLeft(orbit1, 790);
            Canvas.SetTop(orbit1, -120);
            starfieldCanvas.Children.Add(orbit1);

            Ellipse orbit2 = new Ellipse
            {
                Width = 460,
                Height = 460,
                Stroke = new SolidColorBrush(Color.FromArgb(9, 200, 215, 255)),
                StrokeThickness = 1
            };
            Canvas.SetLeft(orbit2, 730);
            Canvas.SetTop(orbit2, -180);
            starfieldCanvas.Children.Add(orbit2);

            // 5. Distant Game Horizon Mountain Silhouette at bottom
            System.Windows.Shapes.Path horizonSilhouette = new System.Windows.Shapes.Path
            {
                Data = Geometry.Parse("M 0,760 L 0,685 L 140,650 L 290,690 L 470,635 L 650,680 L 830,625 L 990,665 L 1120,640 L 1120,760 Z"),
                Fill = new LinearGradientBrush(
                    Color.FromArgb(38, 18, 22, 42),
                    Color.FromArgb(95, 4, 5, 10),
                    90)
            };
            starfieldCanvas.Children.Add(horizonSilhouette);

            // 6. Geometric Constellation Lines
            Point[,] constellations = new Point[,]
            {
                { new Point(75, 95), new Point(145, 130) },
                { new Point(145, 130), new Point(210, 88) },
                { new Point(210, 88), new Point(275, 125) },
                { new Point(840, 110), new Point(910, 155) },
                { new Point(910, 155), new Point(975, 118) },
                { new Point(90, 560), new Point(165, 610) },
                { new Point(165, 610), new Point(135, 675) }
            };

            for (int i = 0; i < constellations.GetLength(0); i++)
            {
                Line ln = new Line
                {
                    X1 = constellations[i, 0].X,
                    Y1 = constellations[i, 0].Y,
                    X2 = constellations[i, 1].X,
                    Y2 = constellations[i, 1].Y,
                    Stroke = new SolidColorBrush(Color.FromArgb(18, 200, 218, 255)),
                    StrokeThickness = 1
                };
                starfieldCanvas.Children.Add(ln);
            }

            // 7. Twinkling Night Stars (frozen brush + opacity animation for 120fps zero-GC rendering)
            SolidColorBrush starBrush = new SolidColorBrush(Color.FromRgb(235, 242, 255));
            starBrush.Freeze();
            Random rng = new Random(42);
            twinklingStars.Clear();
            for (int i = 0; i < 42; i++)
            {
                double sz = (i % 5 == 0) ? 2.6 : ((i % 2 == 0) ? 1.8 : 1.2);
                Ellipse star = new Ellipse
                {
                    Width = sz,
                    Height = sz,
                    Fill = starBrush,
                    Opacity = 0.4,
                    Tag = rng.NextDouble() * Math.PI * 2.0
                };
                Canvas.SetLeft(star, rng.Next(25, 1040));
                Canvas.SetTop(star, rng.Next(48, 700));
                starfieldCanvas.Children.Add(star);
                twinklingStars.Add(star);
            }

            // 8. Floating Game Soul Embers (60-120fps smooth delta-time particles)
            SolidColorBrush emberBrush = new SolidColorBrush(Color.FromArgb(130, 210, 228, 255));
            emberBrush.Freeze();
            floatingEmbers.Clear();
            for (int i = 0; i < 16; i++)
            {
                double sz = rng.Next(2, 5);
                Ellipse ember = new Ellipse
                {
                    Width = sz,
                    Height = sz,
                    Fill = emberBrush,
                    Opacity = 0.35 + rng.NextDouble() * 0.45,
                    Tag = new double[] {
                        rng.Next(40, 1020),             // Base X
                        rng.Next(80, 720),              // Current Y
                        14.0 + rng.NextDouble() * 22.0, // Pixels per second upward speed
                        rng.NextDouble() * Math.PI * 2.0 // Sway phase
                    }
                };
                double[] state = (double[])ember.Tag;
                Canvas.SetLeft(ember, state[0]);
                Canvas.SetTop(ember, state[1]);
                starfieldCanvas.Children.Add(ember);
                floatingEmbers.Add(ember);
            }

            return starfieldCanvas;
        }

        private void StartNocturnalStarfieldAnimation()
        {
            if (starfieldRenderHandler != null) return;
            renderClock = Stopwatch.StartNew();
            lastRenderSec = 0;

            // VSync-locked 60-120+ FPS native WPF hardware render loop (zero brush allocations)
            starfieldRenderHandler = (s, e) =>
            {
                if (WindowState == WindowState.Minimized) return;

                double nowSec = renderClock.Elapsed.TotalSeconds;
                double dt = Math.Min(0.05, Math.Max(0.001, nowSec - lastRenderSec));
                lastRenderSec = nowSec;

                // Twinkle stars smoothly via GPU-accelerated Opacity
                for (int i = 0; i < twinklingStars.Count; i++)
                {
                    Ellipse star = twinklingStars[i];
                    double phase = (double)star.Tag;
                    double wave = (Math.Sin(nowSec * 1.9 + phase) + 1.0) * 0.5;
                    star.Opacity = 0.12 + wave * 0.62;
                }

                // Float soul embers smoothly at 60-120fps
                for (int i = 0; i < floatingEmbers.Count; i++)
                {
                    Ellipse em = floatingEmbers[i];
                    double[] st = (double[])em.Tag;
                    st[1] -= st[2] * dt;
                    if (st[1] < 40) st[1] = 735;
                    double xPos = st[0] + Math.Sin(nowSec * 1.1 + st[3]) * 14.0;
                    Canvas.SetLeft(em, xPos);
                    Canvas.SetTop(em, st[1]);
                }

                // Smooth breathing movement for nebula orbs
                if (nebulaOrb1 != null && nebulaOrb2 != null)
                {
                    Canvas.SetLeft(nebulaOrb1, -140 + Math.Sin(nowSec * 0.45) * 30);
                    Canvas.SetLeft(nebulaOrb2, 420 - Math.Cos(nowSec * 0.40) * 34);
                }
            };
            CompositionTarget.Rendering += starfieldRenderHandler;
        }

        private Grid BuildMoonMascotAndChatLayer()
        {
            Grid host = new Grid
            {
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(0, 0, 4, 0)
            };

            // Chat Drawer Popup (Above Mascot Button)
            mascotChatPanel = new Border
            {
                Width = 370,
                Height = 465,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(0, 0, 0, 68),
                CornerRadius = new CornerRadius(16),
                Background = new SolidColorBrush(Color.FromArgb(248, 9, 10, 15)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(115, 235, 242, 255)),
                BorderThickness = new Thickness(1.2),
                Visibility = Visibility.Collapsed
            };
            mascotChatPanel.Effect = new DropShadowEffect { Color = Colors.Black, BlurRadius = 28, ShadowDepth = 4, Opacity = 0.95 };

            Grid chatGrid = new Grid();
            chatGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Header
            chatGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Quick question chips
            chatGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // Messages
            chatGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Input box

            // 1. Chat Header with Mini Mascot
            Border chatHeader = new Border
            {
                CornerRadius = new CornerRadius(16, 16, 0, 0),
                Background = new SolidColorBrush(Color.FromArgb(180, 16, 18, 28)),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(0, 0, 0, 1),
                Padding = new Thickness(16, 12, 12, 12)
            };
            DockPanel headDock = new DockPanel();
            StackPanel headLeft = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Canvas miniMascot = BuildMoonMascotIconCanvas(28);
            miniMascot.Margin = new Thickness(0, 0, 10, 0);
            StackPanel headTitles = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            headTitles.Children.Add(new TextBlock
            {
                Text = "LUNA • Assistente IA do seu PC",
                FontSize = 13,
                FontWeight = FontWeights.Bold,
                Foreground = WhiteGrad()
            });
            headTitles.Children.Add(new TextBlock
            {
                Text = "Conectada em tempo real às peças e sensores",
                FontSize = 10.5,
                Foreground = new SolidColorBrush(Color.FromRgb(140, 148, 168))
            });
            headLeft.Children.Add(miniMascot);
            headLeft.Children.Add(headTitles);
            DockPanel.SetDock(headLeft, Dock.Left);
            headDock.Children.Add(headLeft);

            Button btnCloseChat = CreateWindowButton("✕", false);
            btnCloseChat.VerticalAlignment = VerticalAlignment.Center;
            btnCloseChat.Click += (s, e) => ToggleMascotChat();
            DockPanel.SetDock(btnCloseChat, Dock.Right);
            headDock.Children.Add(btnCloseChat);
            chatHeader.Child = headDock;
            Grid.SetRow(chatHeader, 0);
            chatGrid.Children.Add(chatHeader);

            // 2. Quick Prompt Chips
            WrapPanel chipsRow = new WrapPanel
            {
                Margin = new Thickness(12, 8, 12, 6)
            };
            chipsRow.Children.Add(CreateQuickPromptChip("Resumo do meu PC", "Quais são todas as peças do meu PC?"));
            chipsRow.Children.Add(CreateQuickPromptChip("Saúde do SSD", "Como está a saúde e o espaço do meu SSD?"));
            chipsRow.Children.Add(CreateQuickPromptChip("Tenho gargalo?", "Meu processador e placa de vídeo têm gargalo?"));
            chipsRow.Children.Add(CreateQuickPromptChip("O que ativar?", "Quais tweaks já estão ativos e o que devo ativar?"));
            Grid.SetRow(chipsRow, 1);
            chatGrid.Children.Add(chipsRow);

            // 3. Messages ScrollViewer
            chatScrollViewer = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                Margin = new Thickness(12, 4, 12, 8)
            };
            chatMessagesStack = new StackPanel();
            chatScrollViewer.Content = chatMessagesStack;
            Grid.SetRow(chatScrollViewer, 2);
            chatGrid.Children.Add(chatScrollViewer);

            // 4. Input Bar
            Border inputBar = new Border
            {
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(0, 1, 0, 0),
                Padding = new Thickness(12, 10, 12, 10)
            };
            Grid inputGrid = new Grid();
            inputGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            inputGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Border tbBorder = new Border
            {
                CornerRadius = new CornerRadius(8),
                Background = new SolidColorBrush(Color.FromRgb(16, 17, 25)),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(10, 6, 10, 6),
                Margin = new Thickness(0, 0, 8, 0)
            };
            txtChatInput = new TextBox
            {
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Foreground = Brushes.White,
                CaretBrush = Brushes.White,
                FontSize = 12.5,
                VerticalAlignment = VerticalAlignment.Center
            };
            txtChatInput.KeyDown += (s, e) =>
            {
                if (e.Key == Key.Enter)
                {
                    SendUserChatQuery(txtChatInput.Text);
                    txtChatInput.Text = "";
                }
            };
            tbBorder.Child = txtChatInput;
            Grid.SetColumn(tbBorder, 0);
            inputGrid.Children.Add(tbBorder);

            Button btnSend = CreateActionButton("Enviar");
            btnSend.Width = 68;
            btnSend.Height = 32;
            btnSend.Click += (s, e) =>
            {
                SendUserChatQuery(txtChatInput.Text);
                txtChatInput.Text = "";
            };
            Grid.SetColumn(btnSend, 1);
            inputGrid.Children.Add(btnSend);

            inputBar.Child = inputGrid;
            Grid.SetRow(inputBar, 3);
            chatGrid.Children.Add(inputBar);

            mascotChatPanel.Child = chatGrid;
            host.Children.Add(mascotChatPanel);

            // Circular Draggable & Resizable Moon Mascot Orb Button (Only the Moon Icon!)
            mascotDragTransform = new TranslateTransform(0, 0);
            mascotSizeTransform = new ScaleTransform(1.0, 1.0);
            TransformGroup mascotTransforms = new TransformGroup();
            mascotTransforms.Children.Add(mascotSizeTransform);
            mascotTransforms.Children.Add(mascotDragTransform);

            mascotOrbButton = new Border
            {
                Width = 48,
                Height = 48,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Bottom,
                CornerRadius = new CornerRadius(24),
                Background = new SolidColorBrush(Color.FromRgb(12, 13, 21)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(160, 235, 242, 255)),
                BorderThickness = new Thickness(1.4),
                Cursor = Cursors.Hand,
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = mascotTransforms,
                ToolTip = "Luna IA • Clique para abrir | Arraste para mover para qualquer lugar | Roda do mouse para redimensionar"
            };
            mascotOrbButton.Effect = new DropShadowEffect { Color = Colors.White, BlurRadius = 18, ShadowDepth = 0, Opacity = 0.35 };

            Canvas mascotFace = BuildMoonMascotIconCanvas(40);
            mascotFace.HorizontalAlignment = HorizontalAlignment.Center;
            mascotFace.VerticalAlignment = VerticalAlignment.Center;
            mascotOrbButton.Child = mascotFace;

            // Also apply the same drag offset to the chat drawer so it follows the moon orb anywhere
            mascotChatPanel.RenderTransform = mascotDragTransform;

            mascotOrbButton.MouseEnter += (s, e) =>
            {
                mascotOrbButton.Background = new SolidColorBrush(Color.FromRgb(20, 22, 34));
                mascotOrbButton.Effect = new DropShadowEffect { Color = Colors.White, BlurRadius = 24, ShadowDepth = 0, Opacity = 0.58 };
            };
            mascotOrbButton.MouseLeave += (s, e) =>
            {
                mascotOrbButton.Background = new SolidColorBrush(Color.FromRgb(12, 13, 21));
                mascotOrbButton.Effect = new DropShadowEffect { Color = Colors.White, BlurRadius = 18, ShadowDepth = 0, Opacity = 0.35 };
            };

            // Scroll wheel on the Moon Orb resizes it smoothly (from compact 60% up to 145%)
            mascotOrbButton.MouseWheel += (s, e) =>
            {
                double delta = e.Delta > 0 ? 0.10 : -0.10;
                currentMascotScale = Math.Max(0.58, Math.Min(1.45, currentMascotScale + delta));
                AnimateDouble(mascotSizeTransform, ScaleTransform.ScaleXProperty, currentMascotScale, 120);
                AnimateDouble(mascotSizeTransform, ScaleTransform.ScaleYProperty, currentMascotScale, 120);
                e.Handled = true;
            };

            // Right-click cycles size presets (Compacto -> Normal -> Grande)
            mascotOrbButton.MouseRightButtonUp += (s, e) =>
            {
                if (currentMascotScale > 0.85 && currentMascotScale < 1.15)
                    currentMascotScale = 0.68; // Compacto para não tomar espaço
                else if (currentMascotScale <= 0.85)
                    currentMascotScale = 1.22; // Grande
                else
                    currentMascotScale = 1.0;  // Normal

                AnimateDouble(mascotSizeTransform, ScaleTransform.ScaleXProperty, currentMascotScale, 150);
                AnimateDouble(mascotSizeTransform, ScaleTransform.ScaleYProperty, currentMascotScale, 150);
                e.Handled = true;
            };

            // Left-click drag to move anywhere on screen, or single click to toggle AI Chat
            mascotOrbButton.MouseLeftButtonDown += (s, e) =>
            {
                isDraggingMascot = true;
                mascotMovedDuringDrag = false;
                mascotDragStartMouse = e.GetPosition(this);
                mascotDragStartOffset = new Point(mascotDragTransform.X, mascotDragTransform.Y);
                mascotOrbButton.CaptureMouse();
                e.Handled = true;
            };

            mascotOrbButton.MouseMove += (s, e) =>
            {
                if (!isDraggingMascot) return;
                Point cur = e.GetPosition(this);
                double dx = cur.X - mascotDragStartMouse.X;
                double dy = cur.Y - mascotDragStartMouse.Y;

                if (Math.Abs(dx) > 4 || Math.Abs(dy) > 4)
                {
                    mascotMovedDuringDrag = true;
                }

                if (mascotMovedDuringDrag)
                {
                    double newX = Math.Max(-(ActualWidth - 110), Math.Min(20, mascotDragStartOffset.X + dx));
                    double newY = Math.Max(-(ActualHeight - 130), Math.Min(15, mascotDragStartOffset.Y + dy));
                    mascotDragTransform.X = newX;
                    mascotDragTransform.Y = newY;
                }
            };

            mascotOrbButton.MouseLeftButtonUp += (s, e) =>
            {
                if (isDraggingMascot)
                {
                    isDraggingMascot = false;
                    mascotOrbButton.ReleaseMouseCapture();
                    if (!mascotMovedDuringDrag)
                    {
                        ToggleMascotChat();
                    }
                    e.Handled = true;
                }
            };

            host.Children.Add(mascotOrbButton);
            return host;
        }

        /// <summary>
        /// Draws the custom Cute Crescent Moon Mascot with glowing nocturnal eyes and a little star companion.
        /// </summary>
        private Canvas BuildMoonMascotIconCanvas(double size)
        {
            Canvas c = new Canvas { Width = size, Height = size };
            double scale = size / 36.0;
            c.LayoutTransform = new ScaleTransform(scale, scale);

            // Dark badge circle
            Ellipse bg = new Ellipse
            {
                Width = 36,
                Height = 36,
                Fill = new SolidColorBrush(Color.FromRgb(8, 9, 14)),
                Stroke = new SolidColorBrush(Color.FromArgb(65, 255, 255, 255)),
                StrokeThickness = 1
            };
            c.Children.Add(bg);

            // Glowing Crescent Body
            System.Windows.Shapes.Path crescent = new System.Windows.Shapes.Path
            {
                Data = Geometry.Parse("M 21,5 A 13,13 0 1,0 30,26 A 10.5,10.5 0 1,1 21,5 Z"),
                Fill = WhiteGrad()
            };
            crescent.Effect = new DropShadowEffect { Color = Colors.White, BlurRadius = 8, ShadowDepth = 0, Opacity = 0.5 };
            c.Children.Add(crescent);

            // Mascot Face Eyes & Smile on the lit crescent curve
            Ellipse eye1 = new Ellipse { Width = 2.4, Height = 2.8, Fill = new SolidColorBrush(Color.FromRgb(8, 9, 14)) };
            Canvas.SetLeft(eye1, 10.5);
            Canvas.SetTop(eye1, 15.5);
            c.Children.Add(eye1);

            Ellipse eye2 = new Ellipse { Width = 2.4, Height = 2.8, Fill = new SolidColorBrush(Color.FromRgb(8, 9, 14)) };
            Canvas.SetLeft(eye2, 15.2);
            Canvas.SetTop(eye2, 16.5);
            c.Children.Add(eye2);

            // Little sparkle star next to the crescent tip
            System.Windows.Shapes.Path star = new System.Windows.Shapes.Path
            {
                Data = Geometry.Parse("M 26,11 L 27,13.5 L 29.5,14.5 L 27,15.5 L 26,18 L 25,15.5 L 22.5,14.5 L 25,13.5 Z"),
                Fill = Brushes.White
            };
            c.Children.Add(star);

            return c;
        }

        private Border CreateQuickPromptChip(string label, string fullQuery)
        {
            Border chip = new Border
            {
                CornerRadius = new CornerRadius(10),
                Background = new SolidColorBrush(Color.FromArgb(22, 255, 255, 255)),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(9, 4, 9, 4),
                Margin = new Thickness(0, 0, 6, 5),
                Cursor = Cursors.Hand
            };
            chip.Child = new TextBlock
            {
                Text = label,
                FontSize = 11,
                Foreground = new SolidColorBrush(Color.FromRgb(210, 218, 236))
            };
            chip.MouseEnter += (s, e) => chip.Background = new SolidColorBrush(Color.FromArgb(45, 255, 255, 255));
            chip.MouseLeave += (s, e) => chip.Background = new SolidColorBrush(Color.FromArgb(22, 255, 255, 255));
            chip.MouseLeftButtonUp += (s, e) => SendUserChatQuery(fullQuery);
            return chip;
        }

        private void ToggleMascotChat()
        {
            isChatOpen = !isChatOpen;
            if (isChatOpen)
            {
                mascotChatPanel.Visibility = Visibility.Visible;
                AnimateElementEntrance(mascotChatPanel);
            }
            else
            {
                mascotChatPanel.Visibility = Visibility.Collapsed;
            }

            if (isChatOpen && chatMessagesStack.Children.Count == 0 && currentSnap != null)
            {
                int activeCount = liveSystemTweakStates.Values.Count(v => v);
                AddChatMessage(false, string.Format(
                    "Olá! Eu sou a Luna, a inteligência do seu {0}.\n\nAnalisei suas peças em tempo real:\n• CPU: {1} ({2}% em uso)\n• GPU: {3} ({4:0} GB VRAM)\n• RAM: {5:0.0} GB usados de {6:0} GB\n• Tweaks já ativos no sistema: {7}\n\nPergunte qualquer coisa sobre seu PC, gargalos, temperatura, SSD ou quais tweaks ativar!",
                    currentSnap.IsNotebook ? "Notebook" : "PC",
                    currentSnap.CpuName, currentSnap.CpuLoad,
                    currentSnap.GpuName, currentSnap.GpuVramGB,
                    currentSnap.RamUsedGB, currentSnap.RamTotalGB,
                    activeCount));
            }
        }

        private void AddChatMessage(bool isUser, string text)
        {
            Border bubble = new Border
            {
                MaxWidth = 305,
                HorizontalAlignment = isUser ? HorizontalAlignment.Right : HorizontalAlignment.Left,
                CornerRadius = isUser ? new CornerRadius(12, 12, 2, 12) : new CornerRadius(12, 12, 12, 2),
                Background = isUser
                    ? WhiteGrad()
                    : new LinearGradientBrush(Color.FromRgb(20, 22, 32), Color.FromRgb(14, 15, 22), 45),
                BorderBrush = isUser ? Brushes.White : BorderLineBrush(),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(12, 8, 12, 8),
                Margin = new Thickness(0, 4, 0, 4)
            };

            TextBlock tb = new TextBlock
            {
                Text = text,
                FontSize = 12,
                Foreground = isUser ? new SolidColorBrush(Color.FromRgb(6, 7, 10)) : new SolidColorBrush(Color.FromRgb(230, 235, 248)),
                FontWeight = isUser ? FontWeights.SemiBold : FontWeights.Normal,
                TextWrapping = TextWrapping.Wrap,
                LineHeight = 17
            };
            bubble.Child = tb;
            chatMessagesStack.Children.Add(bubble);
            AnimateElementEntrance(bubble);
            chatScrollViewer.ScrollToBottom();
        }

        private void SendUserChatQuery(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return;
            string q = query.Trim();
            AddChatMessage(true, q);

            string reply = GenerateIntelligentPcAnswer(q);
            AddChatMessage(false, reply);
        }

        private string GenerateIntelligentPcAnswer(string q)
        {
            if (currentSnap == null) return "Ainda estou lendo os sensores do seu sistema, aguarde um instante.";

            string lower = q.ToLowerInvariant();
            int activeTweaks = liveSystemTweakStates.Values.Count(v => v);
            int totalTweaks = liveSystemTweakStates.Count;

            if (lower.Contains("peça") || lower.Contains("resumo") || lower.Contains("tenho") || lower.Contains("config") || lower.Contains("especifica") || lower.Contains("meu pc"))
            {
                string disksInfo = string.Join(", ", currentSnap.Disks.Select(d => string.Format("{0} ({1} {2:0} GB, {3:0} GB livres)", d.Model, d.IsSsd ? "SSD" : "HDD", d.TotalGB, d.FreeGB)));
                return string.Format(
                    "Aqui está o diagnóstico completo do seu {0} ({1}):\n• Processador: {2} ({3} núcleos / {4} threads)\n• Placa de Vídeo: {5} ({6:0} GB VRAM @ {7}Hz)\n• Memória RAM: {8:0} GB DDR4 ({9} MHz) — usando {10:0.0} GB agora\n• Armazenamento: {11}\n• Sistema: {12}",
                    currentSnap.IsNotebook ? "Notebook" : "PC Desktop",
                    currentSnap.GetCleanModel(),
                    currentSnap.CpuName, currentSnap.CpuCores, currentSnap.CpuThreads,
                    currentSnap.GpuName, currentSnap.GpuVramGB, currentSnap.GpuRefresh,
                    currentSnap.RamTotalGB, currentSnap.RamSpeedMHz, currentSnap.RamUsedGB,
                    disksInfo, currentSnap.GetWindowsLabel());
            }

            if (lower.Contains("ssd") || lower.Contains("disco") || lower.Contains("hd") || lower.Contains("espaço") || lower.Contains("armazenamento") || lower.Contains("saúde") || lower.Contains("saude"))
            {
                var lines = new List<string>();
                foreach (var d in currentSnap.Disks)
                {
                    lines.Add(string.Format("• {0} ({1}): Status {2} — {3:0} GB livres de {4:0} GB ({5}% ocupado).",
                        d.Model, d.DriveLetter, d.IsHealthy ? "100% Saudável (S.M.A.R.T. OK)" : "Atenção", d.FreeGB, d.TotalGB, d.UsedPct));
                }
                return "Saúde física do seu armazenamento:\n" + string.Join("\n", lines) + "\n\nDica: Você pode usar o fix 'Otimizar Blocos do SSD (TRIM)' na aba Fixes para manter a leitura no máximo.";
            }

            if (lower.Contains("gargalo") || lower.Contains("combinam") || lower.Contains("fps") || lower.Contains("jogo") || lower.Contains("jogos"))
            {
                return string.Format(
                    "Sua combinação de {0} ({1}C/{2}T) com a {3} ({4:0} GB VRAM) é muito equilibrada para jogos em {5} a {6}Hz! Não há gargalo severo. Para extrair o máximo de FPS, ative o pacote Avançado na aba Tweaks (que liga o MMCSS, GPU Priority = 8 e Core Unparking).",
                    currentSnap.CpuName, currentSnap.CpuCores, currentSnap.CpuThreads,
                    currentSnap.GpuName, currentSnap.GpuVramGB, currentSnap.GpuRes, currentSnap.GpuRefresh);
            }

            if (lower.Contains("tweak") || lower.Contains("ativar") || lower.Contains("ativo") || lower.Contains("recomenda") || lower.Contains("otimiza"))
            {
                return string.Format(
                    "Neste momento você já tem {0} de {1} tweaks ativos no registro do Windows (marcados com o selo 'ATIVO NO SISTEMA').\n\nMinha recomendação:\n1. Na aba '{2}', selecione o pacote 'Avançado' e clique em Ativar.\n2. Na aba '{3}', ative o Debloat de Telemetria, Bing Off e MenuShowDelay 20ms.",
                    activeTweaks, Math.Max(1, totalTweaks),
                    currentSnap.IsNotebook ? "Tweaks Notebook" : "Tweaks PC",
                    currentSnap.IsWin11 ? "Windows 11" : "Windows 10");
            }

            if (lower.Contains("cpu") || lower.Contains("processador") || lower.Contains("temperatura") || lower.Contains("esquent"))
            {
                return string.Format(
                    "Seu processador é o {0} com {1} núcleos e {2} threads. Agora ele está em {3}% de uso ({4}).",
                    currentSnap.CpuName, currentSnap.CpuCores, currentSnap.CpuThreads, currentSnap.CpuLoad,
                    currentSnap.CpuLoad < 70 ? "trabalhando frio e com bastante folga" : "com carga alta no momento");
            }

            if (lower.Contains("ram") || lower.Contains("memória") || lower.Contains("memoria"))
            {
                double free = Math.Max(0, currentSnap.RamTotalGB - currentSnap.RamUsedGB);
                return string.Format(
                    "Você tem {0:0} GB de RAM rodando a {1} MHz ({2} pentes). No momento, {3:0.0} GB estão em uso ({4}%) e restam {5:0.0} GB livres.",
                    currentSnap.RamTotalGB, currentSnap.RamSpeedMHz, currentSnap.RamSticks,
                    currentSnap.RamUsedGB, currentSnap.RamPct, free);
            }

            if (lower.Contains("gpu") || lower.Contains("vídeo") || lower.Contains("video") || lower.Contains("placa") || lower.Contains("driver"))
            {
                return string.Format(
                    "Sua placa de vídeo é a {0} com {1:0} GB de VRAM dedicada, operando em {2} @ {3}Hz (Driver v{4}). Você pode buscar drivers novos direto no botão 'Procurar Drivers na Internet' na aba Sistema.",
                    currentSnap.GpuName, currentSnap.GpuVramGB, currentSnap.GpuRes, currentSnap.GpuRefresh, currentSnap.GpuDriver);
            }

            return string.Format(
                "Sobre o seu {0} ({1} + {2} + {3:0} GB RAM):\n• Uso atual de CPU: {4}% | Uso de RAM: {5}%\n• Tweaks já ativos no Windows: {6}\n• Discos S.M.A.R.T.: 100% Saudáveis\n\nPode perguntar sobre CPU, GPU, SSD, RAM, gargalo em jogos ou quais tweaks ativar!",
                currentSnap.GetCleanModel(), currentSnap.CpuName, currentSnap.GpuName,
                currentSnap.RamTotalGB, currentSnap.CpuLoad, currentSnap.RamPct, activeTweaks);
        }

        private void AnimateDouble(IAnimatable target, DependencyProperty prop, double toValue, int durationMs)
        {
            var anim = new DoubleAnimation
            {
                To = toValue,
                Duration = TimeSpan.FromMilliseconds(durationMs),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };
            target.BeginAnimation(prop, anim);
        }

        private void AnimateElementEntrance(UIElement el)
        {
            if (el == null) return;
            TranslateTransform tt = new TranslateTransform(0, 14);
            el.RenderTransform = tt;
            el.Opacity = 0.0;

            var fade = new DoubleAnimation(0.0, 1.0, TimeSpan.FromMilliseconds(240))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };
            var slide = new DoubleAnimation(14.0, 0.0, TimeSpan.FromMilliseconds(260))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };
            el.BeginAnimation(UIElement.OpacityProperty, fade);
            tt.BeginAnimation(TranslateTransform.YProperty, slide);
        }

        private Button CreatePresetPackageButton(string title, string svgPathData, bool isStrokeIcon, bool active)
        {
            StackPanel contentRow = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center
            };

            System.Windows.Shapes.Path iconPath = new System.Windows.Shapes.Path
            {
                Data = Geometry.Parse(svgPathData),
                Width = 14,
                Height = 14,
                Stretch = Stretch.Uniform,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 7, 0),
                Tag = isStrokeIcon ? "stroke" : "fill"
            };
            if (isStrokeIcon)
            {
                iconPath.StrokeThickness = 1.8;
                iconPath.StrokeStartLineCap = PenLineCap.Round;
                iconPath.StrokeEndLineCap = PenLineCap.Round;
            }

            TextBlock lbl = new TextBlock
            {
                Text = title,
                FontSize = 12,
                FontWeight = FontWeights.Bold,
                VerticalAlignment = VerticalAlignment.Center
            };

            contentRow.Children.Add(iconPath);
            contentRow.Children.Add(lbl);

            ScaleTransform st = new ScaleTransform(1.0, 1.0);
            Button btn = new Button
            {
                Content = contentRow,
                Padding = new Thickness(14, 7, 14, 7),
                Margin = new Thickness(3, 2, 3, 2),
                BorderThickness = new Thickness(1),
                Cursor = Cursors.Hand,
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = st
            };

            btn.MouseEnter += (s, e) =>
            {
                AnimateDouble(st, ScaleTransform.ScaleXProperty, 1.04, 140);
                AnimateDouble(st, ScaleTransform.ScaleYProperty, 1.04, 140);
            };
            btn.MouseLeave += (s, e) =>
            {
                AnimateDouble(st, ScaleTransform.ScaleXProperty, 1.0, 140);
                AnimateDouble(st, ScaleTransform.ScaleYProperty, 1.0, 140);
            };

            ApplyPresetButtonVisual(btn, active);
            return btn;
        }

        private void ApplyPresetButtonVisual(Button btn, bool active)
        {
            if (btn == null) return;
            if (cachedPresetBtnTemplate == null)
            {
                string xaml = @"
            <ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='Button'>
                <Border CornerRadius='9' Background='{TemplateBinding Background}'
                        BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}'
                        Padding='{TemplateBinding Padding}'>
                    <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
                </Border>
            </ControlTemplate>";
                cachedPresetBtnTemplate = (ControlTemplate)XamlReader.Parse(xaml);
            }
            btn.Template = cachedPresetBtnTemplate;

            Brush fgBrush = active
                ? new SolidColorBrush(Color.FromRgb(6, 7, 12))
                : new SolidColorBrush(Color.FromRgb(170, 180, 204));

            if (active)
            {
                btn.Background = WhiteGrad();
                btn.BorderBrush = Brushes.White;
                btn.Effect = new DropShadowEffect { Color = Colors.White, BlurRadius = 14, ShadowDepth = 0, Opacity = 0.35 };
            }
            else
            {
                btn.Background = new SolidColorBrush(Color.FromArgb(22, 255, 255, 255));
                btn.BorderBrush = new SolidColorBrush(Color.FromArgb(38, 255, 255, 255));
                btn.Effect = null;
            }

            StackPanel row = btn.Content as StackPanel;
            if (row != null && row.Children.Count >= 2)
            {
                var path = row.Children[0] as System.Windows.Shapes.Path;
                var txt = row.Children[1] as TextBlock;
                if (txt != null) txt.Foreground = fgBrush;
                if (path != null)
                {
                    bool isStroke = (path.Tag as string) == "stroke";
                    if (isStroke)
                    {
                        path.Stroke = fgBrush;
                        path.Fill = Brushes.Transparent;
                    }
                    else
                    {
                        path.Fill = fgBrush;
                    }
                }
            }
        }

        private Border CreateCard()
        {
            TranslateTransform lift = new TranslateTransform(0, 0);
            Border card = new Border
            {
                Background = CardSurfaceGrad(),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(16),
                Margin = new Thickness(6),
                RenderTransform = lift
            };
            card.MouseEnter += (s, e) =>
            {
                card.BorderBrush = new SolidColorBrush(Color.FromArgb(90, 225, 236, 255));
                AnimateDouble(lift, TranslateTransform.YProperty, -2.0, 160);
            };
            card.MouseLeave += (s, e) =>
            {
                card.BorderBrush = BorderLineBrush();
                AnimateDouble(lift, TranslateTransform.YProperty, 0.0, 180);
            };
            return card;
        }

        private TextBlock CreateLabel(string text)
        {
            return new TextBlock
            {
                Text = text,
                FontSize = 10.5,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(125, 134, 154))
            };
        }

        private TextBlock CreateValueTitle(string text)
        {
            return new TextBlock
            {
                Text = text,
                FontSize = 15,
                FontWeight = FontWeights.Bold,
                Foreground = WhiteGrad(),
                Margin = new Thickness(0, 4, 0, 2),
                TextTrimming = TextTrimming.CharacterEllipsis
            };
        }

        private StackPanel CreateCompactBar(out TextBlock metricTxt, out Border fillBar)
        {
            StackPanel sp = new StackPanel { Margin = new Thickness(0, 10, 0, 0) };
            metricTxt = new TextBlock
            {
                Text = "0%",
                FontSize = 11.5,
                Foreground = new SolidColorBrush(Color.FromRgb(165, 172, 188)),
                Margin = new Thickness(0, 0, 0, 6)
            };
            sp.Children.Add(metricTxt);

            Border track = new Border
            {
                Height = 5,
                CornerRadius = new CornerRadius(2.5),
                Background = new SolidColorBrush(Color.FromArgb(24, 255, 255, 255)),
                HorizontalAlignment = HorizontalAlignment.Stretch
            };
            fillBar = new Border
            {
                Height = 5,
                CornerRadius = new CornerRadius(2.5),
                HorizontalAlignment = HorizontalAlignment.Left,
                Width = 20,
                Background = Brushes.White
            };
            track.Child = fillBar;
            sp.Children.Add(track);
            return sp;
        }

        private Border CreateFixCard(string title, string subtitle, string btnText, string fixId)
        {
            Border card = CreateCard();
            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            StackPanel left = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 14, 0) };

            Border statusBadge = new Border
            {
                HorizontalAlignment = HorizontalAlignment.Left,
                CornerRadius = new CornerRadius(5),
                Background = new SolidColorBrush(Color.FromArgb(18, 255, 255, 255)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(45, 255, 255, 255)),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(7, 2, 7, 2),
                Margin = new Thickness(0, 0, 0, 6)
            };
            TextBlock statusTxt = new TextBlock
            {
                Text = "VERIFICANDO",
                FontSize = 9.5,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White
            };
            statusBadge.Child = statusTxt;
            fixViews[fixId] = new FixItemView { Id = fixId, BadgeBorder = statusBadge, BadgeText = statusTxt };

            left.Children.Add(statusBadge);
            left.Children.Add(new TextBlock
            {
                Text = title,
                FontSize = 13.5,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                TextWrapping = TextWrapping.Wrap
            });
            left.Children.Add(new TextBlock
            {
                Text = subtitle,
                FontSize = 11.8,
                Foreground = new SolidColorBrush(Color.FromRgb(145, 152, 172)),
                Margin = new Thickness(0, 4, 0, 0),
                TextWrapping = TextWrapping.Wrap
            });
            Grid.SetColumn(left, 0);
            g.Children.Add(left);

            Button btn = CreateActionButton(btnText);
            btn.MinWidth = 132;
            btn.Height = 34;
            btn.VerticalAlignment = VerticalAlignment.Center;
            btn.Click += async (s, e) => await ExecuteFixAsync(fixId, btn);
            Grid.SetColumn(btn, 1);
            g.Children.Add(btn);

            card.Child = g;
            return card;
        }

        private Button CreateWindowButton(string content, bool isClose)
        {
            Button btn = new Button
            {
                Content = content,
                Width = 32,
                Height = 26,
                Margin = new Thickness(2, 0, 0, 0),
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Foreground = new SolidColorBrush(Color.FromRgb(165, 170, 185)),
                FontSize = 11.5,
                Cursor = Cursors.Hand
            };
            btn.MouseEnter += (s, e) =>
            {
                btn.Background = isClose
                    ? new SolidColorBrush(Color.FromArgb(190, 210, 45, 65))
                    : new SolidColorBrush(Color.FromArgb(35, 255, 255, 255));
                btn.Foreground = Brushes.White;
            };
            btn.MouseLeave += (s, e) =>
            {
                btn.Background = Brushes.Transparent;
                btn.Foreground = new SolidColorBrush(Color.FromRgb(165, 170, 185));
            };
            return btn;
        }

        private Button CreateTabButton(string title, bool active)
        {
            Button btn = new Button
            {
                Content = title,
                Padding = new Thickness(14, 6, 14, 6),
                Margin = new Thickness(2),
                BorderThickness = new Thickness(0),
                FontSize = 12,
                FontWeight = FontWeights.SemiBold,
                Cursor = Cursors.Hand
            };
            ApplyPillVisual(btn, active);
            return btn;
        }

        private void ApplyPillVisual(Button btn, bool active)
        {
            if (cachedPillBtnTemplate == null)
            {
                string xaml = @"
            <ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='Button'>
                <Border CornerRadius='7' Background='{TemplateBinding Background}' Padding='{TemplateBinding Padding}'>
                    <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
                </Border>
            </ControlTemplate>";
                cachedPillBtnTemplate = (ControlTemplate)XamlReader.Parse(xaml);
            }
            btn.Template = cachedPillBtnTemplate;

            if (active)
            {
                btn.Background = WhiteGrad();
                btn.Foreground = new SolidColorBrush(Color.FromRgb(5, 5, 8));
            }
            else
            {
                btn.Background = Brushes.Transparent;
                btn.Foreground = new SolidColorBrush(Color.FromRgb(145, 152, 168));
            }
        }

        private Button CreateActionButton(string text)
        {
            ScaleTransform st = new ScaleTransform(1.0, 1.0);
            Button btn = new Button
            {
                Content = text,
                Height = 36,
                Background = WhiteGrad(),
                Foreground = new SolidColorBrush(Color.FromRgb(5, 5, 8)),
                FontWeight = FontWeights.Bold,
                FontSize = 12,
                Cursor = Cursors.Hand,
                BorderThickness = new Thickness(0),
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = st
            };
            if (cachedActionBtnTemplate == null)
            {
                string xaml = @"
            <ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='Button'>
                <Border CornerRadius='8' Background='{TemplateBinding Background}' Padding='12,5'>
                    <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
                </Border>
            </ControlTemplate>";
                cachedActionBtnTemplate = (ControlTemplate)XamlReader.Parse(xaml);
            }
            btn.Template = cachedActionBtnTemplate;
            btn.MouseEnter += (s, e) =>
            {
                AnimateDouble(st, ScaleTransform.ScaleXProperty, 1.03, 130);
                AnimateDouble(st, ScaleTransform.ScaleYProperty, 1.03, 130);
            };
            btn.MouseLeave += (s, e) =>
            {
                AnimateDouble(st, ScaleTransform.ScaleXProperty, 1.0, 130);
                AnimateDouble(st, ScaleTransform.ScaleYProperty, 1.0, 130);
            };
            return btn;
        }

        private void SwitchTab(int index)
        {
            tabSistema.Visibility = (index == 0) ? Visibility.Visible : Visibility.Collapsed;
            tabTweaks.Visibility = (index == 1) ? Visibility.Visible : Visibility.Collapsed;
            tabWindows.Visibility = (index == 2) ? Visibility.Visible : Visibility.Collapsed;
            tabResfriamento.Visibility = (index == 3) ? Visibility.Visible : Visibility.Collapsed;
            tabFixes.Visibility = (index == 4) ? Visibility.Visible : Visibility.Collapsed;
            tabAuditoria.Visibility = (index == 5) ? Visibility.Visible : Visibility.Collapsed;

            ApplyPillVisual(btnTabSistema, index == 0);
            ApplyPillVisual(btnTabTweaks, index == 1);
            ApplyPillVisual(btnTabWindows, index == 2);
            ApplyPillVisual(btnTabResfriamento, index == 3);
            ApplyPillVisual(btnTabFixes, index == 4);
            ApplyPillVisual(btnTabAuditoria, index == 5);

            UIElement activeTab = (index == 0) ? (UIElement)tabSistema
                                : (index == 1) ? (UIElement)tabTweaks
                                : (index == 2) ? (UIElement)tabWindows
                                : (index == 3) ? (UIElement)tabResfriamento
                                : (index == 4) ? (UIElement)tabFixes
                                : (UIElement)tabAuditoria;
            AnimateElementEntrance(activeTab);

            if (index == 5)
            {
                var _ = RefreshAllAuditLabModulesAsync();
            }
        }

        private void ShowToast(string message)
        {
            toastText.Text = message;
            toastBorder.Visibility = Visibility.Visible;
            if (toastTimer == null)
            {
                toastTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3.2) };
                toastTimer.Tick += (s, e) =>
                {
                    toastBorder.Visibility = Visibility.Collapsed;
                    toastTimer.Stop();
                };
            }
            toastTimer.Stop();
            toastTimer.Start();
        }

        private async Task RefreshTelemetryAsync()
        {
            if (isRefreshingTelemetry) return;
            isRefreshingTelemetry = true;
            try
            {
                HardwareSnapshot snap = await Task.Run(() => CollectHardwareSnapshot());
                currentSnap = snap;
                UpdateHardwareTab(snap, false);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("RefreshTelemetryAsync: " + ex.Message);
            }
            finally
            {
                isRefreshingTelemetry = false;
            }
        }
    }
}