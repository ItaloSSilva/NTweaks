using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace LunarHubApp
{
    public partial class LunarWindow
    {
        private List<SmartDiskInfo> cachedSmartDisks = new List<SmartDiskInfo>();
        private int selectedSmartDiskIndex = 0;
        private bool isLoadingSmartDisks = false;
        private bool smartDisksLoadedOnce = false;

        private WrapPanel smartDrivePillsPanel;
        private Button btnRefreshSmart;
        private TextBlock txtSmartScanSubtitle;

        private Border smartNoteBanner;
        private TextBlock txtSmartNote;

        // Hero Card 1: Saúde do Disco
        private Ellipse smartHealthDisc;
        private Ellipse smartHealthTrack;
        private System.Windows.Shapes.Path smartHealthArc;
        private TextBlock txtSmartHealthBig;
        private Border smartHealthBadge;
        private TextBlock txtSmartHealthBadge;
        private TextBlock txtSmartWearLabel;
        private Border smartWearFill;

        // Hero Card 2: Temperatura
        private TextBlock txtSmartTempBig;
        private Border smartTempBadge;
        private TextBlock txtSmartTempBadge;
        private Border smartTempFill;
        private TextBlock txtSmartTempSub;

        // Hero Card 3: Informações Técnicas
        private TextBlock txtSmartTechModel;
        private TextBlock txtSmartTechFirmware;
        private TextBlock txtSmartTechSerial;
        private TextBlock txtSmartTechInterface;
        private TextBlock txtSmartTechMedia;
        private TextBlock txtSmartTechCapacity;
        private TextBlock txtSmartTechHours;
        private TextBlock txtSmartTechCount;
        private TextBlock txtSmartTechErrors;

        // Bottom Card: Tabela S.M.A.R.T.
        private TextBlock txtSmartTableMeta;
        private StackPanel smartAttributesStack;

        private Panel BuildSmartDiskTab()
        {
            StackPanel root = new StackPanel();

            // 1. Top Drive Selector Bento Bar
            Border topCard = CreateCard();
            topCard.Margin = new Thickness(0, 0, 0, 10);
            StackPanel topSp = new StackPanel();

            DockPanel headDock = new DockPanel { Margin = new Thickness(0, 0, 0, 12) };
            StackPanel titles = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            titles.Children.Add(CreateLabel("DIAGNÓSTICO DE ARMAZENAMENTO • CRYSTALDISK S.M.A.R.T."));
            titles.Children.Add(CreateValueTitle("Saúde Física de SSDs, NVMe & HDDs"));
            txtSmartScanSubtitle = new TextBlock
            {
                Text = "Lendo sensores WMI, StorageReliabilityCounter e registros S.M.A.R.T. nativos...",
                FontSize = 11.5,
                Foreground = BrTextSecondary(),
                Margin = new Thickness(0, 2, 0, 0)
            };
            titles.Children.Add(txtSmartScanSubtitle);
            DockPanel.SetDock(titles, Dock.Left);
            headDock.Children.Add(titles);

            btnRefreshSmart = CreateActionButton("Atualizar S.M.A.R.T.");
            btnRefreshSmart.Width = 172;
            btnRefreshSmart.Height = 36;
            btnRefreshSmart.VerticalAlignment = VerticalAlignment.Center;
            btnRefreshSmart.Click += async (s, e) => await RefreshSmartDisksAsync(true);
            DockPanel.SetDock(btnRefreshSmart, Dock.Right);
            headDock.Children.Add(btnRefreshSmart);
            topSp.Children.Add(headDock);

            smartDrivePillsPanel = new WrapPanel();
            topSp.Children.Add(smartDrivePillsPanel);

            topCard.Child = topSp;
            root.Children.Add(topCard);

            // 2. Hero Bento Row (3 Cards)
            Grid heroGrid = new Grid { Margin = new Thickness(-6, 0, -6, 6) };
            heroGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            heroGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            heroGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.25, GridUnitType.Star) });

            // Card 1: Saúde do Disco (Templens 84x84 Radial Ring)
            Border healthCard = CreateCard();
            StackPanel healthSp = new StackPanel();
            healthSp.Children.Add(CreateLabel("SAÚDE DO DISCO"));

            Grid ringStage = new Grid
            {
                Width = 84,
                Height = 84,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 14, 0, 12)
            };
            smartHealthDisc = new Ellipse
            {
                Width = 70,
                Height = 70,
                Fill = BrOptimalDisc()
            };
            ringStage.Children.Add(smartHealthDisc);

            smartHealthTrack = new Ellipse
            {
                Width = 78,
                Height = 78,
                Stroke = BrOptimalTrack(),
                StrokeThickness = 5
            };
            ringStage.Children.Add(smartHealthTrack);

            smartHealthArc = new System.Windows.Shapes.Path
            {
                Stroke = BrOptimal(),
                StrokeThickness = 5,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round
            };
            ringStage.Children.Add(smartHealthArc);

            txtSmartHealthBig = new TextBlock
            {
                Text = "--",
                FontSize = 16,
                FontFamily = FontMono,
                FontWeight = FontWeights.Bold,
                Foreground = BrTextPrimary(),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            ringStage.Children.Add(txtSmartHealthBig);
            healthSp.Children.Add(ringStage);

            smartHealthBadge = new Border
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                CornerRadius = new CornerRadius(8),
                Background = BrOptimalTrack(),
                BorderBrush = BrOptimal(),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(12, 4, 12, 4),
                Margin = new Thickness(0, 0, 0, 12)
            };
            txtSmartHealthBadge = new TextBlock
            {
                Text = "VERIFICANDO",
                FontSize = 11,
                FontFamily = FontMono,
                FontWeight = FontWeights.Bold,
                Foreground = BrOptimal()
            };
            smartHealthBadge.Child = txtSmartHealthBadge;
            healthSp.Children.Add(smartHealthBadge);

            Border wearWell = CreateInnerWell(10);
            StackPanel wearSp = new StackPanel();
            txtSmartWearLabel = new TextBlock
            {
                Text = "Desgaste estimado: N/A",
                FontSize = 11,
                FontFamily = FontMono,
                Foreground = BrTextSecondary(),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 6)
            };
            wearSp.Children.Add(txtSmartWearLabel);

            Border wearTrack = new Border
            {
                Height = 6,
                CornerRadius = new CornerRadius(3),
                Background = BrSurfacePanel(),
                HorizontalAlignment = HorizontalAlignment.Stretch
            };
            smartWearFill = new Border
            {
                Height = 6,
                CornerRadius = new CornerRadius(3),
                HorizontalAlignment = HorizontalAlignment.Left,
                Width = 0,
                Background = BrOptimal()
            };
            wearTrack.Child = smartWearFill;
            wearSp.Children.Add(wearTrack);
            wearWell.Child = wearSp;
            healthSp.Children.Add(wearWell);

            healthCard.Child = healthSp;
            Grid.SetColumn(healthCard, 0);
            heroGrid.Children.Add(healthCard);

            // Card 2: Temperatura
            Border tempCard = CreateCard();
            StackPanel tempSp = new StackPanel();
            tempSp.Children.Add(CreateLabel("TEMPERATURA DO SENSOR"));

            Border tempWell = CreateInnerWell(12);
            tempWell.Margin = new Thickness(0, 14, 0, 12);
            tempWell.Padding = new Thickness(14, 16, 14, 16);
            StackPanel tempInner = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center };

            txtSmartTempBig = new TextBlock
            {
                Text = "N/A",
                FontSize = 32,
                FontFamily = FontMono,
                FontWeight = FontWeights.Bold,
                Foreground = BrTextPrimary(),
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 8)
            };
            tempInner.Children.Add(txtSmartTempBig);

            smartTempBadge = new Border
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                CornerRadius = new CornerRadius(8),
                Background = BrSurfacePanel(),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(10, 3, 10, 3)
            };
            txtSmartTempBadge = new TextBlock
            {
                Text = "AGUARDANDO",
                FontSize = 10.5,
                FontFamily = FontMono,
                FontWeight = FontWeights.Bold,
                Foreground = BrTextSecondary()
            };
            smartTempBadge.Child = txtSmartTempBadge;
            tempInner.Children.Add(smartTempBadge);
            tempWell.Child = tempInner;
            tempSp.Children.Add(tempWell);

            Border tempBarWell = CreateInnerWell(10);
            StackPanel tempBarSp = new StackPanel();
            txtSmartTempSub = new TextBlock
            {
                Text = "Faixa operacional segura: 20 °C – 55 °C",
                FontSize = 10.8,
                FontFamily = FontMono,
                Foreground = BrTextSecondary(),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 6)
            };
            tempBarSp.Children.Add(txtSmartTempSub);

            Border tempTrack = new Border
            {
                Height = 6,
                CornerRadius = new CornerRadius(3),
                Background = BrSurfacePanel(),
                HorizontalAlignment = HorizontalAlignment.Stretch
            };
            smartTempFill = new Border
            {
                Height = 6,
                CornerRadius = new CornerRadius(3),
                HorizontalAlignment = HorizontalAlignment.Left,
                Width = 0,
                Background = BrOptimal()
            };
            tempTrack.Child = smartTempFill;
            tempBarSp.Children.Add(tempTrack);
            tempBarWell.Child = tempBarSp;
            tempSp.Children.Add(tempBarWell);

            tempCard.Child = tempSp;
            Grid.SetColumn(tempCard, 1);
            heroGrid.Children.Add(tempCard);

            // Card 3: Informações Técnicas
            Border techCard = CreateCard();
            StackPanel techSp = new StackPanel();
            techSp.Children.Add(CreateLabel("INFORMAÇÕES TÉCNICAS"));

            Border techWell = CreateInnerWell(12);
            techWell.Margin = new Thickness(0, 10, 0, 0);
            StackPanel kvList = new StackPanel();
            kvList.Children.Add(CreateSmartTechRow("Modelo", out txtSmartTechModel));
            kvList.Children.Add(CreateSmartTechRow("Firmware", out txtSmartTechFirmware));
            kvList.Children.Add(CreateSmartTechRow("Nº Série", out txtSmartTechSerial));
            kvList.Children.Add(CreateSmartTechRow("Interface", out txtSmartTechInterface));
            kvList.Children.Add(CreateSmartTechRow("Tipo Mídia", out txtSmartTechMedia));
            kvList.Children.Add(CreateSmartTechRow("Capacidade", out txtSmartTechCapacity));
            kvList.Children.Add(CreateSmartTechRow("Horas Ligado", out txtSmartTechHours));
            kvList.Children.Add(CreateSmartTechRow("Ligações", out txtSmartTechCount));
            kvList.Children.Add(CreateSmartTechRow("Erros L/E", out txtSmartTechErrors));
            techWell.Child = kvList;
            techSp.Children.Add(techWell);

            techCard.Child = techSp;
            Grid.SetColumn(techCard, 2);
            heroGrid.Children.Add(techCard);

            root.Children.Add(heroGrid);

            // 3. Honest Admin / Sensor Note Banner
            smartNoteBanner = new Border
            {
                Background = BrWarningTrack(),
                BorderBrush = BrWarning(),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(14, 10, 14, 10),
                Margin = new Thickness(0, 4, 0, 10),
                Visibility = Visibility.Collapsed
            };
            StackPanel noteRow = new StackPanel { Orientation = Orientation.Horizontal };
            noteRow.Children.Add(new Ellipse
            {
                Width = 8,
                Height = 8,
                Fill = BrWarning(),
                Margin = new Thickness(0, 0, 10, 0),
                VerticalAlignment = VerticalAlignment.Center
            });
            txtSmartNote = new TextBlock
            {
                Text = "",
                FontSize = 11.8,
                Foreground = BrTextPrimary(),
                TextWrapping = TextWrapping.Wrap,
                VerticalAlignment = VerticalAlignment.Center
            };
            noteRow.Children.Add(txtSmartNote);
            smartNoteBanner.Child = noteRow;
            root.Children.Add(smartNoteBanner);

            // 4. Bottom Bento Card: Tabela de Atributos S.M.A.R.T.
            Border tableCard = CreateCard();
            tableCard.Margin = new Thickness(0, 4, 0, 4);
            StackPanel tableSp = new StackPanel();

            DockPanel tblHead = new DockPanel { Margin = new Thickness(0, 0, 0, 10) };
            StackPanel tblTitles = new StackPanel();
            tblTitles.Children.Add(CreateLabel("REGISTROS BRUTOS DE DISCO (S.M.A.R.T.)"));
            tblTitles.Children.Add(CreateValueTitle("Tabela de Atributos S.M.A.R.T."));
            DockPanel.SetDock(tblTitles, Dock.Left);
            tblHead.Children.Add(tblTitles);

            txtSmartTableMeta = new TextBlock
            {
                Text = "0 atributos",
                FontSize = 11.5,
                FontFamily = FontMono,
                Foreground = BrTextFaint(),
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Right
            };
            DockPanel.SetDock(txtSmartTableMeta, Dock.Right);
            tblHead.Children.Add(txtSmartTableMeta);
            tableSp.Children.Add(tblHead);

            Border tableWell = CreateInnerWell(12);
            tableWell.Padding = new Thickness(0);
            StackPanel tableContent = new StackPanel();

            // Column Header Row
            Border colHeader = new Border
            {
                Background = BrSurfacePanel(),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(0, 0, 0, 1),
                CornerRadius = new CornerRadius(12, 12, 0, 0),
                Padding = new Thickness(14, 9, 14, 9)
            };
            Grid hdrGrid = CreateSmartAttributeGrid();
            AddSmartHeaderCell(hdrGrid, 0, "STATUS");
            AddSmartHeaderCell(hdrGrid, 1, "ID");
            AddSmartHeaderCell(hdrGrid, 2, "ATRIBUTO");
            AddSmartHeaderCell(hdrGrid, 3, "ATUAL");
            AddSmartHeaderCell(hdrGrid, 4, "PIOR");
            AddSmartHeaderCell(hdrGrid, 5, "LIMIAR");
            AddSmartHeaderCell(hdrGrid, 6, "VALOR BRUTO");
            colHeader.Child = hdrGrid;
            tableContent.Children.Add(colHeader);

            smartAttributesStack = new StackPanel();
            tableContent.Children.Add(smartAttributesStack);

            tableWell.Child = tableContent;
            tableSp.Children.Add(tableWell);
            tableCard.Child = tableSp;
            root.Children.Add(tableCard);

            return root;
        }

        private Grid CreateSmartTechRow(string label, out TextBlock valueOut)
        {
            Grid g = new Grid { Margin = new Thickness(0, 3, 0, 3) };
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(92) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            TextBlock lbl = new TextBlock
            {
                Text = label,
                FontSize = 11,
                Foreground = BrTextFaint(),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(lbl, 0);
            g.Children.Add(lbl);

            valueOut = new TextBlock
            {
                Text = "--",
                FontSize = 11.2,
                FontFamily = FontMono,
                FontWeight = FontWeights.SemiBold,
                Foreground = BrTextPrimary(),
                HorizontalAlignment = HorizontalAlignment.Right,
                TextTrimming = TextTrimming.CharacterEllipsis,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(valueOut, 1);
            g.Children.Add(valueOut);
            return g;
        }

        private Grid CreateSmartAttributeGrid()
        {
            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(114) }); // Status + ?
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(48) }); // ID Hex
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }); // Atributo
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(58) }); // Atual
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(58) }); // Pior
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(62) }); // Limiar
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(170) }); // Valor Bruto
            return g;
        }

        private void AddSmartHeaderCell(Grid g, int col, string text)
        {
            TextBlock tb = new TextBlock
            {
                Text = text,
                FontSize = 10,
                FontFamily = FontMono,
                FontWeight = FontWeights.Bold,
                Foreground = BrTextFaint(),
                HorizontalAlignment = (col >= 3) ? HorizontalAlignment.Right : HorizontalAlignment.Left
            };
            Grid.SetColumn(tb, col);
            g.Children.Add(tb);
        }

        private Geometry BuildSmartRingArcGeometry(double pct)
        {
            double clamped = Math.Max(3, Math.Min(99.5, pct));
            double angleRad = (clamped / 100.0) * 2.0 * Math.PI;
            double r = 36.5;
            double cx = 42.0;
            double cy = 42.0;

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

        private async Task RefreshSmartDisksAsync(bool showToastNotice)
        {
            if (isLoadingSmartDisks) return;
            isLoadingSmartDisks = true;
            if (btnRefreshSmart != null)
            {
                btnRefreshSmart.IsEnabled = false;
                btnRefreshSmart.Content = "Lendo S.M.A.R.T...";
            }

            try
            {
                List<SmartDiskInfo> disks = await Task.Run(() => CollectSmartDisks());
                cachedSmartDisks = disks ?? new List<SmartDiskInfo>();
                smartDisksLoadedOnce = true;

                if (txtBadgeSmart != null)
                    txtBadgeSmart.Text = cachedSmartDisks.Count.ToString();

                if (selectedSmartDiskIndex >= cachedSmartDisks.Count)
                    selectedSmartDiskIndex = 0;

                RenderSmartDrivePills();
                RenderSelectedSmartDisk();

                if (showToastNotice)
                {
                    ShowToast(string.Format("Leitura S.M.A.R.T. concluída ({0} disco(s) detectado(s)).", cachedSmartDisks.Count));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("RefreshSmartDisksAsync: " + ex.Message);
            }
            finally
            {
                isLoadingSmartDisks = false;
                if (btnRefreshSmart != null)
                {
                    btnRefreshSmart.IsEnabled = true;
                    btnRefreshSmart.Content = "Atualizar S.M.A.R.T.";
                }
            }
        }

        private void RenderSmartDrivePills()
        {
            if (smartDrivePillsPanel == null) return;
            smartDrivePillsPanel.Children.Clear();

            if (cachedSmartDisks.Count == 0)
            {
                smartDrivePillsPanel.Children.Add(new TextBlock
                {
                    Text = "Nenhum disco físico retornado pela interface WMI.",
                    FontSize = 12,
                    Foreground = BrTextSecondary()
                });
                return;
            }

            if (txtSmartScanSubtitle != null)
            {
                txtSmartScanSubtitle.Text = string.Format(
                    "{0} unidade(s) física(s) detectada(s) · Clique em um disco para inspecionar saúde, temperatura e registros S.M.A.R.T.",
                    cachedSmartDisks.Count);
            }

            for (int i = 0; i < cachedSmartDisks.Count; i++)
            {
                int idx = i;
                SmartDiskInfo d = cachedSmartDisks[i];
                bool isSel = (idx == selectedSmartDiskIndex);

                SolidColorBrush statusCol = GetSmartHealthBrush(d.HealthStatus);
                string letters = (string.IsNullOrEmpty(d.DriveLetters) || d.DriveLetters == "—") ? ("Disco #" + d.Index) : d.DriveLetters;
                string healthTxt = d.HealthPercent >= 0 ? (d.HealthPercent + "%") : d.HealthStatus;
                string tempTxt = d.TemperatureC >= 0 ? (d.TemperatureC + "°C") : "N/A";

                Border pill = new Border
                {
                    CornerRadius = new CornerRadius(12),
                    Background = isSel ? BrNavActiveBg() : BrSurfaceWell(),
                    BorderBrush = isSel ? BrAzure() : BorderLineBrush(),
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(12, 8, 12, 8),
                    Margin = new Thickness(0, 0, 8, 8),
                    Cursor = Cursors.Hand
                };
                pill.MouseLeftButtonUp += (s, e) =>
                {
                    selectedSmartDiskIndex = idx;
                    RenderSmartDrivePills();
                    RenderSelectedSmartDisk();
                };
                pill.MouseEnter += (s, e) =>
                {
                    if (selectedSmartDiskIndex != idx) pill.BorderBrush = BrAzureBorder();
                };
                pill.MouseLeave += (s, e) =>
                {
                    if (selectedSmartDiskIndex != idx) pill.BorderBrush = BorderLineBrush();
                };

                StackPanel pRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
                pRow.Children.Add(new Ellipse
                {
                    Width = 8,
                    Height = 8,
                    Fill = statusCol,
                    Margin = new Thickness(0, 0, 9, 0),
                    VerticalAlignment = VerticalAlignment.Center
                });

                StackPanel pInfo = new StackPanel();
                pInfo.Children.Add(new TextBlock
                {
                    Text = letters + "  " + d.Model,
                    FontSize = 12,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = BrTextPrimary(),
                    MaxWidth = 220,
                    TextTrimming = TextTrimming.CharacterEllipsis
                });
                pInfo.Children.Add(new TextBlock
                {
                    Text = string.Format("{0} · {1} · {2}", d.MediaType, healthTxt, tempTxt),
                    FontSize = 10.5,
                    FontFamily = FontMono,
                    Foreground = isSel ? BrAzure() : BrTextSecondary(),
                    Margin = new Thickness(0, 2, 0, 0)
                });
                pRow.Children.Add(pInfo);
                pill.Child = pRow;
                smartDrivePillsPanel.Children.Add(pill);
            }
        }

        private SolidColorBrush GetSmartHealthBrush(string status)
        {
            if (string.Equals(status, "Crítico", StringComparison.OrdinalIgnoreCase)) return BrCritical();
            if (string.Equals(status, "Alerta", StringComparison.OrdinalIgnoreCase)) return BrWarning();
            if (string.Equals(status, "Indisponível", StringComparison.OrdinalIgnoreCase)) return BrTextFaint();
            return BrOptimal();
        }

        private SolidColorBrush GetSmartHealthTrackBrush(string status)
        {
            if (string.Equals(status, "Crítico", StringComparison.OrdinalIgnoreCase)) return BrCriticalTrack();
            if (string.Equals(status, "Alerta", StringComparison.OrdinalIgnoreCase)) return BrWarningTrack();
            if (string.Equals(status, "Indisponível", StringComparison.OrdinalIgnoreCase)) return BrSurfaceWell();
            return BrOptimalTrack();
        }

        private SolidColorBrush GetSmartHealthDiscBrush(string status)
        {
            if (string.Equals(status, "Crítico", StringComparison.OrdinalIgnoreCase)) return BrCriticalDisc();
            if (string.Equals(status, "Alerta", StringComparison.OrdinalIgnoreCase)) return BrWarningDisc();
            if (string.Equals(status, "Indisponível", StringComparison.OrdinalIgnoreCase)) return BrSurfacePanel();
            return BrOptimalDisc();
        }

        private void RenderSelectedSmartDisk()
        {
            if (cachedSmartDisks == null || cachedSmartDisks.Count == 0) return;
            if (selectedSmartDiskIndex < 0 || selectedSmartDiskIndex >= cachedSmartDisks.Count)
                selectedSmartDiskIndex = 0;

            SmartDiskInfo d = cachedSmartDisks[selectedSmartDiskIndex];

            // 1. Saúde do Disco
            SolidColorBrush hAccent = GetSmartHealthBrush(d.HealthStatus);
            SolidColorBrush hTrack = GetSmartHealthTrackBrush(d.HealthStatus);
            SolidColorBrush hDisc = GetSmartHealthDiscBrush(d.HealthStatus);

            smartHealthDisc.Fill = hDisc;
            smartHealthTrack.Stroke = hTrack;
            smartHealthArc.Stroke = hAccent;

            double ringPct = d.HealthPercent >= 0 ? d.HealthPercent : (d.HealthStatus == "Saudável" ? 100.0 : (d.HealthStatus == "Alerta" ? 60.0 : 25.0));
            smartHealthArc.Data = BuildSmartRingArcGeometry(ringPct);
            txtSmartHealthBig.Text = d.HealthPercent >= 0 ? (d.HealthPercent + "%") : (d.HealthStatus == "Saudável" ? "OK" : "N/A");
            txtSmartHealthBig.Foreground = hAccent;

            smartHealthBadge.Background = hTrack;
            smartHealthBadge.BorderBrush = hAccent;
            txtSmartHealthBadge.Text = (d.HealthStatus ?? "Indisponível").ToUpperInvariant();
            txtSmartHealthBadge.Foreground = hAccent;

            if (d.WearPercent >= 0)
            {
                txtSmartWearLabel.Text = string.Format("Desgaste do NAND: {0}% usado", d.WearPercent);
                smartWearFill.Width = Math.Max(4, Math.Min(180, (d.WearPercent / 100.0) * 180.0));
                smartWearFill.Background = d.WearPercent >= 80 ? BrCritical() : (d.WearPercent >= 50 ? BrWarning() : BrOptimal());
            }
            else
            {
                txtSmartWearLabel.Text = "Desgaste do NAND: N/A (sem sensor)";
                smartWearFill.Width = 0;
            }

            // 2. Temperatura
            if (d.TemperatureC >= 0)
            {
                txtSmartTempBig.Text = d.TemperatureC + " °C";
                bool isCrit = d.TemperatureC >= 60;
                bool isWarn = d.TemperatureC >= 45 && d.TemperatureC < 60;
                SolidColorBrush tCol = isCrit ? BrCritical() : (isWarn ? BrWarning() : BrOptimal());
                SolidColorBrush tTrk = isCrit ? BrCriticalTrack() : (isWarn ? BrWarningTrack() : BrOptimalTrack());

                txtSmartTempBig.Foreground = tCol;
                smartTempBadge.Background = tTrk;
                smartTempBadge.BorderBrush = tCol;
                txtSmartTempBadge.Text = isCrit ? "CRÍTICA (>=60°C)" : (isWarn ? "ELEVADA (45-59°C)" : "IDEAL (<45°C)");
                txtSmartTempBadge.Foreground = tCol;

                double tRatio = Math.Max(0.06, Math.Min(1.0, d.TemperatureC / 80.0));
                smartTempFill.Width = tRatio * 180.0;
                smartTempFill.Background = tCol;
                txtSmartTempSub.Text = string.Format("Leitura atual: {0} °C · Alerta >= 60 °C", d.TemperatureC);
            }
            else
            {
                txtSmartTempBig.Text = "N/A";
                txtSmartTempBig.Foreground = BrTextSecondary();
                smartTempBadge.Background = BrSurfacePanel();
                smartTempBadge.BorderBrush = BorderLineBrush();
                txtSmartTempBadge.Text = "SENSOR INDISPONÍVEL";
                txtSmartTempBadge.Foreground = BrTextFaint();
                smartTempFill.Width = 0;
                txtSmartTempSub.Text = "Sensor térmico requer elevação ou driver NVMe/SATA";
            }

            // 3. Informações Técnicas
            txtSmartTechModel.Text = string.IsNullOrEmpty(d.Model) ? "N/A" : d.Model;
            txtSmartTechModel.ToolTip = txtSmartTechModel.Text;
            txtSmartTechFirmware.Text = string.IsNullOrEmpty(d.Firmware) ? "N/A" : d.Firmware;
            txtSmartTechSerial.Text = string.IsNullOrEmpty(d.SerialNumber) ? "N/A" : d.SerialNumber;
            txtSmartTechSerial.ToolTip = txtSmartTechSerial.Text;
            txtSmartTechInterface.Text = string.IsNullOrEmpty(d.InterfaceType) ? "N/A" : d.InterfaceType;
            txtSmartTechMedia.Text = string.IsNullOrEmpty(d.MediaType) ? "N/A" : d.MediaType;
            string lettersDisplay = (string.IsNullOrEmpty(d.DriveLetters) || d.DriveLetters == "—") ? "Sem letra" : d.DriveLetters;
            txtSmartTechCapacity.Text = d.SizeGB >= 0
                ? string.Format("{0:0} GB ({1})", d.SizeGB, lettersDisplay)
                : ("N/A (" + lettersDisplay + ")");
            txtSmartTechHours.Text = d.PowerOnHours >= 0 ? (d.PowerOnHours + " horas") : "N/A";
            txtSmartTechCount.Text = d.PowerOnCount >= 0 ? (d.PowerOnCount + " vezes") : "N/A";
            txtSmartTechErrors.Text = (d.ReadErrors >= 0 || d.WriteErrors >= 0)
                ? string.Format("{0} L / {1} E", d.ReadErrors >= 0 ? d.ReadErrors.ToString() : "N/A", d.WriteErrors >= 0 ? d.WriteErrors.ToString() : "N/A")
                : "N/A";

            // 4. Honest Note Banner
            if (!d.HasRawSmart || !string.IsNullOrEmpty(d.Note))
            {
                string msg = !string.IsNullOrEmpty(d.Note)
                    ? d.Note
                    : "Execute como Administrador para leitura completa dos registros S.M.A.R.T. (temperatura, horas e desgaste).";
                txtSmartNote.Text = msg;
                smartNoteBanner.Visibility = Visibility.Visible;
            }
            else
            {
                smartNoteBanner.Visibility = Visibility.Collapsed;
            }

            // 5. Tabela S.M.A.R.T.
            smartAttributesStack.Children.Clear();
            int count = (d.Attributes != null) ? d.Attributes.Count : 0;
            txtSmartTableMeta.Text = string.Format("{0} atributo(s) S.M.A.R.T.", count);

            if (count == 0)
            {
                Border emptyRow = new Border { Padding = new Thickness(16, 18, 16, 18) };
                emptyRow.Child = new TextBlock
                {
                    Text = !string.IsNullOrEmpty(d.Note)
                        ? ("Nenhum registro S.M.A.R.T. bruto exposto pelo controlador no momento. " + d.Note)
                        : "Nenhum atributo S.M.A.R.T. bruto retornado pelo driver deste disco (contadores WMI exibidos acima).",
                    FontSize = 12,
                    Foreground = BrTextSecondary(),
                    TextWrapping = TextWrapping.Wrap
                };
                smartAttributesStack.Children.Add(emptyRow);
                return;
            }

            for (int i = 0; i < d.Attributes.Count; i++)
            {
                SmartAttributeRow rowAttr = d.Attributes[i];
                bool alt = (i % 2 == 1);

                Border rowBorder = new Border
                {
                    Background = alt ? FreezeBrush(14, 255, 255, 255) : Brushes.Transparent,
                    BorderBrush = BorderLineBrush(),
                    BorderThickness = new Thickness(0, 0, 0, (i < d.Attributes.Count - 1) ? 1 : 0),
                    Padding = new Thickness(14, 8, 14, 8)
                };

                Grid rg = CreateSmartAttributeGrid();

                // Col 0: Status dot + text + "?" explanation popup on alerts
                bool isAlert = string.Equals(rowAttr.Status, "Alerta", StringComparison.OrdinalIgnoreCase);
                bool isCrit = string.Equals(rowAttr.Status, "Crítico", StringComparison.OrdinalIgnoreCase);
                SolidColorBrush stCol = isCrit ? BrCritical() : (isAlert ? BrWarning() : BrOptimal());

                StackPanel stCell = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
                stCell.Children.Add(new Ellipse { Width = 7, Height = 7, Fill = stCol, Margin = new Thickness(0, 0, 6, 0) });
                stCell.Children.Add(new TextBlock
                {
                    Text = rowAttr.Status,
                    FontSize = 11,
                    FontFamily = FontMono,
                    FontWeight = FontWeights.Bold,
                    Foreground = stCol,
                    VerticalAlignment = VerticalAlignment.Center
                });
                if (isAlert || isCrit)
                {
                    stCell.Children.Add(CreateSmartAlertHelpButton(rowAttr, stCol));
                }
                Grid.SetColumn(stCell, 0);
                rg.Children.Add(stCell);

                // Col 1: ID Hex
                TextBlock idTxt = new TextBlock
                {
                    Text = rowAttr.IdHex,
                    FontSize = 11.5,
                    FontFamily = FontMono,
                    FontWeight = FontWeights.Bold,
                    Foreground = BrAzure(),
                    VerticalAlignment = VerticalAlignment.Center
                };
                Grid.SetColumn(idTxt, 1);
                rg.Children.Add(idTxt);

                // Col 2: Atributo
                TextBlock nameTxt = new TextBlock
                {
                    Text = rowAttr.Name,
                    FontSize = 12,
                    FontWeight = FontWeights.Medium,
                    Foreground = BrTextPrimary(),
                    VerticalAlignment = VerticalAlignment.Center,
                    TextTrimming = TextTrimming.CharacterEllipsis
                };
                Grid.SetColumn(nameTxt, 2);
                rg.Children.Add(nameTxt);

                // Col 3..5: Atual, Pior, Limiar
                AddSmartNumericCell(rg, 3, rowAttr.Current >= 0 ? rowAttr.Current.ToString() : "--", BrTextPrimary());
                AddSmartNumericCell(rg, 4, rowAttr.Worst >= 0 ? rowAttr.Worst.ToString() : "--", BrTextSecondary());
                AddSmartNumericCell(rg, 5, rowAttr.Threshold >= 0 ? rowAttr.Threshold.ToString() : "--", BrTextFaint());

                // Col 6: Valor Bruto (decimal + hex)
                string rawDisplay = !string.IsNullOrEmpty(rowAttr.RawHex)
                    ? string.Format("{0} ({1})", rowAttr.RawValue, rowAttr.RawHex)
                    : rowAttr.RawValue.ToString();
                AddSmartNumericCell(rg, 6, rawDisplay, BrTextPrimary());

                rowBorder.Child = rg;
                smartAttributesStack.Children.Add(rowBorder);
            }
        }

        private void AddSmartNumericCell(Grid g, int col, string text, SolidColorBrush fg)
        {
            TextBlock tb = new TextBlock
            {
                Text = text,
                FontSize = 11.5,
                FontFamily = FontMono,
                Foreground = fg,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(tb, col);
            g.Children.Add(tb);
        }

        private UIElement CreateSmartAlertHelpButton(SmartAttributeRow attr, SolidColorBrush accentBrush)
        {
            string whatIs;
            string canFix;
            GetSmartAlertExplanation(attr, out whatIs, out canFix);

            Border helpBtn = new Border
            {
                Width = 17,
                Height = 17,
                CornerRadius = new CornerRadius(8.5),
                Background = BrSurfacePanel(),
                BorderBrush = accentBrush,
                BorderThickness = new Thickness(1),
                Margin = new Thickness(6, 0, 0, 0),
                Cursor = Cursors.Hand,
                VerticalAlignment = VerticalAlignment.Center,
                ToolTip = "Clique para ver o que é e se dá para resolver"
            };
            helpBtn.Child = new TextBlock
            {
                Text = "?",
                FontSize = 10.5,
                FontFamily = FontMono,
                FontWeight = FontWeights.Bold,
                Foreground = accentBrush,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            System.Windows.Controls.Primitives.Popup pop = new System.Windows.Controls.Primitives.Popup
            {
                PlacementTarget = helpBtn,
                Placement = System.Windows.Controls.Primitives.PlacementMode.Right,
                HorizontalOffset = 8,
                VerticalOffset = -12,
                StaysOpen = false,
                AllowsTransparency = true
            };

            Border popCard = new Border
            {
                Width = 310,
                CornerRadius = new CornerRadius(12),
                Background = FreezeBrush(245, 18, 18, 22),
                BorderBrush = accentBrush,
                BorderThickness = new Thickness(1),
                Padding = new Thickness(14, 12, 14, 12)
            };
            popCard.Effect = new System.Windows.Media.Effects.DropShadowEffect { Color = Colors.Black, BlurRadius = 20, ShadowDepth = 4, Opacity = 0.85 };

            StackPanel popSp = new StackPanel();
            popSp.Children.Add(new TextBlock
            {
                Text = string.Format("{0} · {1}", attr.IdHex, attr.Name),
                FontSize = 11.5,
                FontFamily = FontMono,
                FontWeight = FontWeights.Bold,
                Foreground = accentBrush,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 6)
            });

            popSp.Children.Add(new TextBlock
            {
                Text = "O QUE É:",
                FontSize = 9.5,
                FontFamily = FontMono,
                FontWeight = FontWeights.Bold,
                Foreground = BrTextFaint()
            });
            popSp.Children.Add(new TextBlock
            {
                Text = whatIs,
                FontSize = 11.5,
                Foreground = BrTextPrimary(),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 2, 0, 8)
            });

            popSp.Children.Add(new TextBlock
            {
                Text = "DÁ PARA RESOLVER?",
                FontSize = 9.5,
                FontFamily = FontMono,
                FontWeight = FontWeights.Bold,
                Foreground = BrTextFaint()
            });
            popSp.Children.Add(new TextBlock
            {
                Text = canFix,
                FontSize = 11.5,
                Foreground = BrTextSecondary(),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 2, 0, 0)
            });

            popCard.Child = popSp;
            pop.Child = popCard;

            helpBtn.MouseLeftButtonUp += (s, e) =>
            {
                pop.IsOpen = !pop.IsOpen;
                e.Handled = true;
            };
            helpBtn.MouseEnter += (s, e) => { helpBtn.Background = BrNavActiveBg(); };
            helpBtn.MouseLeave += (s, e) => { helpBtn.Background = BrSurfacePanel(); };

            return helpBtn;
        }

        private static void GetSmartAlertExplanation(SmartAttributeRow attr, out string whatIs, out string canFix)
        {
            string id = (attr.IdHex ?? "").ToUpperInvariant();
            string name = (attr.Name ?? "").ToUpperInvariant();

            if (id == "05" && !name.Contains("PORCENTAGEM"))
            {
                whatIs = "Setores defeituosos no disco que o controlador moveu para uma área reserva (bad blocks realocados).";
                canFix = "Não tem reparo físico (desgaste permanente). Se o número estiver baixo e parado, apenas monitore; se continuar subindo, faça backup e troque o disco.";
            }
            else if (id == "C5")
            {
                whatIs = "Setores instáveis aguardando nova leitura/gravação para decidir se serão recuperados ou isolados.";
                canFix = "Parcialmente: rodar 'chkdsk /r' ou uma formatação completa pode zerar falsos pendentes, mas se voltar a aparecer é sinal de falha física — faça backup.";
            }
            else if (id == "C6")
            {
                whatIs = "Setores que não puderam ser lidos nem corrigidos durante testes internos do disco.";
                canFix = "Não tem reparo definitivo. É um alerta sério de desgaste mecânico/superfície: salve seus arquivos importantes imediatamente.";
            }
            else if (id == "C7")
            {
                whatIs = "Erros de comunicação de dados entre a placa-mãe e o disco (geralmente cabo SATA frouxo ou oxidado).";
                canFix = "Sim! Troque o cabo SATA ou teste outra porta da placa-mãe. O contador histórico não zera, mas o erro para de crescer.";
            }
            else if (id == "BB" || id == "0F")
            {
                whatIs = "Erros de integridade/mídia que o corretor interno (ECC) do disco não conseguiu recuperar.";
                canFix = "Não tem reparo por software. Indica degradação das células ou superfície: faça backup preventivo.";
            }
            else if (id == "BC")
            {
                whatIs = "Operações abortadas porque o disco demorou demais para responder ao sistema.";
                canFix = "Geralmente sim: verifique o cabo de energia da fonte, o cabo SATA e atualize o driver do chipset/armazenamento.";
            }
            else if (id == "C2" || id == "BE" || (id == "02" && name.Contains("TEMPERATURA")))
            {
                whatIs = "A temperatura operacional do disco ultrapassou a faixa ideal recomendada.";
                canFix = "Sim! Melhore a ventilação do gabinete, limpe a poeira ou instale um dissipador M.2 (para NVMe) para manter abaixo de 55 °C.";
            }
            else if (id == "E7" || id == "E9" || (id == "05" && name.Contains("PORCENTAGEM")) || id == "03")
            {
                whatIs = "Indica o nível de desgaste natural das células NAND do SSD ou baixa reserva de blocos extras.";
                canFix = "Não tem como reverter o desgaste físico. Evite encher o SSD acima de 85%, mantenha o TRIM ativo e planeje backup/troca quando passar de 80% de uso.";
            }
            else if (id == "0E" || id == "AE")
            {
                whatIs = "Contagem de quedas de energia ou desligamentos forçados sem encerrar o Windows corretamente.";
                canFix = "Sim! Evite desligar o PC direto no botão/tomada e use um filtro de linha ou nobreak para prevenir corrupção de dados.";
            }
            else if (id == "01" && name.Contains("CRÍTICO"))
            {
                whatIs = "O próprio controlador NVMe disparou uma bandeira de aviso crítico (reserva baixa, superaquecimento ou modo somente leitura).";
                canFix = "Verifique a temperatura primeiro; se estiver normal, faça backup imediato pois o SSD pode entrar em modo somente leitura.";
            }
            else if (id == "10")
            {
                whatIs = "O controlador NVMe registrou eventos no log interno de erros de comando ou mídia.";
                canFix = "Se o número não estiver aumentando e Erros de Mídia (0F) for 0, pode ser algo pontual de driver/Windows. Atualize o driver NVMe/BIOS e acompanhe.";
            }
            else
            {
                whatIs = "Este atributo S.M.A.R.T. saiu da faixa ideal definida pelo fabricante do disco.";
                canFix = "Verifique cabos, temperatura e faça backup preventivo dos dados importantes. Se o valor bruto continuar subindo, considere substituir a unidade.";
            }
        }
    }
}
