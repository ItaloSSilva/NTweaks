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
        public List<Border> RowBorders = new List<Border>();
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
        public string Title;
        public string Subtitle;
        public Border CardBorder;
        public Border BadgeBorder;
        public TextBlock BadgeText;
    }

    public class NavItemControls
    {
        public int Index;
        public Button Button;
        public Border AccentBar;
        public TextBlock LabelText;
        public Border BadgeBorder;
        public TextBlock BadgeText;
    }

    public class Program
    {
        [STAThread]
        public static void Main()
        {
            int tier = RenderCapability.Tier >> 16;
            bool lowEnd = (tier < 2 || Environment.ProcessorCount <= 4);
            Timeline.DesiredFrameRateProperty.OverrideMetadata(
                typeof(Timeline),
                new FrameworkPropertyMetadata { DefaultValue = lowEnd ? 30 : 60 });

            Application app = new Application();
            LunarWindow win = new LunarWindow();
            app.Run(win);
        }
    }

    public partial class LunarWindow : Window
    {
        private Grid mainLayerGrid;
        private Canvas ambientCanvas;
        private Ellipse ambientGlowOrb1;
        private Ellipse ambientGlowOrb2;
        private Stopwatch renderClock;
        private double lastRenderSec = 0;
        private ScrollViewer mainScrollViewer;

        // Splash & System Popup
        private Border splashOverlay;
        private Canvas prismStageCanvas;
        private RotateTransform splashRingInnerRot;
        private RotateTransform splashRingOuterRot;
        private Ellipse splashCoronaHalo;
        private TextBlock txtMoonPhaseName;
        private TextBlock txtSplashPct;
        private Border barSplashFill;

        private Border popupOverlay;
        private TextBlock txtPopupType;
        private TextBlock txtPopupModel;
        private TextBlock txtPopupOs;

        // Tabs & Navigation Rail
        private Panel tabSistema;
        private Panel tabSmartDisk;
        private Panel tabTweaks;
        private Panel tabWindows;
        private Panel tabResfriamento;
        private Panel tabFixes;
        private Panel tabAuditoria;
        private Panel tabParagon;
        private Panel tabAppsHistory;
        private Panel tabStorage;

        private Grid tweaksHostGrid;
        private Grid windowsHostGrid;
        private Grid coolingHostGrid;

        private List<NavItemControls> navItems = new List<NavItemControls>();
        private TextBlock txtNavTweaksLabel;
        private TextBlock txtNavWindowsLabel;
        private TextBlock txtBadgeSistema;
        private TextBlock txtBadgeSmart;
        private TextBlock txtBadgeTweaks;
        private TextBlock txtBadgeWindows;
        private TextBlock txtBadgeCooling;
        private TextBlock txtBadgeFixes;
        private TextBlock txtBadgeAudit;
        private TextBlock txtBadgeParagon;
        private TextBlock txtBadgeHistory;
        private TextBlock txtBadgeStorage;
        private TextBox txtQuickSearch;
        private TextBlock txtSearchPlaceholder;
        private TextBlock txtSearchClearHint;
        private Button btnQuickRestoreRail;
        private int currentTabIndex = 0;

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

        // Top Bar Dynamic Status Pill & Hardware UI Fields
        private TextBlock txtSysDevice;
        private TextBlock txtSysOs;
        private TextBlock txtSysLiveTelemetry;

        private TextBlock txtCpuName;
        private TextBlock txtCpuMetric;
        private TextBlock txtCpuPctBig;
        private System.Windows.Shapes.Path arcCpu;
        private Ellipse trackCpu;
        private Ellipse discCpu;
        private Border logoCpuHost;

        private TextBlock txtGpuName;
        private TextBlock txtGpuMetric;
        private TextBlock txtGpuVramBig;
        private System.Windows.Shapes.Path arcGpu;
        private Ellipse trackGpu;
        private Ellipse discGpu;
        private Border logoGpuHost;

        private TextBlock txtRamName;
        private TextBlock txtRamMetric;
        private TextBlock txtRamPctBig;
        private System.Windows.Shapes.Path arcRam;
        private Ellipse trackRam;
        private Ellipse discRam;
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

        // Frozen Design System Brushes, Fonts & Cached ControlTemplates (120 FPS zero-GC)
        private static readonly FontFamily FontUi = new FontFamily("Segoe UI");
        private static readonly FontFamily FontMono = new FontFamily("Consolas");

        private static LinearGradientBrush cachedWhiteGrad;
        private static SolidColorBrush cachedObsidianCanvas;
        private static DrawingBrush cachedDotMatrixBrush;
        private static SolidColorBrush cachedSurfacePanel;
        private static SolidColorBrush cachedSurfaceBento;
        private static SolidColorBrush cachedSurfaceWell;
        private static SolidColorBrush cachedHairlineBorder;
        private static LinearGradientBrush cachedBentoRimBorder;
        private static SolidColorBrush cachedAzure;
        private static SolidColorBrush cachedAzureHover;
        private static LinearGradientBrush cachedAzureGrad;
        private static SolidColorBrush cachedAzureSubtle;
        private static SolidColorBrush cachedAzureBorder;
        private static SolidColorBrush cachedNavActiveBg;

        private static SolidColorBrush cachedOptimal;
        private static SolidColorBrush cachedOptimalTrack;
        private static SolidColorBrush cachedOptimalDisc;
        private static SolidColorBrush cachedWarning;
        private static SolidColorBrush cachedWarningTrack;
        private static SolidColorBrush cachedWarningDisc;
        private static SolidColorBrush cachedCritical;
        private static SolidColorBrush cachedCriticalTrack;
        private static SolidColorBrush cachedCriticalDisc;

        private static SolidColorBrush cachedTextPrimary;
        private static SolidColorBrush cachedTextSecondary;
        private static SolidColorBrush cachedTextFaint;

        private static ControlTemplate cachedPresetBtnTemplate;
        private static ControlTemplate cachedNavBtnTemplate;
        private static ControlTemplate cachedActionBtnTemplate;
        private static ControlTemplate cachedSecondaryBtnTemplate;
        private static ControlTemplate cachedCheckBoxTemplate;
        private static ControlTemplate cachedWindowBtnTemplate;

        private EventHandler ambientRenderHandler;
        private bool isRefreshingTelemetry = false;
        private bool isRefreshingAuditLab = false;

        public LunarWindow()
        {
            Title = "NTweaks";
            Width = 1160;
            Height = 800;
            MinWidth = 980;
            MinHeight = 680;
            FontFamily = FontUi;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.CanResize;
            Background = new SolidColorBrush(Color.FromRgb(13, 13, 13));
            System.Windows.Shell.WindowChrome chrome = new System.Windows.Shell.WindowChrome();
            chrome.CaptionHeight = 0;
            chrome.ResizeBorderThickness = new Thickness(6);
            chrome.GlassFrameThickness = new Thickness(1);
            chrome.CornerRadius = new CornerRadius(12);
            System.Windows.Shell.WindowChrome.SetWindowChrome(this, chrome);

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

            PreviewKeyDown += (s, e) =>
            {
                if (e.Key == Key.OemQuestion || e.Key == Key.Divide)
                {
                    if (!(Keyboard.FocusedElement is TextBox) && txtQuickSearch != null && mainLayerGrid.Visibility == Visibility.Visible)
                    {
                        txtQuickSearch.Focus();
                        e.Handled = true;
                    }
                }
                else if (e.Key == Key.Escape && txtQuickSearch != null && !string.IsNullOrEmpty(txtQuickSearch.Text))
                {
                    txtQuickSearch.Text = "";
                    e.Handled = true;
                }
            };

            Loaded += async (s, e) =>
            {
                try
                {
                    StartAmbientRenderLoop();
                    await RunStartupIdentificationAsync();
                    var _updTask = CheckAndShowAutoUpdaterPillAsync();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("LunarWindow.Loaded: " + ex.Message);
                }
            };

            Closed += (s, e) =>
            {
                if (ambientRenderHandler != null)
                {
                    DetachAmbient();
                    ambientRenderHandler = null;
                }
                if (telemetryTimer != null) telemetryTimer.Stop();
                if (toastTimer != null) toastTimer.Stop();
                if (gameAutoMonitorTimer != null) gameAutoMonitorTimer.Stop();
            };
        }

        // ==========================================
        // FROZEN DESIGN SYSTEM PALETTE (ORIGINKIT + TEMPLENS + SKIPER)
        // ==========================================
        private static SolidColorBrush FreezeBrush(byte a, byte r, byte g, byte b)
        {
            var br = new SolidColorBrush(Color.FromArgb(a, r, g, b));
            br.Freeze();
            return br;
        }

        private static SolidColorBrush FreezeBrush(byte r, byte g, byte b)
        {
            var br = new SolidColorBrush(Color.FromRgb(r, g, b));
            br.Freeze();
            return br;
        }

        private LinearGradientBrush WhiteGrad()
        {
            if (cachedWhiteGrad == null)
            {
                var br = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(0, 1) };
                br.GradientStops.Add(new GradientStop(Color.FromRgb(244, 244, 245), 0.0));
                br.GradientStops.Add(new GradientStop(Color.FromRgb(183, 183, 184), 1.0));
                br.Freeze();
                cachedWhiteGrad = br;
            }
            return cachedWhiteGrad;
        }

        private SolidColorBrush BrObsidianCanvas()
        {
            if (cachedObsidianCanvas == null) cachedObsidianCanvas = FreezeBrush(13, 13, 13); // #0D0D0D
            return cachedObsidianCanvas;
        }

        private DrawingBrush BrDotMatrixCanvas()
        {
            if (cachedDotMatrixBrush == null)
            {
                DrawingGroup dg = new DrawingGroup();
                dg.Children.Add(new GeometryDrawing(BrObsidianCanvas(), null, new RectangleGeometry(new Rect(0, 0, 16, 16))));
                dg.Children.Add(new GeometryDrawing(FreezeBrush(11, 255, 255, 255), null, new EllipseGeometry(new Point(8, 8), 0.7, 0.7)));
                dg.Freeze();

                var db = new DrawingBrush(dg)
                {
                    TileMode = TileMode.Tile,
                    Viewport = new Rect(0, 0, 16, 16),
                    ViewportUnits = BrushMappingMode.Absolute,
                    Stretch = Stretch.None
                };
                db.Freeze();
                cachedDotMatrixBrush = db;
            }
            return cachedDotMatrixBrush;
        }

        private SolidColorBrush BrSurfacePanel()
        {
            if (cachedSurfacePanel == null) cachedSurfacePanel = FreezeBrush(22, 22, 24); // #161618
            return cachedSurfacePanel;
        }

        private SolidColorBrush BrSurfaceBento()
        {
            if (cachedSurfaceBento == null) cachedSurfaceBento = FreezeBrush(29, 29, 32); // #1D1D20
            return cachedSurfaceBento;
        }

        private SolidColorBrush BrSurfaceWell()
        {
            if (cachedSurfaceWell == null) cachedSurfaceWell = FreezeBrush(18, 18, 20); // #121214
            return cachedSurfaceWell;
        }

        private SolidColorBrush BorderLineBrush()
        {
            if (cachedHairlineBorder == null) cachedHairlineBorder = FreezeBrush(42, 42, 45); // #2A2A2D
            return cachedHairlineBorder;
        }

        private LinearGradientBrush BrBentoRimBorder()
        {
            if (cachedBentoRimBorder == null)
            {
                var br = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(0, 1) };
                br.GradientStops.Add(new GradientStop(Color.FromArgb(24, 255, 255, 255), 0.0));
                br.GradientStops.Add(new GradientStop(Color.FromRgb(42, 42, 45), 0.08));
                br.GradientStops.Add(new GradientStop(Color.FromRgb(42, 42, 45), 1.0));
                br.Freeze();
                cachedBentoRimBorder = br;
            }
            return cachedBentoRimBorder;
        }

        private SolidColorBrush BrAzure()
        {
            if (cachedAzure == null) cachedAzure = FreezeBrush(14, 165, 233); // #0EA5E9
            return cachedAzure;
        }

        private SolidColorBrush BrAzureHover()
        {
            if (cachedAzureHover == null) cachedAzureHover = FreezeBrush(0, 144, 255); // #0090FF
            return cachedAzureHover;
        }

        private LinearGradientBrush BrAzureGrad()
        {
            if (cachedAzureGrad == null)
            {
                var br = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(1, 0) };
                br.GradientStops.Add(new GradientStop(Color.FromRgb(14, 165, 233), 0.0));
                br.GradientStops.Add(new GradientStop(Color.FromRgb(0, 144, 255), 1.0));
                br.Freeze();
                cachedAzureGrad = br;
            }
            return cachedAzureGrad;
        }

        private SolidColorBrush BrAzureSubtle()
        {
            if (cachedAzureSubtle == null) cachedAzureSubtle = FreezeBrush(26, 14, 165, 233);
            return cachedAzureSubtle;
        }

        private SolidColorBrush BrAzureBorder()
        {
            if (cachedAzureBorder == null) cachedAzureBorder = FreezeBrush(115, 14, 165, 233);
            return cachedAzureBorder;
        }

        private SolidColorBrush BrNavActiveBg()
        {
            if (cachedNavActiveBg == null) cachedNavActiveBg = FreezeBrush(31, 36, 45); // #1F242D
            return cachedNavActiveBg;
        }

        private SolidColorBrush BrOptimal()
        {
            if (cachedOptimal == null) cachedOptimal = FreezeBrush(75, 230, 129); // #4BE681
            return cachedOptimal;
        }

        private SolidColorBrush BrOptimalTrack()
        {
            if (cachedOptimalTrack == null) cachedOptimalTrack = FreezeBrush(11, 46, 23); // #0B2E17
            return cachedOptimalTrack;
        }

        private SolidColorBrush BrOptimalDisc()
        {
            if (cachedOptimalDisc == null) cachedOptimalDisc = FreezeBrush(32, 48, 39); // #203027
            return cachedOptimalDisc;
        }

        private SolidColorBrush BrWarning()
        {
            if (cachedWarning == null) cachedWarning = FreezeBrush(230, 215, 75); // #E6D74B
            return cachedWarning;
        }

        private SolidColorBrush BrWarningTrack()
        {
            if (cachedWarningTrack == null) cachedWarningTrack = FreezeBrush(43, 39, 11); // #2B270B
            return cachedWarningTrack;
        }

        private SolidColorBrush BrWarningDisc()
        {
            if (cachedWarningDisc == null) cachedWarningDisc = FreezeBrush(42, 38, 18); // #2A2612
            return cachedWarningDisc;
        }

        private SolidColorBrush BrCritical()
        {
            if (cachedCritical == null) cachedCritical = FreezeBrush(255, 90, 95); // #FF5A5F
            return cachedCritical;
        }

        private SolidColorBrush BrCriticalTrack()
        {
            if (cachedCriticalTrack == null) cachedCriticalTrack = FreezeBrush(51, 18, 20); // #331214
            return cachedCriticalTrack;
        }

        private SolidColorBrush BrCriticalDisc()
        {
            if (cachedCriticalDisc == null) cachedCriticalDisc = FreezeBrush(45, 20, 22); // #2D1416
            return cachedCriticalDisc;
        }

        private SolidColorBrush BrTextPrimary()
        {
            if (cachedTextPrimary == null) cachedTextPrimary = FreezeBrush(244, 244, 245); // #F4F4F5
            return cachedTextPrimary;
        }

        private SolidColorBrush BrTextSecondary()
        {
            if (cachedTextSecondary == null) cachedTextSecondary = FreezeBrush(183, 183, 184); // #B7B7B8
            return cachedTextSecondary;
        }

        private SolidColorBrush BrTextFaint()
        {
            if (cachedTextFaint == null) cachedTextFaint = FreezeBrush(107, 107, 116); // #6B6B74
            return cachedTextFaint;
        }

        // ==========================================
        // MAIN SHELL (SKIPER TOP BAR + ORIGINKIT RAIL)
        // ==========================================
        private void BuildInterface()
        {
            Border outer = new Border
            {
                CornerRadius = new CornerRadius(0),
                Background = BrObsidianCanvas(),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(1),
                Margin = new Thickness(0),
                ClipToBounds = true
            };

            Grid masterGrid = new Grid();
            masterGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(48) });
            masterGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            // Subtle 4% dot-matrix canvas + minimal drifting azure glow
            Border dotBackdrop = new Border
            {
                Background = BrDotMatrixCanvas(),
                IsHitTestVisible = false
            };
            Grid.SetRowSpan(dotBackdrop, 2);
            masterGrid.Children.Add(dotBackdrop);

            ambientCanvas = BuildMinimalAmbientCanvas();
            Grid.SetRowSpan(ambientCanvas, 2);
            masterGrid.Children.Add(ambientCanvas);

            // ==========================================
            // SKIPER TOP BAR (48px)
            // ==========================================
            Border titleBar = new Border
            {
                Background = BrSurfacePanel(),
                CornerRadius = new CornerRadius(16, 16, 0, 0),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(0, 0, 0, 1),
                Padding = new Thickness(16, 0, 12, 0)
            };
            titleBar.MouseLeftButtonDown += (s, e) =>
            {
                if (e.OriginalSource is Button) return;
                if (e.ClickCount == 2)
                    WindowState = (WindowState == WindowState.Maximized) ? WindowState.Normal : WindowState.Maximized;
                else
                    DragMove();
            };

            Grid topBarGrid = new Grid();
            topBarGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            topBarGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            topBarGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // Left: Geometric N Prism mark + NTweaks + Emerald Status Dot
            StackPanel titleLeft = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Canvas prismLogo = BuildNPrismVectorMark(22);
            prismLogo.Margin = new Thickness(0, 0, 10, 0);

            TextBlock appCaption = new TextBlock
            {
                Text = "NTweaks",
                Foreground = BrTextPrimary(),
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                VerticalAlignment = VerticalAlignment.Center
            };

            Ellipse statusDot = new Ellipse
            {
                Width = 6,
                Height = 6,
                Fill = BrOptimal(),
                Margin = new Thickness(8, 1, 0, 0),
                VerticalAlignment = VerticalAlignment.Center,
                ToolTip = "Motor de diagnóstico e registro ativo"
            };
            titleLeft.Children.Add(prismLogo);
            titleLeft.Children.Add(appCaption);
            titleLeft.Children.Add(statusDot);
            Grid.SetColumn(titleLeft, 0);
            topBarGrid.Children.Add(titleLeft);

            // Center: Skiper Dynamic Status Pill
            Border sysMetaPill = new Border
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Background = BrSurfaceWell(),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(14, 5, 14, 5)
            };
            StackPanel sysMeta = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center
            };
            Ellipse pillDot = new Ellipse
            {
                Width = 6,
                Height = 6,
                Fill = BrOptimal(),
                Margin = new Thickness(0, 0, 8, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            txtSysDevice = new TextBlock
            {
                Text = "PC",
                FontSize = 11.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = BrTextPrimary(),
                VerticalAlignment = VerticalAlignment.Center
            };
            TextBlock dotSep1 = new TextBlock
            {
                Text = "  ·  ",
                FontSize = 11.5,
                Foreground = BrTextFaint(),
                VerticalAlignment = VerticalAlignment.Center
            };
            txtSysLiveTelemetry = new TextBlock
            {
                Text = "CPU --% · RAM -- GB",
                FontSize = 11.2,
                FontFamily = FontMono,
                Foreground = BrAzure(),
                VerticalAlignment = VerticalAlignment.Center
            };
            TextBlock dotSep2 = new TextBlock
            {
                Text = "  ·  ",
                FontSize = 11.5,
                Foreground = BrTextFaint(),
                VerticalAlignment = VerticalAlignment.Center
            };
            txtSysOs = new TextBlock
            {
                Text = "Windows",
                FontSize = 11.2,
                Foreground = BrTextSecondary(),
                VerticalAlignment = VerticalAlignment.Center
            };
            sysMeta.Children.Add(pillDot);
            sysMeta.Children.Add(txtSysDevice);
            sysMeta.Children.Add(dotSep1);
            sysMeta.Children.Add(txtSysLiveTelemetry);
            sysMeta.Children.Add(dotSep2);
            sysMeta.Children.Add(txtSysOs);
            sysMetaPill.Child = sysMeta;
            Grid.SetColumn(sysMetaPill, 1);
            topBarGrid.Children.Add(sysMetaPill);

            // Right: Auto-Updater Pill + 32x32 Squircle Window Controls
            StackPanel winBtns = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };

            updatePillBorder = new Border
            {
                CornerRadius = new CornerRadius(10),
                Background = BrNavActiveBg(),
                BorderBrush = BrAzure(),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(10, 4, 10, 4),
                Margin = new Thickness(0, 0, 10, 0),
                Cursor = Cursors.Hand,
                Visibility = Visibility.Collapsed,
                ToolTip = "Clique para abrir a nova Release oficial no GitHub"
            };
            txtUpdatePillLabel = new TextBlock
            {
                Text = "Atualização disponível",
                FontSize = 10.5,
                FontFamily = FontMono,
                FontWeight = FontWeights.Bold,
                Foreground = BrAzure()
            };
            updatePillBorder.Child = txtUpdatePillLabel;
            updatePillBorder.MouseLeftButtonUp += (s, e) =>
            {
                try { Process.Start(new ProcessStartInfo(latestReleaseUrl) { UseShellExecute = true }); }
                catch (Exception ex) { Debug.WriteLine("OpenReleaseUrl: " + ex.Message); }
            };
            winBtns.Children.Add(updatePillBorder);

            Button btnMin = CreateWindowButton("—", false);
            btnMin.Click += (s, e) => WindowState = WindowState.Minimized;
            Button btnMax = CreateWindowButton("▢", false);
            btnMax.Click += (s, e) => WindowState = (WindowState == WindowState.Maximized) ? WindowState.Normal : WindowState.Maximized;
            Button btnClose = CreateWindowButton("✕", true);
            btnClose.Click += (s, e) => Close();
            winBtns.Children.Add(btnMin);
            winBtns.Children.Add(btnMax);
            winBtns.Children.Add(btnClose);
            Grid.SetColumn(winBtns, 2);
            topBarGrid.Children.Add(winBtns);

            titleBar.Child = topBarGrid;
            Grid.SetRow(titleBar, 0);
            masterGrid.Children.Add(titleBar);

            // ==========================================
            // BODY HOST
            // ==========================================
            Grid bodyHost = new Grid();
            Grid.SetRow(bodyHost, 1);

            mainLayerGrid = new Grid { Visibility = Visibility.Collapsed };
            mainLayerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(228) });
            mainLayerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // ==========================================
            // ORIGINKIT LEFT RAIL (228px)
            // ==========================================
            Border leftRail = new Border
            {
                Background = BrSurfacePanel(),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(0, 0, 1, 0),
                Padding = new Thickness(12, 14, 12, 14)
            };
            Grid railGrid = new Grid();
            railGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Search
            railGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // Nav Pills
            railGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Bottom Restore Card

            // 1. "/" Quick Search Input Box
            Border searchBoxBorder = new Border
            {
                Background = BrSurfaceWell(),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(10, 6, 8, 6),
                Margin = new Thickness(0, 0, 0, 14)
            };
            Grid searchGrid = new Grid();
            searchGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            searchGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            txtSearchPlaceholder = new TextBlock
            {
                Text = "Buscar tweaks...",
                FontSize = 12,
                Foreground = BrTextFaint(),
                VerticalAlignment = VerticalAlignment.Center,
                IsHitTestVisible = false
            };
            txtQuickSearch = new TextBox
            {
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Foreground = BrTextPrimary(),
                CaretBrush = BrAzure(),
                FontSize = 12,
                VerticalAlignment = VerticalAlignment.Center
            };
            txtQuickSearch.GotFocus += (s, e) => searchBoxBorder.BorderBrush = BrAzure();
            txtQuickSearch.LostFocus += (s, e) => searchBoxBorder.BorderBrush = BorderLineBrush();
            txtQuickSearch.TextChanged += (s, e) =>
            {
                bool hasText = !string.IsNullOrEmpty(txtQuickSearch.Text);
                txtSearchPlaceholder.Visibility = hasText ? Visibility.Collapsed : Visibility.Visible;
                txtSearchClearHint.Text = hasText ? "ESC" : "/";
                ApplySearchFilter(txtQuickSearch.Text);
            };
            Grid.SetColumn(txtSearchPlaceholder, 0);
            Grid.SetColumn(txtQuickSearch, 0);
            searchGrid.Children.Add(txtSearchPlaceholder);
            searchGrid.Children.Add(txtQuickSearch);

            Border keycapBadge = new Border
            {
                Background = BrSurfaceBento(),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(5),
                Padding = new Thickness(6, 1, 6, 1),
                VerticalAlignment = VerticalAlignment.Center,
                Cursor = Cursors.Hand
            };
            txtSearchClearHint = new TextBlock
            {
                Text = "/",
                FontSize = 10.5,
                FontFamily = FontMono,
                FontWeight = FontWeights.Bold,
                Foreground = BrTextFaint()
            };
            keycapBadge.Child = txtSearchClearHint;
            keycapBadge.MouseLeftButtonUp += (s, e) =>
            {
                if (!string.IsNullOrEmpty(txtQuickSearch.Text)) txtQuickSearch.Text = "";
                else txtQuickSearch.Focus();
            };
            Grid.SetColumn(keycapBadge, 1);
            searchGrid.Children.Add(keycapBadge);
            searchBoxBorder.Child = searchGrid;
            Grid.SetRow(searchBoxBorder, 0);
            railGrid.Children.Add(searchBoxBorder);

            // 2. Vertical Navigation Pills
            StackPanel navList = new StackPanel();
            navList.Children.Add(new TextBlock
            {
                Text = "NAVEGAÇÃO",
                FontSize = 10,
                FontWeight = FontWeights.Bold,
                Foreground = BrTextFaint(),
                Margin = new Thickness(8, 0, 0, 8)
            });

            navItems.Clear();
            TextBlock lblDummy;
            navList.Children.Add(CreateRailNavItem(0, "Sistema", "SYS", true, out lblDummy, out txtBadgeSistema));
            navList.Children.Add(CreateRailNavItem(1, "Discos SMART", "--", false, out lblDummy, out txtBadgeSmart));
            navList.Children.Add(CreateRailNavItem(9, "Armazenamento", "GB", false, out lblDummy, out txtBadgeStorage));
            navList.Children.Add(CreateRailNavItem(2, "Tweaks", "0/0", false, out txtNavTweaksLabel, out txtBadgeTweaks));
            navList.Children.Add(CreateRailNavItem(3, "Windows", "0/0", false, out txtNavWindowsLabel, out txtBadgeWindows));
            navList.Children.Add(CreateRailNavItem(4, "Resfriamento", "0/0", false, out lblDummy, out txtBadgeCooling));
            navList.Children.Add(CreateRailNavItem(5, "Fixes", "6", false, out lblDummy, out txtBadgeFixes));
            navList.Children.Add(CreateRailNavItem(6, "Auditoria", "7", false, out lblDummy, out txtBadgeAudit));
            navList.Children.Add(CreateRailNavItem(7, "Modo PRO", "PRO", false, out lblDummy, out txtBadgeParagon));
            navList.Children.Add(CreateRailNavItem(8, "Apps & Histórico", "LOG", false, out lblDummy, out txtBadgeHistory));

            Grid.SetRow(navList, 1);
            railGrid.Children.Add(navList);

            // 3. Anchored Bottom Mini Card (Restore Point + Watermark)
            StackPanel railFooter = new StackPanel();
            Border restoreMiniCard = new Border
            {
                Background = BrSurfaceWell(),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(12, 10, 12, 10),
                Margin = new Thickness(0, 8, 0, 10)
            };
            StackPanel restoreSp = new StackPanel();
            StackPanel restoreHead = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 4) };
            restoreHead.Children.Add(new Ellipse
            {
                Width = 6,
                Height = 6,
                Fill = BrOptimal(),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 6, 0)
            });
            restoreHead.Children.Add(new TextBlock
            {
                Text = "COFRE DE SEGURANÇA",
                FontSize = 9.5,
                FontWeight = FontWeights.Bold,
                Foreground = BrTextFaint()
            });
            restoreSp.Children.Add(restoreHead);
            restoreSp.Children.Add(new TextBlock
            {
                Text = "Crie um ponto antes de otimizar.",
                FontSize = 11,
                Foreground = BrTextSecondary(),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 8)
            });
            btnQuickRestoreRail = CreateSecondaryButton("Ponto de Restauração");
            btnQuickRestoreRail.Height = 30;
            btnQuickRestoreRail.FontSize = 11;
            btnQuickRestoreRail.HorizontalAlignment = HorizontalAlignment.Stretch;
            btnQuickRestoreRail.Click += async (s, e) => await CreateWindowsRestorePointAsync(btnQuickRestoreRail);
            restoreSp.Children.Add(btnQuickRestoreRail);
            restoreMiniCard.Child = restoreSp;
            railFooter.Children.Add(restoreMiniCard);

            TextBlock watermarkText = new TextBlock
            {
                Text = "DESENVOLVIDO POR ITALO",
                FontSize = 9.5,
                FontFamily = FontMono,
                FontWeight = FontWeights.Bold,
                Foreground = BrTextFaint(),
                HorizontalAlignment = HorizontalAlignment.Center,
                Opacity = 0.72
            };
            railFooter.Children.Add(watermarkText);

            Grid.SetRow(railFooter, 2);
            railGrid.Children.Add(railFooter);

            leftRail.Child = railGrid;
            Grid.SetColumn(leftRail, 0);
            mainLayerGrid.Children.Add(leftRail);

            // ==========================================
            // MAIN CONTENT AREA
            // ==========================================
            Grid contentArea = new Grid { Margin = new Thickness(22, 16, 22, 16) };
            mainScrollViewer = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
            };

            Grid pagesHost = new Grid { Margin = new Thickness(0, 0, 4, 56) };
            tabSistema = BuildSistemaTab();
            tabSmartDisk = BuildSmartDiskTab();
            tweaksHostGrid = new Grid();
            tabTweaks = tweaksHostGrid;
            windowsHostGrid = new Grid();
            tabWindows = windowsHostGrid;
            coolingHostGrid = new Grid();
            tabResfriamento = coolingHostGrid;
            tabFixes = BuildFixesTab();
            tabAuditoria = BuildAuditoriaLabTab();
            tabParagon = BuildParagonGamesTab();
            tabAppsHistory = BuildAppsAndHistoryTab();
            tabStorage = BuildStorageAnalyzerTab();

            tabSmartDisk.Visibility = Visibility.Collapsed;
            tabTweaks.Visibility = Visibility.Collapsed;
            tabWindows.Visibility = Visibility.Collapsed;
            tabResfriamento.Visibility = Visibility.Collapsed;
            tabFixes.Visibility = Visibility.Collapsed;
            tabAuditoria.Visibility = Visibility.Collapsed;
            tabParagon.Visibility = Visibility.Collapsed;
            tabAppsHistory.Visibility = Visibility.Collapsed;
            tabStorage.Visibility = Visibility.Collapsed;

            pagesHost.Children.Add(tabSistema);
            pagesHost.Children.Add(tabSmartDisk);
            pagesHost.Children.Add(tabTweaks);
            pagesHost.Children.Add(tabWindows);
            pagesHost.Children.Add(tabResfriamento);
            pagesHost.Children.Add(tabFixes);
            pagesHost.Children.Add(tabAuditoria);
            pagesHost.Children.Add(tabParagon);
            pagesHost.Children.Add(tabAppsHistory);
            pagesHost.Children.Add(tabStorage);

            mainScrollViewer.Content = pagesHost;
            contentArea.Children.Add(mainScrollViewer);

            // Toast Notification
            toastBorder = new Border
            {
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(4, 0, 0, 4),
                Padding = new Thickness(14, 9, 14, 9),
                CornerRadius = new CornerRadius(10),
                Background = BrSurfacePanel(),
                BorderBrush = BrAzureBorder(),
                BorderThickness = new Thickness(1),
                Visibility = Visibility.Collapsed
            };
            StackPanel toastRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            toastRow.Children.Add(new Ellipse
            {
                Width = 7,
                Height = 7,
                Fill = BrAzure(),
                Margin = new Thickness(0, 0, 9, 0),
                VerticalAlignment = VerticalAlignment.Center
            });
            toastText = new TextBlock
            {
                Text = "OK",
                Foreground = BrTextPrimary(),
                FontSize = 12,
                FontWeight = FontWeights.SemiBold
            };
            toastRow.Children.Add(toastText);
            toastBorder.Child = toastRow;
            contentArea.Children.Add(toastBorder);

            // Draggable & Resizable Luna IA Orb + Chat Drawer
            Grid mascotLayer = BuildMoonMascotAndChatLayer();
            contentArea.Children.Add(mascotLayer);

            Grid.SetColumn(contentArea, 1);
            mainLayerGrid.Children.Add(contentArea);

            bodyHost.Children.Add(mainLayerGrid);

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

        // Geometric N Prism Vector Mark (Obsidian + Electric Azure)
        private Canvas BuildNPrismVectorMark(double size)
        {
            Canvas c = new Canvas { Width = size, Height = size };
            double s = size / 24.0;
            c.LayoutTransform = new ScaleTransform(s, s);

            // Left vertical prism pillar
            System.Windows.Shapes.Path leftPillar = new System.Windows.Shapes.Path
            {
                Data = Geometry.Parse("M 3,20 L 3,4 L 7.5,4 L 7.5,20 Z"),
                Fill = BrTextPrimary()
            };
            c.Children.Add(leftPillar);

            // Diagonal Electric Azure prism beam
            System.Windows.Shapes.Path diagBeam = new System.Windows.Shapes.Path
            {
                Data = Geometry.Parse("M 3,4 L 7.5,4 L 21,20 L 16.5,20 Z"),
                Fill = BrAzureGrad()
            };
            c.Children.Add(diagBeam);

            // Right vertical prism pillar
            System.Windows.Shapes.Path rightPillar = new System.Windows.Shapes.Path
            {
                Data = Geometry.Parse("M 16.5,20 L 16.5,4 L 21,4 L 21,20 Z"),
                Fill = FreezeBrush(220, 224, 232)
            };
            c.Children.Add(rightPillar);

            return c;
        }

        private Canvas BuildMinimalAmbientCanvas()
        {
            ambientCanvas = new Canvas
            {
                IsHitTestVisible = false,
                ClipToBounds = true
            };

            ambientGlowOrb1 = new Ellipse { Width = 540, Height = 360 };
            RadialGradientBrush g1 = new RadialGradientBrush();
            g1.GradientStops.Add(new GradientStop(Color.FromArgb(20, 14, 165, 233), 0.0));
            g1.GradientStops.Add(new GradientStop(Color.FromArgb(6, 0, 144, 255), 0.5));
            g1.GradientStops.Add(new GradientStop(Color.FromArgb(0, 0, 0, 0), 1.0));
            g1.Freeze();
            ambientGlowOrb1.Fill = g1;
            Canvas.SetLeft(ambientGlowOrb1, 180);
            Canvas.SetTop(ambientGlowOrb1, -140);
            ambientCanvas.Children.Add(ambientGlowOrb1);

            ambientGlowOrb2 = new Ellipse { Width = 520, Height = 360 };
            RadialGradientBrush g2 = new RadialGradientBrush();
            g2.GradientStops.Add(new GradientStop(Color.FromArgb(14, 75, 230, 129), 0.0));
            g2.GradientStops.Add(new GradientStop(Color.FromArgb(0, 0, 0, 0), 1.0));
            g2.Freeze();
            ambientGlowOrb2.Fill = g2;
            Canvas.SetLeft(ambientGlowOrb2, 620);
            Canvas.SetTop(ambientGlowOrb2, 460);
            ambientCanvas.Children.Add(ambientGlowOrb2);

            return ambientCanvas;
        }

        private bool isLowEndHardware = ((RenderCapability.Tier >> 16) < 2 || Environment.ProcessorCount <= 4);
        private bool ambientAttached;
        private bool ambientHooksWired;

        private void AttachAmbient()
        {
            if (ambientAttached || ambientRenderHandler == null) return;
            ambientAttached = true;
            CompositionTarget.Rendering += ambientRenderHandler;
        }

        private void DetachAmbient()
        {
            if (!ambientAttached || ambientRenderHandler == null) return;
            ambientAttached = false;
            CompositionTarget.Rendering -= ambientRenderHandler;
        }

        private void StartAmbientRenderLoop()
        {
            if (isLowEndHardware) return;
            if (ambientRenderHandler != null) return;
            renderClock = Stopwatch.StartNew();
            lastRenderSec = 0;

            ambientRenderHandler = (s, e) =>
            {
                if (WindowState == WindowState.Minimized) return;

                double nowSec = renderClock.Elapsed.TotalSeconds;
                double dt = nowSec - lastRenderSec;
                if (dt < 0.033) return;
                lastRenderSec = nowSec;

                if (ambientGlowOrb1 != null && ambientGlowOrb2 != null)
                {
                    Canvas.SetLeft(ambientGlowOrb1, 180 + Math.Sin(nowSec * 0.35) * 42);
                    Canvas.SetLeft(ambientGlowOrb2, 620 - Math.Cos(nowSec * 0.30) * 38);
                }
            };
            AttachAmbient();
            if (!ambientHooksWired)
            {
                ambientHooksWired = true;
                Deactivated += (s2, e2) => DetachAmbient();
                Activated += (s2, e2) => AttachAmbient();
                StateChanged += (s2, e2) =>
                {
                    if (WindowState == WindowState.Minimized) DetachAmbient();
                    else if (IsActive) AttachAmbient();
                };
            }
        }

        private Border CreateRailNavItem(int index, string label, string badgeText, bool active, out TextBlock outLabel, out TextBlock outBadge)
        {
            Border wrapper = new Border
            {
                CornerRadius = new CornerRadius(10),
                Margin = new Thickness(0, 2, 0, 2),
                Background = active ? BrNavActiveBg() : Brushes.Transparent,
                Cursor = Cursors.Hand
            };

            if (cachedNavBtnTemplate == null)
            {
                string xaml = @"
            <ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='Button'>
                <Border Background='Transparent' Padding='{TemplateBinding Padding}'>
                    <ContentPresenter HorizontalAlignment='Stretch' VerticalAlignment='Center'/>
                </Border>
            </ControlTemplate>";
                cachedNavBtnTemplate = (ControlTemplate)XamlReader.Parse(xaml);
            }

            Grid row = new Grid();
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Border accentBar = new Border
            {
                Width = 3,
                Height = 18,
                CornerRadius = new CornerRadius(1.5),
                Background = active ? BrAzure() : Brushes.Transparent,
                Margin = new Thickness(0, 0, 10, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(accentBar, 0);
            row.Children.Add(accentBar);

            TextBlock lbl = new TextBlock
            {
                Text = label,
                FontSize = 12.5,
                FontWeight = active ? FontWeights.SemiBold : FontWeights.Medium,
                Foreground = active ? BrTextPrimary() : BrTextSecondary(),
                VerticalAlignment = VerticalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            outLabel = lbl;
            Grid.SetColumn(lbl, 1);
            row.Children.Add(lbl);

            Border badge = new Border
            {
                Background = active ? BrAzureSubtle() : BrSurfaceWell(),
                BorderBrush = active ? BrAzureBorder() : BorderLineBrush(),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(6, 2, 6, 2),
                Margin = new Thickness(6, 0, 0, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            TextBlock bTxt = new TextBlock
            {
                Text = badgeText,
                FontSize = 10,
                FontFamily = FontMono,
                FontWeight = FontWeights.Bold,
                Foreground = active ? BrAzure() : BrTextFaint()
            };
            outBadge = bTxt;
            badge.Child = bTxt;
            Grid.SetColumn(badge, 2);
            row.Children.Add(badge);

            Button btn = new Button
            {
                Template = cachedNavBtnTemplate,
                Padding = new Thickness(8, 8, 8, 8),
                Content = row,
                HorizontalContentAlignment = HorizontalAlignment.Stretch
            };
            btn.Click += (s, e) => SwitchTab(index);
            btn.MouseEnter += (s, e) =>
            {
                if (currentTabIndex != index) wrapper.Background = BrSurfaceBento();
            };
            btn.MouseLeave += (s, e) =>
            {
                if (currentTabIndex != index) wrapper.Background = Brushes.Transparent;
            };

            navItems.Add(new NavItemControls
            {
                Index = index,
                Button = btn,
                AccentBar = accentBar,
                LabelText = lbl,
                BadgeBorder = badge,
                BadgeText = bTxt
            });

            wrapper.Child = btn;
            return wrapper;
        }

        private void UpdateRailNavVisuals(int activeIndex)
        {
            for (int i = 0; i < navItems.Count; i++)
            {
                NavItemControls item = navItems[i];
                bool isAct = (item.Index == activeIndex);
                Border wrapper = item.Button.Parent as Border;
                if (wrapper != null)
                    wrapper.Background = isAct ? BrNavActiveBg() : Brushes.Transparent;
                item.AccentBar.Background = isAct ? BrAzure() : Brushes.Transparent;
                item.LabelText.Foreground = isAct ? BrTextPrimary() : BrTextSecondary();
                item.LabelText.FontWeight = isAct ? FontWeights.SemiBold : FontWeights.Medium;
                item.BadgeBorder.Background = isAct ? BrAzureSubtle() : BrSurfaceWell();
                item.BadgeBorder.BorderBrush = isAct ? BrAzureBorder() : BorderLineBrush();
                item.BadgeText.Foreground = isAct ? BrAzure() : BrTextFaint();
            }
        }

        // ==========================================
        // FLOATING LUNA IA ORB & OBSIDIAN CHAT DRAWER
        // ==========================================
        private Grid BuildMoonMascotAndChatLayer()
        {
            Grid host = new Grid
            {
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(0, 0, 4, 4)
            };

            mascotChatPanel = new Border
            {
                Width = 372,
                Height = 468,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(0, 0, 0, 64),
                CornerRadius = new CornerRadius(16),
                Background = FreezeBrush(248, 20, 20, 22), // #141416
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(1),
                Visibility = Visibility.Collapsed
            };

            Grid chatGrid = new Grid();
            chatGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            chatGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            chatGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            chatGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            Border chatHeader = new Border
            {
                CornerRadius = new CornerRadius(16, 16, 0, 0),
                Background = BrSurfacePanel(),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(0, 0, 0, 1),
                Padding = new Thickness(14, 11, 12, 11)
            };
            DockPanel headDock = new DockPanel();
            StackPanel headLeft = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Canvas miniMascot = BuildMoonMascotIconCanvas(28);
            miniMascot.Margin = new Thickness(0, 0, 10, 0);
            StackPanel headTitles = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            headTitles.Children.Add(new TextBlock
            {
                Text = "LUNA • Assistente IA",
                FontSize = 13,
                FontWeight = FontWeights.Bold,
                Foreground = BrTextPrimary()
            });
            headTitles.Children.Add(new TextBlock
            {
                Text = "Conectada em tempo real aos sensores",
                FontSize = 10.5,
                Foreground = BrTextFaint()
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

            WrapPanel chipsRow = new WrapPanel
            {
                Margin = new Thickness(12, 10, 12, 6)
            };
            chipsRow.Children.Add(CreateQuickPromptChip("Resumo do PC", "Quais são todas as peças do meu PC?"));
            chipsRow.Children.Add(CreateQuickPromptChip("Saúde S.M.A.R.T.", "Como está a saúde e temperatura do meu SSD?"));
            chipsRow.Children.Add(CreateQuickPromptChip("Tenho gargalo?", "Meu processador e placa de vídeo têm gargalo?"));
            chipsRow.Children.Add(CreateQuickPromptChip("O que ativar?", "Quais tweaks já estão ativos e o que devo ativar?"));
            Grid.SetRow(chipsRow, 1);
            chatGrid.Children.Add(chipsRow);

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
                CornerRadius = new CornerRadius(10),
                Background = BrSurfaceWell(),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(10, 6, 10, 6),
                Margin = new Thickness(0, 0, 8, 0)
            };
            txtChatInput = new TextBox
            {
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Foreground = BrTextPrimary(),
                CaretBrush = BrAzure(),
                FontSize = 12.2,
                VerticalAlignment = VerticalAlignment.Center
            };
            txtChatInput.GotFocus += (s, e) => tbBorder.BorderBrush = BrAzure();
            txtChatInput.LostFocus += (s, e) => tbBorder.BorderBrush = BorderLineBrush();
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
            btnSend.Width = 70;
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
                Background = BrSurfaceWell(),
                BorderBrush = BrAzure(),
                BorderThickness = new Thickness(1.5),
                Cursor = Cursors.Hand,
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = mascotTransforms,
                ToolTip = "Luna IA • Clique para abrir | Arraste para mover | Scroll para redimensionar"
            };

            Canvas mascotFace = BuildMoonMascotIconCanvas(36);
            mascotFace.HorizontalAlignment = HorizontalAlignment.Center;
            mascotFace.VerticalAlignment = VerticalAlignment.Center;
            mascotOrbButton.Child = mascotFace;

            mascotChatPanel.RenderTransform = mascotDragTransform;

            mascotOrbButton.MouseEnter += (s, e) =>
            {
                mascotOrbButton.Background = BrSurfaceBento();
            };
            mascotOrbButton.MouseLeave += (s, e) =>
            {
                mascotOrbButton.Background = BrSurfaceWell();
            };

            mascotOrbButton.MouseWheel += (s, e) =>
            {
                double delta = e.Delta > 0 ? 0.10 : -0.10;
                currentMascotScale = Math.Max(0.58, Math.Min(1.45, currentMascotScale + delta));
                AnimateDouble(mascotSizeTransform, ScaleTransform.ScaleXProperty, currentMascotScale, 120);
                AnimateDouble(mascotSizeTransform, ScaleTransform.ScaleYProperty, currentMascotScale, 120);
                e.Handled = true;
            };

            mascotOrbButton.MouseRightButtonUp += (s, e) =>
            {
                if (currentMascotScale > 0.85 && currentMascotScale < 1.15)
                    currentMascotScale = 0.68;
                else if (currentMascotScale <= 0.85)
                    currentMascotScale = 1.22;
                else
                    currentMascotScale = 1.0;

                AnimateDouble(mascotSizeTransform, ScaleTransform.ScaleXProperty, currentMascotScale, 150);
                AnimateDouble(mascotSizeTransform, ScaleTransform.ScaleYProperty, currentMascotScale, 150);
                e.Handled = true;
            };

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
                    mascotMovedDuringDrag = true;

                if (mascotMovedDuringDrag)
                {
                    double newX = Math.Max(-(ActualWidth - 310), Math.Min(16, mascotDragStartOffset.X + dx));
                    double newY = Math.Max(-(ActualHeight - 140), Math.Min(12, mascotDragStartOffset.Y + dy));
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
                    if (!mascotMovedDuringDrag) ToggleMascotChat();
                    e.Handled = true;
                }
            };

            host.Children.Add(mascotOrbButton);
            return host;
        }

        private Canvas BuildMoonMascotIconCanvas(double size)
        {
            Canvas c = new Canvas { Width = size, Height = size };
            double scale = size / 36.0;
            c.LayoutTransform = new ScaleTransform(scale, scale);

            Ellipse bg = new Ellipse
            {
                Width = 36,
                Height = 36,
                Fill = BrSurfaceWell(),
                Stroke = BrAzureBorder(),
                StrokeThickness = 1
            };
            c.Children.Add(bg);

            System.Windows.Shapes.Path crescent = new System.Windows.Shapes.Path
            {
                Data = Geometry.Parse("M 21,5 A 13,13 0 1,0 30,26 A 10.5,10.5 0 1,1 21,5 Z"),
                Fill = BrAzureGrad()
            };
            c.Children.Add(crescent);

            Ellipse eye1 = new Ellipse { Width = 2.4, Height = 2.8, Fill = BrObsidianCanvas() };
            Canvas.SetLeft(eye1, 10.5);
            Canvas.SetTop(eye1, 15.5);
            c.Children.Add(eye1);

            Ellipse eye2 = new Ellipse { Width = 2.4, Height = 2.8, Fill = BrObsidianCanvas() };
            Canvas.SetLeft(eye2, 15.2);
            Canvas.SetTop(eye2, 16.5);
            c.Children.Add(eye2);

            System.Windows.Shapes.Path star = new System.Windows.Shapes.Path
            {
                Data = Geometry.Parse("M 26,11 L 27,13.5 L 29.5,14.5 L 27,15.5 L 26,18 L 25,15.5 L 22.5,14.5 L 25,13.5 Z"),
                Fill = BrTextPrimary()
            };
            c.Children.Add(star);

            return c;
        }

        private Border CreateQuickPromptChip(string label, string fullQuery)
        {
            Border chip = new Border
            {
                CornerRadius = new CornerRadius(10),
                Background = BrSurfaceBento(),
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
                Foreground = BrTextSecondary()
            };
            chip.MouseEnter += (s, e) =>
            {
                chip.Background = BrAzureSubtle();
                chip.BorderBrush = BrAzureBorder();
            };
            chip.MouseLeave += (s, e) =>
            {
                chip.Background = BrSurfaceBento();
                chip.BorderBrush = BorderLineBrush();
            };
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
                    "Olá! Eu sou a Luna, a inteligência do seu {0}.\n\nAnalisei suas peças em tempo real:\n• CPU: {1} ({2}% em uso)\n• GPU: {3} ({4:0} GB VRAM)\n• RAM: {5:0.0} GB usados de {6:0} GB\n• Tweaks já ativos no sistema: {7}\n\nPergunte qualquer coisa sobre seu PC, gargalos, S.M.A.R.T., temperatura ou quais tweaks ativar!",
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
                Background = isUser ? (Brush)BrAzureGrad() : BrSurfaceBento(),
                BorderBrush = isUser ? BrAzure() : BorderLineBrush(),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(12, 8, 12, 8),
                Margin = new Thickness(0, 4, 0, 4)
            };

            TextBlock tb = new TextBlock
            {
                Text = text,
                FontSize = 12,
                Foreground = isUser ? Brushes.White : BrTextPrimary(),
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
                    "Aqui está o diagnóstico completo do seu {0} ({1}):\n• Processador: {2} ({3} núcleos / {4} threads)\n• Placa de Vídeo: {5} ({6:0} GB VRAM @ {7}Hz)\n• Memória RAM: {8:0} GB ({9} MHz) — usando {10:0.0} GB agora\n• Armazenamento: {11}\n• Sistema: {12}",
                    currentSnap.IsNotebook ? "Notebook" : "PC Desktop",
                    currentSnap.GetCleanModel(),
                    currentSnap.CpuName, currentSnap.CpuCores, currentSnap.CpuThreads,
                    currentSnap.GpuName, currentSnap.GpuVramGB, currentSnap.GpuRefresh,
                    currentSnap.RamTotalGB, currentSnap.RamSpeedMHz, currentSnap.RamUsedGB,
                    disksInfo, currentSnap.GetWindowsLabel());
            }

            if (lower.Contains("smart") || lower.Contains("ssd") || lower.Contains("disco") || lower.Contains("hd") || lower.Contains("espaço") || lower.Contains("armazenamento") || lower.Contains("saúde") || lower.Contains("saude"))
            {
                if (cachedSmartDisks != null && cachedSmartDisks.Count > 0)
                {
                    var smartLines = new List<string>();
                    foreach (var sd in cachedSmartDisks)
                    {
                        string hTxt = sd.HealthPercent >= 0 ? (sd.HealthPercent + "% (" + sd.HealthStatus + ")") : sd.HealthStatus;
                        string tTxt = sd.TemperatureC >= 0 ? (sd.TemperatureC + " °C") : "N/A";
                        smartLines.Add(string.Format("• {0} ({1}) [{2}]: Saúde {3} · Temp: {4}",
                            sd.Model, string.IsNullOrEmpty(sd.DriveLetters) ? ("Disco " + sd.Index) : sd.DriveLetters,
                            sd.MediaType, hTxt, tTxt));
                    }
                    return "Leitura S.M.A.R.T. dos discos:\n" + string.Join("\n", smartLines) + "\n\nAbra a aba 'Discos SMART' no menu lateral para ver todos os atributos hexadecimais.";
                }

                var lines = new List<string>();
                foreach (var d in currentSnap.Disks)
                {
                    lines.Add(string.Format("• {0} ({1}): Status {2} — {3:0} GB livres de {4:0} GB ({5}% ocupado).",
                        d.Model, d.DriveLetter, d.IsHealthy ? "Saudável (OK)" : "Atenção", d.FreeGB, d.TotalGB, d.UsedPct));
                }
                return "Saúde do armazenamento:\n" + string.Join("\n", lines) + "\n\nAbra a aba 'Discos SMART' para leitura completa dos sensores!";
            }

            if (lower.Contains("gargalo") || lower.Contains("combinam") || lower.Contains("fps") || lower.Contains("jogo") || lower.Contains("jogos"))
            {
                return string.Format(
                    "Sua combinação de {0} ({1}C/{2}T) com a {3} ({4:0} GB VRAM) é muito equilibrada para jogos em {5} a {6}Hz! Para extrair o máximo de FPS, ative o pacote Avançado na aba Tweaks (que liga o MMCSS, GPU Priority = 8 e Core Unparking).",
                    currentSnap.CpuName, currentSnap.CpuCores, currentSnap.CpuThreads,
                    currentSnap.GpuName, currentSnap.GpuVramGB, currentSnap.GpuRes, currentSnap.GpuRefresh);
            }

            if (lower.Contains("tweak") || lower.Contains("ativar") || lower.Contains("ativo") || lower.Contains("recomenda") || lower.Contains("otimiza"))
            {
                return string.Format(
                    "Neste momento você já tem {0} de {1} tweaks ativos no registro do Windows.\n\nMinha recomendação:\n1. Na aba '{2}', selecione o pacote 'Avançado' e clique em Ativar.\n2. Na aba '{3}', ative o Debloat de Telemetria, Bing Off e MenuShowDelay 20ms.",
                    activeTweaks, Math.Max(1, totalTweaks),
                    currentSnap.IsNotebook ? "Tweaks Notebook" : "Tweaks PC",
                    currentSnap.IsWin11 ? "Windows 11" : "Windows 10");
            }

            if (lower.Contains("cpu") || lower.Contains("processador") || lower.Contains("temperatura") || lower.Contains("esquent"))
            {
                return string.Format(
                    "Seu processador é o {0} com {1} núcleos e {2} threads. Agora ele está em {3}% de uso ({4}).",
                    currentSnap.CpuName, currentSnap.CpuCores, currentSnap.CpuThreads, currentSnap.CpuLoad,
                    currentSnap.CpuLoad < 70 ? "trabalhando com folga" : "com carga alta no momento");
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
                "Sobre o seu {0} ({1} + {2} + {3:0} GB RAM):\n• Uso atual de CPU: {4}% | Uso de RAM: {5}%\n• Tweaks já ativos no Windows: {6}\n\nPode perguntar sobre CPU, GPU, SSD/S.M.A.R.T., RAM, gargalo em jogos ou quais tweaks ativar!",
                currentSnap.GetCleanModel(), currentSnap.CpuName, currentSnap.GpuName,
                currentSnap.RamTotalGB, currentSnap.CpuLoad, currentSnap.RamPct, activeTweaks);
        }

        // ==========================================
        // 120 FPS SMOOTH ANIMATIONS & CACHED CONTROLS
        // ==========================================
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
            if (isLowEndHardware)
            {
                el.Opacity = 1.0;
                el.RenderTransform = null;
                return;
            }
            TranslateTransform tt = new TranslateTransform(0, 10);
            el.RenderTransform = tt;
            el.Opacity = 0.0;

            var fade = new DoubleAnimation(0.0, 1.0, TimeSpan.FromMilliseconds(200))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };
            var slide = new DoubleAnimation(10.0, 0.0, TimeSpan.FromMilliseconds(200))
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
                Margin = new Thickness(0, 0, 6, 0),
                BorderThickness = new Thickness(1),
                Cursor = Cursors.Hand,
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = st
            };

            btn.MouseEnter += (s, e) =>
            {
                AnimateDouble(st, ScaleTransform.ScaleXProperty, 1.02, 130);
                AnimateDouble(st, ScaleTransform.ScaleYProperty, 1.02, 130);
            };
            btn.MouseLeave += (s, e) =>
            {
                AnimateDouble(st, ScaleTransform.ScaleXProperty, 1.0, 130);
                AnimateDouble(st, ScaleTransform.ScaleYProperty, 1.0, 130);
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
                <Border CornerRadius='10' Background='{TemplateBinding Background}'
                        BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}'
                        Padding='{TemplateBinding Padding}'>
                    <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
                </Border>
            </ControlTemplate>";
                cachedPresetBtnTemplate = (ControlTemplate)XamlReader.Parse(xaml);
            }
            btn.Template = cachedPresetBtnTemplate;

            Brush fgBrush = active ? (Brush)BrTextPrimary() : BrTextSecondary();

            if (active)
            {
                btn.Background = BrNavActiveBg();
                btn.BorderBrush = BrAzure();
            }
            else
            {
                btn.Background = BrSurfaceWell();
                btn.BorderBrush = BorderLineBrush();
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
                    Brush iconFg = active ? (Brush)BrAzure() : BrTextSecondary();
                    if (isStroke)
                    {
                        path.Stroke = iconFg;
                        path.Fill = Brushes.Transparent;
                    }
                    else
                    {
                        path.Fill = iconFg;
                    }
                }
            }
        }

        // Double-Nested Bento Card (Outer #161618 + 1px #2A2A2D + 0.5px top specular rim)
        private Border CreateCard()
        {
            Border card = new Border
            {
                Background = BrSurfacePanel(),
                BorderBrush = BrBentoRimBorder(),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(16),
                Padding = new Thickness(16),
                Margin = new Thickness(6)
            };
            card.MouseEnter += (s, e) =>
            {
                card.Background = BrSurfaceBento();
            };
            card.MouseLeave += (s, e) =>
            {
                card.Background = BrSurfacePanel();
            };
            return card;
        }

        private Border CreateInnerWell(double radius)
        {
            return new Border
            {
                Background = BrSurfaceWell(),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(radius),
                Padding = new Thickness(12, 10, 12, 10)
            };
        }

        private TextBlock CreateLabel(string text)
        {
            return new TextBlock
            {
                Text = text,
                FontSize = 10,
                FontWeight = FontWeights.Bold,
                Foreground = BrTextFaint()
            };
        }

        private TextBlock CreateValueTitle(string text)
        {
            return new TextBlock
            {
                Text = text,
                FontSize = 14.5,
                FontWeight = FontWeights.Bold,
                Foreground = BrTextPrimary(),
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
                FontSize = 11.2,
                FontFamily = FontMono,
                Foreground = BrTextSecondary(),
                Margin = new Thickness(0, 0, 0, 6)
            };
            sp.Children.Add(metricTxt);

            Border track = new Border
            {
                Height = 6,
                CornerRadius = new CornerRadius(3),
                Background = BrSurfaceWell(),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(1),
                HorizontalAlignment = HorizontalAlignment.Stretch
            };
            fillBar = new Border
            {
                Height = 4,
                CornerRadius = new CornerRadius(2),
                HorizontalAlignment = HorizontalAlignment.Left,
                Width = 18,
                Background = BrOptimal()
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
                CornerRadius = new CornerRadius(6),
                Background = BrSurfaceWell(),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(8, 2, 8, 2),
                Margin = new Thickness(0, 0, 0, 8)
            };
            TextBlock statusTxt = new TextBlock
            {
                Text = "VERIFICANDO",
                FontSize = 9.5,
                FontFamily = FontMono,
                FontWeight = FontWeights.Bold,
                Foreground = BrTextSecondary()
            };
            statusBadge.Child = statusTxt;
            fixViews[fixId] = new FixItemView
            {
                Id = fixId,
                Title = title,
                Subtitle = subtitle,
                CardBorder = card,
                BadgeBorder = statusBadge,
                BadgeText = statusTxt
            };

            left.Children.Add(statusBadge);
            left.Children.Add(new TextBlock
            {
                Text = title,
                FontSize = 13.5,
                FontWeight = FontWeights.Bold,
                Foreground = BrTextPrimary(),
                TextWrapping = TextWrapping.Wrap
            });
            left.Children.Add(new TextBlock
            {
                Text = subtitle,
                FontSize = 11.5,
                Foreground = BrTextSecondary(),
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
            if (cachedWindowBtnTemplate == null)
            {
                string xaml = @"
            <ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='Button'>
                <Border CornerRadius='10' Background='{TemplateBinding Background}'
                        BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}'>
                    <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
                </Border>
            </ControlTemplate>";
                cachedWindowBtnTemplate = (ControlTemplate)XamlReader.Parse(xaml);
            }

            Button btn = new Button
            {
                Template = cachedWindowBtnTemplate,
                Content = content,
                Width = 32,
                Height = 32,
                Margin = new Thickness(4, 0, 0, 0),
                Background = BrSurfaceWell(),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(1),
                Foreground = BrTextSecondary(),
                FontSize = 11.5,
                Cursor = Cursors.Hand
            };
            btn.MouseEnter += (s, e) =>
            {
                btn.Background = isClose ? BrCriticalTrack() : BrSurfaceBento();
                btn.BorderBrush = isClose ? BrCritical() : BrAzureBorder();
                btn.Foreground = isClose ? BrCritical() : BrTextPrimary();
            };
            btn.MouseLeave += (s, e) =>
            {
                btn.Background = BrSurfaceWell();
                btn.BorderBrush = BorderLineBrush();
                btn.Foreground = BrTextSecondary();
            };
            return btn;
        }

        private Button CreateTabButton(string title, bool active)
        {
            if (active) return CreateActionButton(title);
            return CreateSecondaryButton(title);
        }

        private Button CreateSecondaryButton(string title)
        {
            if (cachedSecondaryBtnTemplate == null)
            {
                string xaml = @"
            <ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='Button'>
                <Border CornerRadius='10' Background='{TemplateBinding Background}'
                        BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}'
                        Padding='{TemplateBinding Padding}'>
                    <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
                </Border>
            </ControlTemplate>";
                cachedSecondaryBtnTemplate = (ControlTemplate)XamlReader.Parse(xaml);
            }

            Button btn = new Button
            {
                Template = cachedSecondaryBtnTemplate,
                Content = title,
                Padding = new Thickness(13, 6, 13, 6),
                Margin = new Thickness(2),
                Background = BrSurfaceWell(),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(1),
                Foreground = BrTextSecondary(),
                FontSize = 11.8,
                FontWeight = FontWeights.SemiBold,
                Cursor = Cursors.Hand
            };
            btn.MouseEnter += (s, e) =>
            {
                btn.Background = BrSurfaceBento();
                btn.BorderBrush = BrAzureBorder();
                btn.Foreground = BrTextPrimary();
            };
            btn.MouseLeave += (s, e) =>
            {
                btn.Background = BrSurfaceWell();
                btn.BorderBrush = BorderLineBrush();
                btn.Foreground = BrTextSecondary();
            };
            return btn;
        }

        private Button CreateActionButton(string text)
        {
            if (cachedActionBtnTemplate == null)
            {
                string xaml = @"
            <ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='Button'>
                <Border CornerRadius='10' Background='{TemplateBinding Background}' Padding='13,5'>
                    <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
                </Border>
            </ControlTemplate>";
                cachedActionBtnTemplate = (ControlTemplate)XamlReader.Parse(xaml);
            }

            ScaleTransform st = new ScaleTransform(1.0, 1.0);
            Button btn = new Button
            {
                Template = cachedActionBtnTemplate,
                Content = text,
                Height = 36,
                Background = BrAzureGrad(),
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold,
                FontSize = 12,
                Cursor = Cursors.Hand,
                BorderThickness = new Thickness(0),
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = st
            };
            btn.MouseEnter += (s, e) =>
            {
                btn.Background = BrAzureHover();
                AnimateDouble(st, ScaleTransform.ScaleXProperty, 1.02, 130);
                AnimateDouble(st, ScaleTransform.ScaleYProperty, 1.02, 130);
            };
            btn.MouseLeave += (s, e) =>
            {
                btn.Background = BrAzureGrad();
                AnimateDouble(st, ScaleTransform.ScaleXProperty, 1.0, 130);
                AnimateDouble(st, ScaleTransform.ScaleYProperty, 1.0, 130);
            };
            return btn;
        }

        private void SwitchTab(int index)
        {
            currentTabIndex = index;
            tabSistema.Visibility = (index == 0) ? Visibility.Visible : Visibility.Collapsed;
            tabSmartDisk.Visibility = (index == 1) ? Visibility.Visible : Visibility.Collapsed;
            tabTweaks.Visibility = (index == 2) ? Visibility.Visible : Visibility.Collapsed;
            tabWindows.Visibility = (index == 3) ? Visibility.Visible : Visibility.Collapsed;
            tabResfriamento.Visibility = (index == 4) ? Visibility.Visible : Visibility.Collapsed;
            tabFixes.Visibility = (index == 5) ? Visibility.Visible : Visibility.Collapsed;
            tabAuditoria.Visibility = (index == 6) ? Visibility.Visible : Visibility.Collapsed;
            tabParagon.Visibility = (index == 7) ? Visibility.Visible : Visibility.Collapsed;
            tabAppsHistory.Visibility = (index == 8) ? Visibility.Visible : Visibility.Collapsed;
            tabStorage.Visibility = (index == 9) ? Visibility.Visible : Visibility.Collapsed;

            UpdateRailNavVisuals(index);

            if (mainScrollViewer != null) mainScrollViewer.ScrollToTop();

            UIElement activeTab = (index == 0) ? (UIElement)tabSistema
                                : (index == 1) ? (UIElement)tabSmartDisk
                                : (index == 2) ? (UIElement)tabTweaks
                                : (index == 3) ? (UIElement)tabWindows
                                : (index == 4) ? (UIElement)tabResfriamento
                                : (index == 5) ? (UIElement)tabFixes
                                : (index == 6) ? (UIElement)tabAuditoria
                                : (index == 7) ? (UIElement)tabParagon
                                : (index == 8) ? (UIElement)tabAppsHistory
                                : (UIElement)tabStorage;
            AnimateElementEntrance(activeTab);

            if (index == 1 && !smartDisksLoadedOnce)
            {
                var _smartTask = RefreshSmartDisksAsync(false);
            }
            else if (index == 6)
            {
                var _auditTask = RefreshAllAuditLabModulesAsync();
            }
            else if (index == 7 && !paragonTabLoadedOnce)
            {
                paragonTabLoadedOnce = true;
                RenderParagonTipsList();
                var _batTask = RefreshBatteryHealthUiAsync(false);
            }
            else if (index == 8)
            {
                RefreshHistoryListUi();
                if (!appsHistoryLoadedOnce)
                {
                    appsHistoryLoadedOnce = true;
                    var _bloatTask = RefreshBloatwareUiAsync(null);
                }
            }
            else if (index == 9 && !storageTabLoadedOnce)
            {
                var _storageTask = RefreshStorageAnalysisAsync(false);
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
