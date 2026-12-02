using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Microsoft.Win32;

namespace LunarHubApp
{
    public partial class LunarWindow
    {
        // Paragon & Jogos UI controls
        private Button btnToggleGameAuto;
        private TextBlock txtGameAutoStatus;
        private WrapPanel gameProfilesWrap;
        private TextBox txtCustomGameProc;
        private bool paragonTabLoadedOnce = false;

        // Battery Health UI controls
        private TextBlock txtBatHealthBig;
        private TextBlock txtBatBadge;
        private Border batBadgeBorder;
        private TextBlock txtBatDetails;
        private TextBlock txtBatWearSub;
        private Border batWearFill;

        // Network Jitter UI controls
        private string selectedJitterHost = "1.1.1.1";
        private string selectedJitterLabel = "Cloudflare (1.1.1.1)";
        private WrapPanel jitterTargetWrap;
        private TextBlock txtJitterAvg;
        private TextBlock txtJitterVal;
        private TextBlock txtJitterLoss;
        private TextBlock txtJitterDiag;
        private Border jitterDiagBanner;

        // Paragon Tips UI
        private StackPanel paragonTipsStack;

        // Apps & History UI controls
        private StackPanel historyListStack;
        private TextBlock txtHistoryMeta;
        private StackPanel bloatwareListStack;
        private TextBlock txtBloatwareMeta;
        private bool appsHistoryLoadedOnce = false;

        // Top Bar Auto-Updater pill
        private Border updatePillBorder;
        private TextBlock txtUpdatePillLabel;
        private string latestReleaseUrl = "https://github.com/ItaloSSilva/NTweaks/releases";

        // ==========================================
        // TAB 7: PARAGON & JOGOS (AUTO-OVERDRIVE, BATERIA, JITTER, EXTRAS BIOS)
        // ==========================================
        private Panel BuildParagonGamesTab()
        {
            EnsureDefaultGameProfiles();
            StackPanel root = new StackPanel();

            // 1. AUTO-OVERDRIVE PER GAME (PARAGON GAME PROFILES)
            Border gameCard = CreateCard();
            gameCard.Margin = new Thickness(0, 0, 0, 10);
            StackPanel gameSp = new StackPanel();

            DockPanel gHead = new DockPanel { Margin = new Thickness(0, 0, 0, 10) };
            StackPanel gHeadBtns = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };

            Button btnPerGameExe = CreateSecondaryButton("Otimizar .exe de Jogo");
            btnPerGameExe.Height = 32;
            btnPerGameExe.Margin = new Thickness(0, 0, 8, 0);
            btnPerGameExe.Click += (s, e) =>
            {
                OpenFileDialog ofd = new OpenFileDialog
                {
                    Title = "Selecione o executável (.exe) do jogo",
                    Filter = "Executáveis (*.exe)|*.exe"
                };
                if (ofd.ShowDialog() == true)
                {
                    bool ok = ApplyPerGameWindowsOptimization(ofd.FileName);
                    ShowToast(ok
                        ? ("GPU Alta Performance + Sem FSO aplicados para " + System.IO.Path.GetFileName(ofd.FileName) + "!")
                        : "Não foi possível gravar preferência de GPU para este executável.");
                }
            };

            btnToggleGameAuto = CreateActionButton("Ativar Auto-Overdrive");
            btnToggleGameAuto.Width = 178;
            btnToggleGameAuto.Height = 32;
            btnToggleGameAuto.Click += (s, e) =>
            {
                SetGameAutoOverdriveMonitoring(!isGameAutoOverdriveEnabled);
                UpdateGameAutoOverdriveUiStatus();
            };

            gHeadBtns.Children.Add(btnPerGameExe);
            gHeadBtns.Children.Add(btnToggleGameAuto);
            DockPanel.SetDock(gHeadBtns, Dock.Right);
            gHead.Children.Add(gHeadBtns);

            StackPanel gTitles = new StackPanel { Margin = new Thickness(0, 0, 14, 0) };
            gTitles.Children.Add(CreateLabel("PARAGON GAME PROFILES · AUTO-OVERDRIVE"));
            gTitles.Children.Add(CreateValueTitle("Perfis Automáticos por Jogo"));
            txtGameAutoStatus = new TextBlock
            {
                Text = "Monitoramento desligado · Ao abrir um jogo marcado, aplica Prioridade Alta, pausa serviços e reverte ao fechar.",
                FontSize = 11.5,
                Foreground = BrTextSecondary(),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 2, 0, 0)
            };
            gTitles.Children.Add(txtGameAutoStatus);
            gHead.Children.Add(gTitles);
            gameSp.Children.Add(gHead);

            Border gamesWell = CreateInnerWell(12);
            StackPanel gamesWellSp = new StackPanel();
            gameProfilesWrap = new WrapPanel { Orientation = Orientation.Horizontal };
            RenderGameProfileCheckboxes();
            gamesWellSp.Children.Add(gameProfilesWrap);

            // Add custom game process row
            DockPanel addRow = new DockPanel { Margin = new Thickness(0, 10, 0, 0) };
            Button btnAddGame = CreateSecondaryButton("+ Adicionar Processo");
            btnAddGame.Height = 30;
            btnAddGame.Margin = new Thickness(8, 0, 0, 0);
            btnAddGame.Click += (s, e) =>
            {
                string raw = (txtCustomGameProc.Text ?? "").Trim();
                if (raw.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                    raw = raw.Substring(0, raw.Length - 4);
                if (string.IsNullOrWhiteSpace(raw)) return;
                gameProfiles.Add(new GameProfileItem(raw, raw, "Personalizado", true));
                txtCustomGameProc.Text = "";
                RenderGameProfileCheckboxes();
                ShowToast("Jogo '" + raw + "' adicionado ao Auto-Overdrive!");
            };
            DockPanel.SetDock(btnAddGame, Dock.Right);
            addRow.Children.Add(btnAddGame);

            Border inputHost = new Border
            {
                Background = BrSurfacePanel(),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(10, 4, 10, 4)
            };
            txtCustomGameProc = new TextBox
            {
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Foreground = BrTextPrimary(),
                CaretBrush = BrAzure(),
                FontSize = 11.8,
                FontFamily = FontMono,
                ToolTip = "Digite o nome do processo (ex: eldenring ou RocketLeague)"
            };
            inputHost.Child = txtCustomGameProc;
            addRow.Children.Add(inputHost);
            gamesWellSp.Children.Add(addRow);

            gamesWell.Child = gamesWellSp;
            gameSp.Children.Add(gamesWell);
            gameCard.Child = gameSp;
            root.Children.Add(gameCard);

            // 2. TWO-COLUMN BENTO ROW: BATTERY HEALTH + NETWORK JITTER MONITOR
            Grid twoCol = new Grid { Margin = new Thickness(-6, 0, -6, 6) };
            twoCol.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            twoCol.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.25, GridUnitType.Star) });

            // 2A. BATTERY HEALTH CARD
            Border batCard = CreateCard();
            StackPanel batSp = new StackPanel();
            DockPanel batHead = new DockPanel();
            Button btnRefreshBat = CreateSecondaryButton("Atualizar");
            btnRefreshBat.Height = 28;
            btnRefreshBat.FontSize = 11;
            btnRefreshBat.Click += async (s, e) => await RefreshBatteryHealthUiAsync(true);
            DockPanel.SetDock(btnRefreshBat, Dock.Right);
            batHead.Children.Add(btnRefreshBat);
            batHead.Children.Add(CreateLabel("SAÚDE DA BATERIA (NOTEBOOK)"));
            batSp.Children.Add(batHead);

            Border batWell = CreateInnerWell(12);
            batWell.Margin = new Thickness(0, 10, 0, 8);
            StackPanel batInner = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center };

            txtBatHealthBig = new TextBlock
            {
                Text = "--",
                FontSize = 28,
                FontFamily = FontMono,
                FontWeight = FontWeights.Bold,
                Foreground = BrTextPrimary(),
                HorizontalAlignment = HorizontalAlignment.Center
            };
            batInner.Children.Add(txtBatHealthBig);

            batBadgeBorder = new Border
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                CornerRadius = new CornerRadius(8),
                Background = BrSurfacePanel(),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(10, 3, 10, 3),
                Margin = new Thickness(0, 6, 0, 8)
            };
            txtBatBadge = new TextBlock
            {
                Text = "LENDO...",
                FontSize = 10.5,
                FontFamily = FontMono,
                FontWeight = FontWeights.Bold,
                Foreground = BrTextSecondary()
            };
            batBadgeBorder.Child = txtBatBadge;
            batInner.Children.Add(batBadgeBorder);

            txtBatDetails = new TextBlock
            {
                Text = "Fábrica: -- mWh · Atual: -- mWh\nCiclos: -- · Consumo: -- W",
                FontSize = 11,
                FontFamily = FontMono,
                Foreground = BrTextSecondary(),
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap
            };
            batInner.Children.Add(txtBatDetails);
            batWell.Child = batInner;
            batSp.Children.Add(batWell);

            Border batBarWell = CreateInnerWell(10);
            StackPanel batBarSp = new StackPanel();
            txtBatWearSub = new TextBlock
            {
                Text = "Desgaste: --",
                FontSize = 10.8,
                FontFamily = FontMono,
                Foreground = BrTextSecondary(),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 6)
            };
            batBarSp.Children.Add(txtBatWearSub);
            Border batTrack = new Border { Height = 6, CornerRadius = new CornerRadius(3), Background = BrSurfacePanel() };
            batWearFill = new Border { Height = 6, CornerRadius = new CornerRadius(3), HorizontalAlignment = HorizontalAlignment.Left, Width = 0, Background = BrOptimal() };
            batTrack.Child = batWearFill;
            batBarSp.Children.Add(batTrack);
            batBarWell.Child = batBarSp;
            batSp.Children.Add(batBarWell);

            batCard.Child = batSp;
            Grid.SetColumn(batCard, 0);
            twoCol.Children.Add(batCard);

            // 2B. NETWORK JITTER & PACKET LOSS MONITOR
            Border netCard = CreateCard();
            StackPanel netSp = new StackPanel();
            DockPanel netHead = new DockPanel();
            Button btnRunJitter = CreateActionButton("Testar Jitter (10 pings)");
            btnRunJitter.Width = 172;
            btnRunJitter.Height = 30;
            btnRunJitter.FontSize = 11.2;
            btnRunJitter.Click += async (s, e) => await RunJitterUiAsync(btnRunJitter);
            DockPanel.SetDock(btnRunJitter, Dock.Right);
            netHead.Children.Add(btnRunJitter);
            netHead.Children.Add(CreateLabel("REDE COMPETITIVA · JITTER & PERDA"));
            netSp.Children.Add(netHead);

            jitterTargetWrap = new WrapPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 10, 0, 8) };
            RenderJitterTargetPills();
            netSp.Children.Add(jitterTargetWrap);

            UniformGrid jMetrics = new UniformGrid { Columns = 3, Margin = new Thickness(-3, 0, -3, 8) };
            jMetrics.Children.Add(CreateMiniMetricWell("PING MÉDIO", out txtJitterAvg));
            jMetrics.Children.Add(CreateMiniMetricWell("JITTER", out txtJitterVal));
            jMetrics.Children.Add(CreateMiniMetricWell("PERDA (LOSS)", out txtJitterLoss));
            netSp.Children.Add(jMetrics);

            jitterDiagBanner = CreateInnerWell(10);
            txtJitterDiag = new TextBlock
            {
                Text = "Clique em 'Testar Jitter' para medir oscilação e perda de pacotes em tempo real.",
                FontSize = 11.3,
                Foreground = BrTextSecondary(),
                TextWrapping = TextWrapping.Wrap
            };
            jitterDiagBanner.Child = txtJitterDiag;
            netSp.Children.Add(jitterDiagBanner);

            netCard.Child = netSp;
            Grid.SetColumn(netCard, 1);
            twoCol.Children.Add(netCard);
            root.Children.Add(twoCol);

            // 3. PARAGON EXTRAS (APEX POWER PLAN + INTEGRITY CHECK)
            Border extrasCard = CreateCard();
            extrasCard.Margin = new Thickness(0, 4, 0, 10);
            StackPanel extrasSp = new StackPanel();
            extrasSp.Children.Add(CreateLabel("PARAGON EXTRAS · ENERGIA & INTEGRIDADE"));
            extrasSp.Children.Add(CreateValueTitle("Ferramentas Avançadas de Performance"));

            WrapPanel extraBtns = new WrapPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 10, 0, 0) };
            Button btnApexPlan = CreateActionButton("Ativar Plano Apex / Desempenho Máximo");
            btnApexPlan.Width = 265;
            btnApexPlan.Height = 36;
            btnApexPlan.Margin = new Thickness(0, 0, 10, 8);
            btnApexPlan.Click += async (s, e) =>
            {
                btnApexPlan.IsEnabled = false;
                btnApexPlan.Content = "Aplicando Plano Apex...";
                bool ok = await UnlockAndActivateApexPowerPlanAsync();
                btnApexPlan.IsEnabled = true;
                btnApexPlan.Content = "Ativar Plano Apex / Desempenho Máximo";
                ShowToast(ok ? "Plano Apex (Ultimate Performance + USB/PCIe sem suspensão) ativado!" : "Execute como Administrador para ativar o Plano Apex.");
            };

            Button btnSfcDism = CreateSecondaryButton("Reparar Integridade (DISM + SFC)");
            btnSfcDism.Height = 36;
            btnSfcDism.Margin = new Thickness(0, 0, 10, 8);
            btnSfcDism.Click += async (s, e) =>
            {
                btnSfcDism.IsEnabled = false;
                btnSfcDism.Content = "Verificando (pode levar 2-4 min)...";
                string msg = await RunSystemIntegrityCheckAsync();
                btnSfcDism.IsEnabled = true;
                btnSfcDism.Content = "Reparar Integridade (DISM + SFC)";
                ShowToast(msg);
            };

            Button btnCopySpecs = CreateSecondaryButton("Copiar Specs / Diagnóstico");
            btnCopySpecs.Height = 36;
            btnCopySpecs.Margin = new Thickness(0, 0, 0, 8);
            btnCopySpecs.Click += (s, e) => CopyDiagnosticReportToClipboard();

            extraBtns.Children.Add(btnApexPlan);
            extraBtns.Children.Add(btnSfcDism);
            extraBtns.Children.Add(btnCopySpecs);
            extrasSp.Children.Add(extraBtns);
            extrasCard.Child = extrasSp;
            root.Children.Add(extrasCard);

            // 4. PARAGON BIOS & GPU EXPERT CHECKLIST (WITH "?" POPUPS)
            Border tipsCard = CreateCard();
            tipsCard.Margin = new Thickness(0, 0, 0, 6);
            StackPanel tipsSp = new StackPanel();
            tipsSp.Children.Add(CreateLabel("GUIA ESPECIALISTA PARAGON · BIOS, GPU & INPUT"));
            tipsSp.Children.Add(CreateValueTitle("Checklist de Otimização Manual (Clique no '?' para ver como fazer)"));
            paragonTipsStack = new StackPanel { Margin = new Thickness(0, 10, 0, 0) };
            RenderParagonTipsList();
            tipsSp.Children.Add(paragonTipsStack);
            tipsCard.Child = tipsSp;
            root.Children.Add(tipsCard);

            return root;
        }

        private Border CreateMiniMetricWell(string label, out TextBlock valTxt)
        {
            Border w = CreateInnerWell(10);
            w.Margin = new Thickness(3);
            w.Padding = new Thickness(10, 8, 10, 8);
            StackPanel sp = new StackPanel();
            sp.Children.Add(new TextBlock { Text = label, FontSize = 9.5, FontFamily = FontMono, FontWeight = FontWeights.Bold, Foreground = BrTextFaint() });
            valTxt = new TextBlock { Text = "--", FontSize = 15, FontFamily = FontMono, FontWeight = FontWeights.Bold, Foreground = BrTextPrimary(), Margin = new Thickness(0, 4, 0, 0) };
            sp.Children.Add(valTxt);
            w.Child = sp;
            return w;
        }

        private void RenderGameProfileCheckboxes()
        {
            if (gameProfilesWrap == null) return;
            gameProfilesWrap.Children.Clear();
            foreach (GameProfileItem item in gameProfiles)
            {
                GameProfileItem gp = item;
                Border chip = new Border
                {
                    CornerRadius = new CornerRadius(10),
                    Background = gp.Enabled ? BrNavActiveBg() : BrSurfacePanel(),
                    BorderBrush = gp.Enabled ? BrAzure() : BorderLineBrush(),
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(10, 6, 12, 6),
                    Margin = new Thickness(0, 0, 8, 8),
                    Cursor = Cursors.Hand
                };
                StackPanel row = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
                Ellipse dot = new Ellipse { Width = 7, Height = 7, Fill = gp.Enabled ? BrAzure() : BrTextFaint(), Margin = new Thickness(0, 0, 7, 0) };
                TextBlock lbl = new TextBlock { Text = gp.Name, FontSize = 11.8, FontWeight = gp.Enabled ? FontWeights.SemiBold : FontWeights.Normal, Foreground = gp.Enabled ? BrTextPrimary() : BrTextSecondary() };
                row.Children.Add(dot);
                row.Children.Add(lbl);
                chip.Child = row;
                chip.MouseLeftButtonUp += (s, e) =>
                {
                    gp.Enabled = !gp.Enabled;
                    RenderGameProfileCheckboxes();
                };
                gameProfilesWrap.Children.Add(chip);
            }
        }

        private void UpdateGameAutoOverdriveUiStatus()
        {
            if (btnToggleGameAuto != null)
            {
                btnToggleGameAuto.Content = isGameAutoOverdriveEnabled ? "Desativar Auto-Overdrive" : "Ativar Auto-Overdrive";
            }
            if (txtGameAutoStatus != null)
            {
                if (isGameBoostCurrentlyActive)
                {
                    txtGameAutoStatus.Text = "● JOGO ATIVO: " + activeBoostedGameName + " (" + activeBoostedGameProc + ".exe) — Prioridade Alta + Overdrive aplicados!";
                    txtGameAutoStatus.Foreground = BrOptimal();
                }
                else if (isGameAutoOverdriveEnabled)
                {
                    txtGameAutoStatus.Text = "● Monitorando jogos selecionados em segundo plano (0% lag) — aplicará automaticamente ao abrir.";
                    txtGameAutoStatus.Foreground = BrAzure();
                }
                else
                {
                    txtGameAutoStatus.Text = "Monitoramento desligado · Ao abrir um jogo marcado, aplica Prioridade Alta, pausa serviços e reverte ao fechar.";
                    txtGameAutoStatus.Foreground = BrTextSecondary();
                }
            }
        }

        private void RenderJitterTargetPills()
        {
            if (jitterTargetWrap == null) return;
            jitterTargetWrap.Children.Clear();
            var targets = new[]
            {
                new { Label = "Cloudflare (1.1.1.1)", Host = "1.1.1.1" },
                new { Label = "Google (8.8.8.8)", Host = "8.8.8.8" },
                new { Label = "Riot BR (SP)", Host = "104.160.136.3" },
                new { Label = "Valve BR (SP)", Host = "209.197.29.1" }
            };
            foreach (var t in targets)
            {
                string host = t.Host;
                string label = t.Label;
                bool active = (selectedJitterHost == host);
                Border p = new Border
                {
                    CornerRadius = new CornerRadius(8),
                    Background = active ? BrNavActiveBg() : BrSurfaceWell(),
                    BorderBrush = active ? BrAzure() : BorderLineBrush(),
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(9, 4, 9, 4),
                    Margin = new Thickness(0, 0, 6, 6),
                    Cursor = Cursors.Hand
                };
                p.Child = new TextBlock { Text = label, FontSize = 10.8, FontFamily = FontMono, Foreground = active ? BrAzure() : BrTextSecondary() };
                p.MouseLeftButtonUp += (s, e) =>
                {
                    selectedJitterHost = host;
                    selectedJitterLabel = label;
                    RenderJitterTargetPills();
                };
                jitterTargetWrap.Children.Add(p);
            }
        }

        private async Task RunJitterUiAsync(Button btn)
        {
            string old = btn.Content.ToString();
            btn.IsEnabled = false;
            btn.Content = "Medindo...";
            txtJitterDiag.Text = "Enviando 10 pacotes ICMP para " + selectedJitterLabel + "...";

            NetworkJitterResult res = await RunNetworkJitterTestAsync(selectedJitterHost, selectedJitterLabel);
            txtJitterAvg.Text = res.AvgMs >= 0 ? (res.AvgMs.ToString("0.0") + " ms") : "N/A";
            txtJitterVal.Text = res.JitterMs >= 0 ? (res.JitterMs.ToString("0.0") + " ms") : "N/A";
            txtJitterLoss.Text = res.PacketLossPct.ToString("0.0") + "%";

            SolidColorBrush col = res.Severity == "Crítico" ? BrCritical() : (res.Severity == "Alerta" ? BrWarning() : BrOptimal());
            txtJitterLoss.Foreground = res.PacketLossPct > 0 ? BrCritical() : BrOptimal();
            txtJitterVal.Foreground = res.JitterMs >= 8.0 ? BrWarning() : BrOptimal();
            jitterDiagBanner.BorderBrush = col;
            txtJitterDiag.Text = res.Diagnosis + (res.MinMs >= 0 ? string.Format(" (Min {0} ms / Máx {1} ms)", res.MinMs, res.MaxMs) : "");
            txtJitterDiag.Foreground = BrTextPrimary();

            btn.IsEnabled = true;
            btn.Content = old;
        }

        private async Task RefreshBatteryHealthUiAsync(bool showToast)
        {
            BatteryHealthInfo bat = await Task.Run(() => CollectBatteryHealth());
            cachedBatteryHealth = bat;

            if (!bat.HasBattery)
            {
                txtBatHealthBig.Text = "PC";
                txtBatHealthBig.Foreground = BrAzure();
                txtBatBadge.Text = "DESKTOP · SEM BATERIA";
                txtBatBadge.Foreground = BrAzure();
                batBadgeBorder.BorderBrush = BrAzure();
                txtBatDetails.Text = "Nenhuma bateria interna detectada.\nMódulo otimizado para notebooks.";
                txtBatWearSub.Text = "Alimentação AC direta";
                batWearFill.Width = 0;
                return;
            }

            SolidColorBrush col = bat.StatusText == "Crítico" ? BrCritical() : (bat.StatusText == "Alerta" ? BrWarning() : BrOptimal());
            txtBatHealthBig.Text = bat.HealthPercent >= 0 ? (bat.HealthPercent + "%") : (bat.ChargePercent >= 0 ? (bat.ChargePercent + "%") : "OK");
            txtBatHealthBig.Foreground = col;
            txtBatBadge.Text = (bat.StatusText ?? "OK").ToUpperInvariant() + (bat.IsCharging ? " · AC" : "");
            txtBatBadge.Foreground = col;
            batBadgeBorder.BorderBrush = col;

            string des = bat.DesignCapacityMwh > 0 ? (bat.DesignCapacityMwh + " mWh") : "N/A";
            string full = bat.FullChargeCapacityMwh > 0 ? (bat.FullChargeCapacityMwh + " mWh") : "N/A";
            string cyc = bat.CycleCount >= 0 ? bat.CycleCount.ToString() : "N/A";
            string w = bat.PowerRateWatts >= 0 ? (bat.PowerRateWatts.ToString("0.0") + " W") : "N/A";
            txtBatDetails.Text = string.Format("Fábrica: {0} · Atual: {1}\nCiclos: {2} · Consumo: {3}", des, full, cyc, w);

            if (bat.WearPercent >= 0)
            {
                txtBatWearSub.Text = string.Format("Desgaste da bateria: {0}% perdido", bat.WearPercent);
                batWearFill.Width = Math.Max(4, Math.Min(180, (bat.WearPercent / 100.0) * 180.0));
                batWearFill.Background = col;
            }
            else
            {
                txtBatWearSub.Text = string.IsNullOrEmpty(bat.Note) ? "Carga atual: " + bat.ChargePercent + "%" : bat.Note;
                batWearFill.Width = 0;
            }

            if (showToast) ShowToast("Leitura de saúde da bateria atualizada!");
        }

        private void RenderParagonTipsList()
        {
            if (paragonTipsStack == null) return;
            paragonTipsStack.Children.Clear();
            List<ParagonTipItem> tips = GetParagonBiosAndExtrasTips();
            foreach (ParagonTipItem tip in tips)
            {
                ParagonTipItem item = tip;
                Border row = CreateInnerWell(10);
                row.Margin = new Thickness(0, 0, 0, 8);
                row.Padding = new Thickness(12, 10, 12, 10);

                DockPanel dp = new DockPanel();
                StackPanel right = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };

                Border statusPill = new Border
                {
                    CornerRadius = new CornerRadius(6),
                    Background = BrSurfacePanel(),
                    BorderBrush = BorderLineBrush(),
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(8, 3, 8, 3),
                    Margin = new Thickness(8, 0, 0, 0)
                };
                statusPill.Child = new TextBlock { Text = item.LiveStatus, FontSize = 10, FontFamily = FontMono, Foreground = BrAzure() };
                right.Children.Add(statusPill);
                right.Children.Add(CreateGenericHelpPopupButton(item.Title, item.WhatIs, item.HowTo, "COMO FAZER:", BrAzure()));

                DockPanel.SetDock(right, Dock.Right);
                dp.Children.Add(right);

                StackPanel left = new StackPanel();
                StackPanel tRow = new StackPanel { Orientation = Orientation.Horizontal };
                Border tagB = new Border { CornerRadius = new CornerRadius(4), Background = BrNavActiveBg(), Padding = new Thickness(6, 1, 6, 1), Margin = new Thickness(0, 0, 8, 0) };
                tagB.Child = new TextBlock { Text = item.Tag, FontSize = 9.5, FontFamily = FontMono, FontWeight = FontWeights.Bold, Foreground = BrAzure() };
                tRow.Children.Add(tagB);
                tRow.Children.Add(new TextBlock { Text = item.Title, FontSize = 12.2, FontWeight = FontWeights.SemiBold, Foreground = BrTextPrimary() });
                left.Children.Add(tRow);
                left.Children.Add(new TextBlock { Text = item.Summary, FontSize = 11.2, Foreground = BrTextSecondary(), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 0, 0) });
                dp.Children.Add(left);

                row.Child = dp;
                paragonTipsStack.Children.Add(row);
            }
        }

        private UIElement CreateGenericHelpPopupButton(string title, string whatIs, string actionText, string secondHeader, SolidColorBrush accentBrush)
        {
            Border helpBtn = new Border
            {
                Width = 19,
                Height = 19,
                CornerRadius = new CornerRadius(9.5),
                Background = BrSurfacePanel(),
                BorderBrush = accentBrush,
                BorderThickness = new Thickness(1),
                Margin = new Thickness(8, 0, 0, 0),
                Cursor = Cursors.Hand,
                VerticalAlignment = VerticalAlignment.Center
            };
            helpBtn.Child = new TextBlock { Text = "?", FontSize = 10.5, FontFamily = FontMono, FontWeight = FontWeights.Bold, Foreground = accentBrush, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };

            Popup pop = new Popup
            {
                PlacementTarget = helpBtn,
                Placement = PlacementMode.Left,
                HorizontalOffset = -8,
                StaysOpen = false,
                AllowsTransparency = true
            };
            Border popCard = new Border
            {
                Width = 320,
                CornerRadius = new CornerRadius(12),
                Background = FreezeBrush(246, 18, 18, 22),
                BorderBrush = accentBrush,
                BorderThickness = new Thickness(1),
                Padding = new Thickness(14, 12, 14, 12)
            };
            StackPanel sp = new StackPanel();
            sp.Children.Add(new TextBlock { Text = title, FontSize = 11.8, FontWeight = FontWeights.Bold, Foreground = accentBrush, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 6) });
            sp.Children.Add(new TextBlock { Text = "O QUE É:", FontSize = 9.5, FontFamily = FontMono, FontWeight = FontWeights.Bold, Foreground = BrTextFaint() });
            sp.Children.Add(new TextBlock { Text = whatIs, FontSize = 11.4, Foreground = BrTextPrimary(), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 8) });
            sp.Children.Add(new TextBlock { Text = secondHeader, FontSize = 9.5, FontFamily = FontMono, FontWeight = FontWeights.Bold, Foreground = BrTextFaint() });
            sp.Children.Add(new TextBlock { Text = actionText, FontSize = 11.4, Foreground = BrTextSecondary(), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) });
            popCard.Child = sp;
            pop.Child = popCard;

            helpBtn.MouseLeftButtonUp += (s, e) => { pop.IsOpen = !pop.IsOpen; e.Handled = true; };
            return helpBtn;
        }

        // ==========================================
        // TAB 8: APPS BLOATWARE & HISTÓRICO DE REVERSÃO
        // ==========================================
        private Panel BuildAppsAndHistoryTab()
        {
            StackPanel root = new StackPanel();

            // 1. CENTRAL DE HISTÓRICO & REVERSÃO EM 1 CLIQUE
            Border histCard = CreateCard();
            histCard.Margin = new Thickness(0, 0, 0, 10);
            StackPanel histSp = new StackPanel();

            DockPanel hHead = new DockPanel { Margin = new Thickness(0, 0, 0, 10) };
            StackPanel hBtns = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };

            Button btnRefreshHist = CreateSecondaryButton("Atualizar");
            btnRefreshHist.Height = 32;
            btnRefreshHist.Margin = new Thickness(0, 0, 8, 0);
            btnRefreshHist.Click += (s, e) => RefreshHistoryListUi();

            Button btnRestoreDefaults = CreateActionButton("Restaurar Padrão do Windows");
            btnRestoreDefaults.Width = 212;
            btnRestoreDefaults.Height = 32;
            btnRestoreDefaults.Click += async (s, e) =>
            {
                btnRestoreDefaults.IsEnabled = false;
                btnRestoreDefaults.Content = "Restaurando...";
                int n = await RestoreAllWindowsDefaultsAsync();
                RefreshHistoryListUi();
                btnRestoreDefaults.IsEnabled = true;
                btnRestoreDefaults.Content = "Restaurar Padrão do Windows";
                ShowToast(n > 0 ? (n + " tweak(s) revertidos para o padrão do Windows!") : "Nenhum tweak ativo para reverter.");
            };

            hBtns.Children.Add(btnRefreshHist);
            hBtns.Children.Add(btnRestoreDefaults);
            DockPanel.SetDock(hBtns, Dock.Right);
            hHead.Children.Add(hBtns);

            StackPanel hTitles = new StackPanel();
            hTitles.Children.Add(CreateLabel("SEGURANÇA & AUDITORIA DE ALTERAÇÕES"));
            hTitles.Children.Add(CreateValueTitle("Central de Histórico e Reversão em 1 Clique"));
            txtHistoryMeta = new TextBlock { Text = "0 alterações registradas", FontSize = 11, FontFamily = FontMono, Foreground = BrTextFaint(), Margin = new Thickness(0, 2, 0, 0) };
            hTitles.Children.Add(txtHistoryMeta);
            hHead.Children.Add(hTitles);
            histSp.Children.Add(hHead);

            Border histWell = CreateInnerWell(12);
            historyListStack = new StackPanel();
            histWell.Child = historyListStack;
            histSp.Children.Add(histWell);
            histCard.Child = histSp;
            root.Children.Add(histCard);

            // 2. GERENCIADOR VISUAL DE BLOATWARE & APPS
            Border bloatCard = CreateCard();
            StackPanel bloatSp = new StackPanel();

            DockPanel bHead = new DockPanel { Margin = new Thickness(0, 0, 0, 10) };
            Button btnScanBloat = CreateActionButton("Escanear Apps");
            btnScanBloat.Width = 140;
            btnScanBloat.Height = 32;
            btnScanBloat.Click += async (s, e) => await RefreshBloatwareUiAsync(btnScanBloat);
            DockPanel.SetDock(btnScanBloat, Dock.Right);
            bHead.Children.Add(btnScanBloat);

            StackPanel bTitles = new StackPanel();
            bTitles.Children.Add(CreateLabel("DEBLOAT VISUAL · APPX & WINGET"));
            bTitles.Children.Add(CreateValueTitle("Gerenciador de Apps Pré-instalados (Remover / Reinstalar)"));
            txtBloatwareMeta = new TextBlock { Text = "Clique em 'Escanear Apps' para verificar quais apps pré-instalados estão no Windows.", FontSize = 11.2, Foreground = BrTextSecondary(), Margin = new Thickness(0, 2, 0, 0) };
            bTitles.Children.Add(txtBloatwareMeta);
            bHead.Children.Add(bTitles);
            bloatSp.Children.Add(bHead);

            Border bloatWell = CreateInnerWell(12);
            bloatwareListStack = new StackPanel();
            bloatWell.Child = bloatwareListStack;
            bloatSp.Children.Add(bloatWell);
            bloatCard.Child = bloatSp;
            root.Children.Add(bloatCard);

            return root;
        }

        private void RefreshHistoryListUi()
        {
            if (historyListStack == null) return;
            historyListStack.Children.Clear();
            List<TweakHistoryEntry> entries = LoadTweakHistory();
            if (txtHistoryMeta != null) txtHistoryMeta.Text = entries.Count + " alteração(ões) registrada(s)";

            if (entries.Count == 0)
            {
                historyListStack.Children.Add(new TextBlock
                {
                    Text = "Nenhuma alteração registrada ainda. Cada tweak aplicado pelo NTweaks aparecerá aqui com botão 'Desfazer'.",
                    FontSize = 11.8,
                    Foreground = BrTextSecondary(),
                    TextWrapping = TextWrapping.Wrap
                });
                return;
            }

            foreach (TweakHistoryEntry entry in entries)
            {
                TweakHistoryEntry item = entry;
                DockPanel row = new DockPanel { Margin = new Thickness(0, 4, 0, 4) };

                Button btnUndo = CreateSecondaryButton("Desfazer");
                btnUndo.Height = 26;
                btnUndo.FontSize = 10.5;
                btnUndo.Padding = new Thickness(10, 2, 10, 2);
                btnUndo.Click += async (s, e) =>
                {
                    btnUndo.IsEnabled = false;
                    await Task.Run(() => ApplyTweakInSystem(item.TweakId, !item.Enabled));
                    await RefreshLiveSystemStatesAsync(false);
                    RefreshHistoryListUi();
                    ShowToast("Alteração '" + item.Title + "' revertida!");
                };
                DockPanel.SetDock(btnUndo, Dock.Right);
                row.Children.Add(btnUndo);

                StackPanel left = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
                left.Children.Add(new TextBlock { Text = item.Timestamp + "  ", FontSize = 10.5, FontFamily = FontMono, Foreground = BrTextFaint(), VerticalAlignment = VerticalAlignment.Center });
                Border badge = new Border
                {
                    CornerRadius = new CornerRadius(4),
                    Background = item.Enabled ? BrOptimalTrack() : BrSurfacePanel(),
                    Padding = new Thickness(6, 1, 6, 1),
                    Margin = new Thickness(0, 0, 8, 0)
                };
                badge.Child = new TextBlock { Text = item.Enabled ? "ATIVADO" : "REVERTIDO", FontSize = 9.5, FontFamily = FontMono, FontWeight = FontWeights.Bold, Foreground = item.Enabled ? BrOptimal() : BrTextSecondary() };
                left.Children.Add(badge);
                left.Children.Add(new TextBlock { Text = item.Title, FontSize = 11.8, Foreground = BrTextPrimary(), VerticalAlignment = VerticalAlignment.Center });
                row.Children.Add(left);

                historyListStack.Children.Add(row);
            }
        }

        private async Task RefreshBloatwareUiAsync(Button scanBtn)
        {
            if (scanBtn != null) { scanBtn.IsEnabled = false; scanBtn.Content = "Escaneando..."; }
            List<BloatwareAppItem> apps = await ScanInstalledBloatwareAppsAsync();
            int installedCount = apps.Count(a => a.IsInstalled);
            if (txtBloatwareMeta != null)
                txtBloatwareMeta.Text = string.Format("{0} de {1} apps pré-instalados detectados no Windows.", installedCount, apps.Count);

            bloatwareListStack.Children.Clear();
            foreach (BloatwareAppItem app in apps)
            {
                BloatwareAppItem item = app;
                DockPanel row = new DockPanel { Margin = new Thickness(0, 4, 0, 4) };

                Button btnAct = CreateSecondaryButton(item.IsInstalled ? "Remover" : "Reinstalar");
                btnAct.Height = 28;
                btnAct.FontSize = 11;
                btnAct.Click += async (s, e) =>
                {
                    btnAct.IsEnabled = false;
                    btnAct.Content = item.IsInstalled ? "Removendo..." : "Instalando...";
                    int code = item.IsInstalled ? await RemoveBloatwareAppAsync(item) : await ReinstallBloatwareAppAsync(item);
                    ShowToast(code == 0 ? (item.Name + " atualizado com sucesso!") : (item.Name + " retornou código " + code + "."));
                    await RefreshBloatwareUiAsync(null);
                };
                DockPanel.SetDock(btnAct, Dock.Right);
                row.Children.Add(btnAct);

                StackPanel left = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                StackPanel top = new StackPanel { Orientation = Orientation.Horizontal };
                top.Children.Add(new Ellipse { Width = 7, Height = 7, Fill = item.IsInstalled ? BrWarning() : BrOptimal(), Margin = new Thickness(0, 0, 7, 0) });
                top.Children.Add(new TextBlock { Text = item.Name, FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = BrTextPrimary() });
                top.Children.Add(new TextBlock { Text = item.IsInstalled ? "  · INSTALADO" : "  · REMOVIDO", FontSize = 10, FontFamily = FontMono, Foreground = item.IsInstalled ? BrWarning() : BrOptimal(), VerticalAlignment = VerticalAlignment.Center });
                left.Children.Add(top);
                left.Children.Add(new TextBlock { Text = item.Description, FontSize = 11, Foreground = BrTextSecondary(), Margin = new Thickness(14, 1, 0, 0) });
                row.Children.Add(left);

                bloatwareListStack.Children.Add(row);
            }
            if (scanBtn != null) { scanBtn.IsEnabled = true; scanBtn.Content = "Escanear Apps"; }
        }

        // ==========================================
        // HELPERS: CLIPBOARD SPECS & AUTO-UPDATER
        // ==========================================
        private void CopyDiagnosticReportToClipboard()
        {
            try
            {
                string report = BuildFullDiagnosticReportText();
                Clipboard.SetText(report);
                ShowToast("Relatório completo (Specs + S.M.A.R.T. + Bateria) copiado para a área de transferência!");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("CopyDiagnosticReportToClipboard: " + ex.Message);
                ShowToast("Não foi possível copiar para a área de transferência.");
            }
        }

        private async Task CheckAndShowAutoUpdaterPillAsync()
        {
            ReleaseUpdateInfo upd = await CheckGitHubLatestReleaseAsync();
            if (upd != null && upd.UpdateAvailable && updatePillBorder != null && txtUpdatePillLabel != null)
            {
                latestReleaseUrl = upd.ReleaseUrl;
                txtUpdatePillLabel.Text = "Nova " + upd.LatestTag + " · Atualizar";
                updatePillBorder.Visibility = Visibility.Visible;
            }
        }
    }
}
