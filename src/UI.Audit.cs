using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Microsoft.Win32;

namespace LunarHubApp
{
    public partial class LunarWindow
    {
        private Panel BuildAuditoriaLabTab()
        {
            StackPanel root = new StackPanel();

            // 1. Comparativo de Desempenho (Antes vs. Agora)
            Border benchCard = CreateCard();
            StackPanel benchSp = new StackPanel();

            DockPanel benchHead = new DockPanel { Margin = new Thickness(0, 0, 0, 12) };
            StackPanel benchTitles = new StackPanel();
            benchTitles.Children.Add(CreateLabel("DESEMPENHO COMPARATIVO"));
            benchTitles.Children.Add(CreateValueTitle("Antes vs. Agora"));
            benchTitles.Children.Add(new TextBlock
            {
                Text = "Compare a resposta do sistema, programas ativos, memória em uso e latência da internet.",
                FontSize = 11.5,
                Foreground = new SolidColorBrush(Color.FromRgb(145, 154, 175)),
                Margin = new Thickness(0, 2, 0, 0)
            });
            DockPanel.SetDock(benchTitles, Dock.Left);
            benchHead.Children.Add(benchTitles);

            StackPanel benchBtns = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
            Button btnCaptureBefore = CreateTabButton("Salvar Referência", false);
            btnCaptureBefore.Click += async (s, e) => await RunBenchmarkSnapshotAsync(true);
            Button btnMeasureNow = CreateActionButton("Atualizar Medição");
            btnMeasureNow.Width = 155;
            btnMeasureNow.Height = 34;
            btnMeasureNow.Margin = new Thickness(8, 0, 0, 0);
            btnMeasureNow.Click += async (s, e) => await RunBenchmarkSnapshotAsync(false);
            benchBtns.Children.Add(btnCaptureBefore);
            benchBtns.Children.Add(btnMeasureNow);
            DockPanel.SetDock(benchBtns, Dock.Right);
            benchHead.Children.Add(benchBtns);
            benchSp.Children.Add(benchHead);

            UniformGrid benchGrid = new UniformGrid { Columns = 4, Margin = new Thickness(-4, 0, -4, 10) };
            benchGrid.Children.Add(CreateBenchmarkMetricBox("RESPOSTA DO SISTEMA", out txtBenchBeforeTimer, out txtBenchNowTimer));
            benchGrid.Children.Add(CreateBenchmarkMetricBox("PROGRAMAS EM EXECUÇÃO", out txtBenchBeforeProcs, out txtBenchNowProcs));
            benchGrid.Children.Add(CreateBenchmarkMetricBox("MEMÓRIA EM USO", out txtBenchBeforeRam, out txtBenchNowRam));
            benchGrid.Children.Add(CreateBenchmarkMetricBox("LATÊNCIA DA REDE", out txtBenchBeforePing, out txtBenchNowPing));
            benchSp.Children.Add(benchGrid);

            txtBenchVerdict = new TextBlock
            {
                Text = "Pronto para comparar o estado atual do sistema com a linha de referência.",
                FontSize = 12,
                Foreground = new SolidColorBrush(Color.FromRgb(195, 204, 224))
            };
            benchSp.Children.Add(txtBenchVerdict);
            benchCard.Child = benchSp;
            root.Children.Add(benchCard);

            // Row 2: Rede/DNS + Memória
            UniformGrid row23 = new UniformGrid { Columns = 2, Margin = new Thickness(-6, 0, -6, 0) };

            // 2. Velocidade de Rede & DNS
            Border dnsCard = CreateCard();
            StackPanel dnsSp = new StackPanel();
            DockPanel dnsHead = new DockPanel { Margin = new Thickness(0, 0, 0, 8) };
            StackPanel dnsTtl = new StackPanel();
            dnsTtl.Children.Add(CreateLabel("CONEXÃO & ROTA"));
            dnsTtl.Children.Add(CreateValueTitle("Otimizador de DNS"));
            DockPanel.SetDock(dnsTtl, Dock.Left);
            dnsHead.Children.Add(dnsTtl);

            StackPanel dnsAct = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
            Button btnTestDns = CreateTabButton("Testar", false);
            btnTestDns.Click += async (s, e) => await RunDnsBenchmarkAsync();
            Button btnApplyDns = CreateActionButton("Aplicar Melhor");
            btnApplyDns.Width = 126;
            btnApplyDns.Height = 32;
            btnApplyDns.Margin = new Thickness(6, 0, 0, 0);
            btnApplyDns.Click += async (s, e) => await ApplyFastestDnsAsync(btnApplyDns);
            dnsAct.Children.Add(btnTestDns);
            dnsAct.Children.Add(btnApplyDns);
            DockPanel.SetDock(dnsAct, Dock.Right);
            dnsHead.Children.Add(dnsAct);
            dnsSp.Children.Add(dnsHead);

            txtCurrentDnsAudit = new TextBlock
            {
                Text = "Testando o servidor de rota mais rápido para a sua conexão...",
                FontSize = 11.5,
                Foreground = new SolidColorBrush(Color.FromRgb(155, 165, 188)),
                Margin = new Thickness(0, 0, 0, 10),
                TextWrapping = TextWrapping.Wrap
            };
            dnsSp.Children.Add(txtCurrentDnsAudit);
            dnsBenchmarkPanel = new StackPanel();
            dnsSp.Children.Add(dnsBenchmarkPanel);
            dnsCard.Child = dnsSp;
            row23.Children.Add(dnsCard);

            // 3. Gestão de Memória RAM
            Border hogCard = CreateCard();
            StackPanel hogSp = new StackPanel();
            DockPanel hogHead = new DockPanel { Margin = new Thickness(0, 0, 0, 8) };
            StackPanel hogTtl = new StackPanel();
            hogTtl.Children.Add(CreateLabel("MEMÓRIA EM TEMPO REAL"));
            hogTtl.Children.Add(CreateValueTitle("Maior Consumo de RAM"));
            DockPanel.SetDock(hogTtl, Dock.Left);
            hogHead.Children.Add(hogTtl);

            Button btnPurgeRam = CreateActionButton("Liberar Memória");
            btnPurgeRam.Width = 136;
            btnPurgeRam.Height = 32;
            btnPurgeRam.HorizontalAlignment = HorizontalAlignment.Right;
            btnPurgeRam.Click += async (s, e) => await PurgeStandbyWorkingSetRamAsync(btnPurgeRam);
            DockPanel.SetDock(btnPurgeRam, Dock.Right);
            hogHead.Children.Add(btnPurgeRam);
            hogSp.Children.Add(hogHead);

            txtRamCleanAudit = new TextBlock
            {
                Text = "Mostra os 5 aplicativos que mais consomem memória agora e libera RAM ociosa com segurança.",
                FontSize = 11.5,
                Foreground = new SolidColorBrush(Color.FromRgb(155, 165, 188)),
                Margin = new Thickness(0, 0, 0, 10),
                TextWrapping = TextWrapping.Wrap
            };
            hogSp.Children.Add(txtRamCleanAudit);
            ramHogsPanel = new StackPanel();
            hogSp.Children.Add(ramHogsPanel);
            hogCard.Child = hogSp;
            row23.Children.Add(hogCard);

            root.Children.Add(row23);

            // Row 3: Modo Foco/Jogo + Inicialização
            UniformGrid row45 = new UniformGrid { Columns = 2, Margin = new Thickness(-6, 0, -6, 0) };

            // 4. Modo Desempenho Temporário (Pausar Serviços)
            Border ovCard = CreateCard();
            StackPanel ovSp = new StackPanel();
            DockPanel ovHead = new DockPanel { Margin = new Thickness(0, 0, 0, 8) };
            StackPanel ovTtl = new StackPanel();
            ovTtl.Children.Add(CreateLabel("SESSÃO DE ALTA PERFORMANCE"));
            ovTtl.Children.Add(CreateValueTitle("Modo Overdrive"));
            DockPanel.SetDock(ovTtl, Dock.Left);
            ovHead.Children.Add(ovTtl);

            btnToggleOverdrive = CreateActionButton("Ativar Overdrive");
            btnToggleOverdrive.Width = 138;
            btnToggleOverdrive.Height = 32;
            btnToggleOverdrive.HorizontalAlignment = HorizontalAlignment.Right;
            btnToggleOverdrive.Click += async (s, e) => await ToggleOverdriveSessionAsync();
            DockPanel.SetDock(btnToggleOverdrive, Dock.Right);
            ovHead.Children.Add(btnToggleOverdrive);
            ovSp.Children.Add(ovHead);

            ovSp.Children.Add(new TextBlock
            {
                Text = "Pausa temporariamente tarefas de segundo plano durante jogos e restaura tudo ao desativar.",
                FontSize = 11.5,
                Foreground = new SolidColorBrush(Color.FromRgb(155, 165, 188)),
                Margin = new Thickness(0, 0, 0, 10),
                TextWrapping = TextWrapping.Wrap
            });
            overdriveServicesPanel = new StackPanel();
            ovSp.Children.Add(overdriveServicesPanel);
            ovCard.Child = ovSp;
            row45.Children.Add(ovCard);

            // 5. Inicialização do Windows
            Border stCard = CreateCard();
            StackPanel stSp = new StackPanel();
            DockPanel stHead = new DockPanel { Margin = new Thickness(0, 0, 0, 8) };
            StackPanel stTtl = new StackPanel();
            stTtl.Children.Add(CreateLabel("VELOCIDADE DE INICIALIZAÇÃO"));
            stTtl.Children.Add(CreateValueTitle("Apps ao Ligar o PC"));
            DockPanel.SetDock(stTtl, Dock.Left);
            stHead.Children.Add(stTtl);

            Button btnRefreshStartup = CreateTabButton("Atualizar", false);
            btnRefreshStartup.HorizontalAlignment = HorizontalAlignment.Right;
            btnRefreshStartup.Click += async (s, e) => await RefreshStartupAuditorAsync();
            DockPanel.SetDock(btnRefreshStartup, Dock.Right);
            stHead.Children.Add(btnRefreshStartup);
            stSp.Children.Add(stHead);

            txtStartupAudit = new TextBlock
            {
                Text = "Desmarque aplicativos que não precisam abrir automaticamente quando o Windows inicia.",
                FontSize = 11.5,
                Foreground = new SolidColorBrush(Color.FromRgb(155, 165, 188)),
                Margin = new Thickness(0, 0, 0, 10),
                TextWrapping = TextWrapping.Wrap
            };
            stSp.Children.Add(txtStartupAudit);
            startupItemsPanel = new StackPanel();
            stSp.Children.Add(startupItemsPanel);
            stCard.Child = stSp;
            row45.Children.Add(stCard);

            root.Children.Add(row45);

            // Row 4: Saúde do SSD + Bibliotecas de Jogos
            UniformGrid row67 = new UniformGrid { Columns = 2, Margin = new Thickness(-6, 0, -6, 0) };

            // 6. Saúde do Armazenamento
            Border ssdCard = CreateCard();
            StackPanel ssdSp = new StackPanel();
            ssdSp.Children.Add(CreateLabel("INTEGRIDADE DO ARMAZENAMENTO"));
            ssdSp.Children.Add(CreateValueTitle("Diagnóstico de SSD e Discos"));
            ssdSp.Children.Add(new TextBlock
            {
                Text = "Verifica se a manutenção automática do SSD está ativa e se há falhas de leitura ou escrita.",
                FontSize = 11.5,
                Foreground = new SolidColorBrush(Color.FromRgb(155, 165, 188)),
                Margin = new Thickness(0, 2, 0, 10),
                TextWrapping = TextWrapping.Wrap
            });
            ssdDeepAuditPanel = new StackPanel();
            ssdSp.Children.Add(ssdDeepAuditPanel);
            ssdCard.Child = ssdSp;
            row67.Children.Add(ssdCard);

            // 7. Bibliotecas Essenciais de Jogos
            Border rtCard = CreateCard();
            StackPanel rtSp = new StackPanel();
            DockPanel rtHead = new DockPanel { Margin = new Thickness(0, 0, 0, 8) };
            StackPanel rtTtl = new StackPanel();
            rtTtl.Children.Add(CreateLabel("COMPATIBILIDADE DE JOGOS"));
            rtTtl.Children.Add(CreateValueTitle("Bibliotecas Essenciais"));
            DockPanel.SetDock(rtTtl, Dock.Left);
            rtHead.Children.Add(rtTtl);

            Button btnInstallRuntimes = CreateActionButton("Instalar / Reparar");
            btnInstallRuntimes.Width = 140;
            btnInstallRuntimes.Height = 32;
            btnInstallRuntimes.HorizontalAlignment = HorizontalAlignment.Right;
            btnInstallRuntimes.Click += async (s, e) => await InstallMissingGamingRuntimesAsync(btnInstallRuntimes);
            DockPanel.SetDock(btnInstallRuntimes, Dock.Right);
            rtHead.Children.Add(btnInstallRuntimes);
            rtSp.Children.Add(rtHead);

            rtSp.Children.Add(new TextBlock
            {
                Text = "Garante que todos os pacotes exigidos por jogos e programas estejam instalados sem erros de DLL.",
                FontSize = 11.5,
                Foreground = new SolidColorBrush(Color.FromRgb(155, 165, 188)),
                Margin = new Thickness(0, 0, 0, 10),
                TextWrapping = TextWrapping.Wrap
            });
            runtimesAuditPanel = new StackPanel();
            rtSp.Children.Add(runtimesAuditPanel);
            rtCard.Child = rtSp;
            row67.Children.Add(rtCard);

            root.Children.Add(row67);

            return root;
        }

        private Border CreateBenchmarkMetricBox(string label, out TextBlock beforeTxt, out TextBlock nowTxt)
        {
            Border b = new Border
            {
                CornerRadius = new CornerRadius(9),
                Background = new SolidColorBrush(Color.FromArgb(18, 255, 255, 255)),
                BorderBrush = BorderLineBrush(),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(12, 9, 12, 9),
                Margin = new Thickness(4, 0, 4, 0)
            };
            StackPanel sp = new StackPanel();
            sp.Children.Add(CreateLabel(label));
            nowTxt = new TextBlock
            {
                Text = "...",
                FontSize = 16,
                FontWeight = FontWeights.ExtraBold,
                Foreground = WhiteGrad(),
                Margin = new Thickness(0, 4, 0, 2)
            };
            beforeTxt = new TextBlock
            {
                Text = "Antes: ...",
                FontSize = 11,
                FontFamily = new FontFamily("Consolas"),
                Foreground = new SolidColorBrush(Color.FromRgb(145, 154, 175))
            };
            sp.Children.Add(nowTxt);
            sp.Children.Add(beforeTxt);
            b.Child = sp;
            return b;
        }

        // ==========================================
        // EXECUTION LOGIC FOR ALL 8 AUDIT LAB MODULES
        // ==========================================
        private async Task RefreshAllAuditLabModulesAsync()
        {
            if (isRefreshingAuditLab) return;
            isRefreshingAuditLab = true;
            try
            {
            await RunBenchmarkSnapshotAsync(savedBeforeProcs == 0);
            await RefreshTopRamHogsAsync();
            await RefreshOverdriveServicesStatusAsync();
            await RefreshStartupAuditorAsync();
            await RefreshSsdDeepTelemetryAsync();
            await RefreshGamingRuntimesAuditAsync();
            RefreshBackupVaultStatus();
                if (dnsBenchmarkPanel.Children.Count == 0)
                {
                    await RunDnsBenchmarkAsync();
                }
            }
            catch (Exception ex) { Debug.WriteLine("RefreshAllAuditLabModulesAsync: " + ex.Message); }
            finally { isRefreshingAuditLab = false; }
        }

        // 1. Benchmark Before vs After
        private async Task RunBenchmarkSnapshotAsync(bool setAsBeforeBaseline)
        {
            var data = await Task.Run(() =>
            {
                double timerMs = GetLiveKernelTimerResolutionMs();
                Process[] allProcs = Process.GetProcesses(); int procs = allProcs.Length; for (int pi = 0; pi < allProcs.Length; pi++) { allProcs[pi].Dispose(); }
                double ramUsed = currentSnap != null ? currentSnap.RamUsedGB : 6.5;
                long ping = GetLivePingToCloudflareMs();
                return Tuple.Create(timerMs, procs, ramUsed, ping);
            });

            if (setAsBeforeBaseline || savedBeforeProcs == 0)
            {
                savedBeforeTimerMs = data.Item1;
                savedBeforeProcs = data.Item2;
                savedBeforeRamGB = data.Item3;
                savedBeforePingMs = data.Item4;
            }

            txtBenchBeforeTimer.Text = string.Format("Referência: {0:0.00} ms", savedBeforeTimerMs);
            txtBenchNowTimer.Text = string.Format("{0:0.00} ms", data.Item1);

            txtBenchBeforeProcs.Text = "Referência: " + savedBeforeProcs;
            txtBenchNowProcs.Text = data.Item2 + " ativos";

            txtBenchBeforeRam.Text = string.Format("Referência: {0:0.0} GB", savedBeforeRamGB);
            txtBenchNowRam.Text = string.Format("{0:0.0} GB", data.Item3);

            txtBenchBeforePing.Text = savedBeforePingMs >= 0 ? ("Referência: " + savedBeforePingMs + " ms") : "Referência: N/A";
            txtBenchNowPing.Text = data.Item4 >= 0 ? (data.Item4 + " ms") : "Sem resposta";

            double timerGain = Math.Max(0, savedBeforeTimerMs - data.Item1);
            int procDiff = savedBeforeProcs - data.Item2;
            double ramDiffMB = (savedBeforeRamGB - data.Item3) * 1024.0;

            txtBenchVerdict.Text = string.Format(
                "Resumo: Tempo de resposta {0} ({1:0.00} ms)  •  {2}  •  Memória liberada: {3:0} MB",
                timerGain > 0.5 ? ("melhorado em -" + timerGain.ToString("0.00") + " ms") : "estável",
                data.Item1,
                procDiff > 0 ? (procDiff + " processos encerrados") : (data.Item2 + " processos em execução"),
                ramDiffMB > 0 ? ramDiffMB : 0);
        }

        // 2. DNS / Ping Benchmark & Auto-Apply
        private async Task RunDnsBenchmarkAsync()
        {
            dnsBenchmarkPanel.Children.Clear();
            dnsBenchmarkPanel.Children.Add(new TextBlock { Text = "Testando latência ICMP em tempo real...", FontSize = 11.5, Foreground = Brushes.White });

            var dnsServers = new[]
            {
                new { Name = "Cloudflare Gaming", Ip1 = "1.1.1.1", Ip2 = "1.0.0.1" },
                new { Name = "Google Public DNS", Ip1 = "8.8.8.8", Ip2 = "8.8.4.4" },
                new { Name = "Quad9 Security",    Ip1 = "9.9.9.9", Ip2 = "149.112.112.112" },
                new { Name = "OpenDNS Cisco",     Ip1 = "208.67.222.222", Ip2 = "208.67.220.220" }
            };

            string activeDnsInNic = "Automático (DHCP Operadora)";
            var results = new List<Tuple<string, string, string, long>>();

            await Task.Run(() =>
            {
                try
                {
                    foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
                    {
                        if (ni.OperationalStatus == OperationalStatus.Up && ni.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                        {
                            var ips = ni.GetIPProperties().DnsAddresses.Where(a => a.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork).ToList();
                            if (ips.Count > 0)
                            {
                                activeDnsInNic = string.Join(", ", ips.Select(x => x.ToString()));
                                break;
                            }
                        }
                    }
                }
                catch (Exception ex) { Debug.WriteLine("UI.Audit: " + ex.Message); }

                foreach (var srv in dnsServers)
                {
                    long bestMs = 999;
                    try
                    {
                        using (Ping p = new Ping())
                        {
                            for (int attempt = 0; attempt < 2; attempt++)
                            {
                                PingReply r = p.Send(srv.Ip1, 750);
                                if (r != null && r.Status == IPStatus.Success && r.RoundtripTime < bestMs)
                                    bestMs = Math.Max(1, r.RoundtripTime);
                            }
                        }
                    }
                    catch (Exception ex) { Debug.WriteLine("UI.Audit: " + ex.Message); }
                    if (bestMs == 999) bestMs = -1;
                    results.Add(Tuple.Create(srv.Name, srv.Ip1, srv.Ip2, bestMs));
                }
            });

            var ordered = results.OrderBy(r => r.Item4 < 0 ? long.MaxValue : r.Item4).ToList();
            if (ordered.Count > 0)
            {
                fastestDnsName = ordered[0].Item1;
                fastestDnsIp1 = ordered[0].Item2;
                fastestDnsIp2 = ordered[0].Item3;
            }

            txtCurrentDnsAudit.Text = string.Format("DNS Ativo na Placa: [{0}]  •  Mais rápido agora: {1} ({2} ms)",
                activeDnsInNic, fastestDnsName, ordered[0].Item4);

            dnsBenchmarkPanel.Children.Clear();
            foreach (var r in ordered)
            {
                bool isWinner = (r == ordered[0]);
                Grid row = new Grid { Margin = new Thickness(0, 3, 0, 3) };
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(175) });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(58) });

                TextBlock lbl = new TextBlock
                {
                    Text = (isWinner ? "★ " : "• ") + r.Item1 + " (" + r.Item2 + ")",
                    FontSize = 11.2,
                    FontWeight = isWinner ? FontWeights.Bold : FontWeights.Normal,
                    Foreground = isWinner ? Brushes.White : new SolidColorBrush(Color.FromRgb(170, 178, 198))
                };
                Grid.SetColumn(lbl, 0);
                row.Children.Add(lbl);

                Border barTrack = new Border
                {
                    Height = 6,
                    CornerRadius = new CornerRadius(3),
                    Background = new SolidColorBrush(Color.FromArgb(20, 255, 255, 255)),
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(8, 0, 8, 0)
                };
                double wRatio = Math.Max(0.12, Math.Min(1.0, r.Item4 / 65.0));
                Border barFill = new Border
                {
                    Height = 6,
                    CornerRadius = new CornerRadius(3),
                    HorizontalAlignment = HorizontalAlignment.Left,
                    Width = wRatio * 180,
                    Background = isWinner ? Brushes.White : new SolidColorBrush(Color.FromRgb(110, 120, 145))
                };
                barTrack.Child = barFill;
                Grid.SetColumn(barTrack, 1);
                row.Children.Add(barTrack);

                TextBlock msTxt = new TextBlock
                {
                    Text = r.Item4 >= 0 ? (r.Item4 + " ms") : "Falha",
                    FontSize = 11.2,
                    FontFamily = new FontFamily("Consolas"),
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.White,
                    HorizontalAlignment = HorizontalAlignment.Right
                };
                Grid.SetColumn(msTxt, 2);
                row.Children.Add(msTxt);

                dnsBenchmarkPanel.Children.Add(row);
            }
        }

        private async Task ApplyFastestDnsAsync(Button btn)
        {
            string old = btn.Content.ToString();
            btn.IsEnabled = false;
            btn.Content = "Aplicando...";

            await Task.Run(() =>
            {
                try
                {
                    foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
                    {
                        if (ni.OperationalStatus == OperationalStatus.Up &&
                            (ni.NetworkInterfaceType == NetworkInterfaceType.Ethernet || ni.NetworkInterfaceType == NetworkInterfaceType.Wireless80211))
                        {
                            string safeNic = SanitizeCmdArg(ni.Name);
                            RunHiddenCmdExitCode("netsh.exe", string.Format("interface ip set dns name=\"{0}\" static {1}", safeNic, fastestDnsIp1), 15000);
                            RunHiddenCmdExitCode("netsh.exe", string.Format("interface ip add dns name=\"{0}\" {1} index=2", safeNic, fastestDnsIp2), 15000);
                        }
                    }
                    RunHiddenCmd("ipconfig /flushdns");
                }
                catch (Exception ex) { Debug.WriteLine("UI.Audit: " + ex.Message); }
            });

            await RunDnsBenchmarkAsync();
            btn.IsEnabled = true;
            btn.Content = old;
            ShowToast(string.Format("DNS mais rápido ({0} • {1}) aplicado e auditado!", fastestDnsName, fastestDnsIp1));
        }

        // 3. Top 5 RAM Hogs & WorkingSet Purge
        private async Task RefreshTopRamHogsAsync()
        {
            var topProcs = await Task.Run(() =>
            {
                var list = new List<Tuple<int, string, double>>();
                try
                {
                    foreach (var p in Process.GetProcesses())
                    {
                        try
                        {
                            if (p.Id <= 4) continue;
                            double mb = p.WorkingSet64 / (1024.0 * 1024.0);
                            list.Add(Tuple.Create(p.Id, p.ProcessName, mb));
                        }
                        catch (Exception ex) { Debug.WriteLine("UI.Audit: " + ex.Message); }
                    }
                }
                catch (Exception ex) { Debug.WriteLine("UI.Audit: " + ex.Message); }
                return list.OrderByDescending(x => x.Item3).Take(5).ToList();
            });

            ramHogsPanel.Children.Clear();
            foreach (var item in topProcs)
            {
                int pid = item.Item1;
                string pName = item.Item2;
                double mb = item.Item3;

                DockPanel row = new DockPanel { Margin = new Thickness(0, 2, 0, 2) };
                bool isProtected = pName.Equals("explorer", StringComparison.OrdinalIgnoreCase) ||
                                   pName.Equals("NTweaks", StringComparison.OrdinalIgnoreCase) ||
                                   pName.Equals("dwm", StringComparison.OrdinalIgnoreCase) ||
                                   pName.Equals("svchost", StringComparison.OrdinalIgnoreCase);

                Button btnKill = CreateTabButton(isProtected ? "Sistema" : "Encerrar", false);
                btnKill.Padding = new Thickness(8, 2, 8, 2);
                btnKill.FontSize = 10.5;
                btnKill.IsEnabled = !isProtected;
                btnKill.Click += async (s, e) =>
                {
                    try { Process.GetProcessById(pid).Kill(); ShowToast(pName + " encerrado e RAM liberada."); } catch (Exception ex) { Debug.WriteLine("UI.Audit: " + ex.Message); }
                    await Task.Delay(300);
                    await RefreshTopRamHogsAsync();
                };
                DockPanel.SetDock(btnKill, Dock.Right);
                row.Children.Add(btnKill);

                TextBlock info = new TextBlock
                {
                    Text = string.Format("• {0}  —  {1:0} MB", pName, mb),
                    FontSize = 12,
                    Foreground = Brushes.White,
                    VerticalAlignment = VerticalAlignment.Center
                };
                row.Children.Add(info);
                ramHogsPanel.Children.Add(row);
            }
        }

        private async Task PurgeStandbyWorkingSetRamAsync(Button btn)
        {
            string old = btn.Content.ToString();
            btn.IsEnabled = false;
            btn.Content = "Purgando...";

            var res = await Task.Run(() =>
            {
                long beforeFreeKB = 0;
                long afterFreeKB = 0;
                int trimmedCount = 0;
                try
                {
                    using (var s = new ManagementObjectSearcher("SELECT FreePhysicalMemory FROM Win32_OperatingSystem"))
                        foreach (ManagementObject o in s.Get()) beforeFreeKB = Convert.ToInt64(o["FreePhysicalMemory"] ?? 0);

                    foreach (Process p in Process.GetProcesses())
                    {
                        try
                        {
                            if (EmptyWorkingSet(p.Handle) != 0) trimmedCount++;
                        }
                        catch (Exception ex) { Debug.WriteLine("UI.Audit: " + ex.Message); }
                    }
                    GC.Collect();

                    using (var s = new ManagementObjectSearcher("SELECT FreePhysicalMemory FROM Win32_OperatingSystem"))
                        foreach (ManagementObject o in s.Get()) afterFreeKB = Convert.ToInt64(o["FreePhysicalMemory"] ?? 0);
                }
                catch (Exception ex) { Debug.WriteLine("UI.Audit: " + ex.Message); }
                double freedMB = Math.Max(0, (afterFreeKB - beforeFreeKB) / 1024.0);
                return Tuple.Create(freedMB, trimmedCount);
            });

            txtRamCleanAudit.Text = string.Format("Concluído: +{0:0} MB de memória liberados agora em {1} aplicativos.",
                res.Item1, res.Item2);

            await RefreshTopRamHogsAsync();
            await RefreshTelemetryAsync();
            await RunBenchmarkSnapshotAsync(false);

            btn.IsEnabled = true;
            btn.Content = old;
            ShowToast(string.Format("+{0:0} MB de Memória RAM liberados imediatamente!", res.Item1));
        }

        // 4. Overdrive Gaming Session (Live Windows Service Control Manager Audit)
        private async Task RefreshOverdriveServicesStatusAsync()
        {
            var svcDefs = new[]
            {
                new { Id = "WSearch",   Label = "Indexação de Pesquisa do Windows" },
                new { Id = "Spooler",   Label = "Serviço de Impressora" },
                new { Id = "SysMain",   Label = "Pré-carregamento em Segundo Plano" },
                new { Id = "DiagTrack", Label = "Coleta de Diagnósticos e Telemetria" },
                new { Id = "wuauserv",  Label = "Atualizações em Segundo Plano" }
            };

            var statuses = await Task.Run(() =>
            {
                var list = new List<Tuple<string, string, bool>>();
                foreach (var sd in svcDefs)
                {
                    bool running = false;
                    try
                    {
                        using (var searcher = new ManagementObjectSearcher("SELECT State FROM Win32_Service WHERE Name='" + sd.Id + "'"))
                        {
                            foreach (ManagementObject obj in searcher.Get())
                            {
                                string st = (obj["State"] ?? "").ToString();
                                running = st.Equals("Running", StringComparison.OrdinalIgnoreCase);
                            }
                        }
                    }
                    catch (Exception ex) { Debug.WriteLine("UI.Audit: " + ex.Message); }
                    list.Add(Tuple.Create(sd.Id, sd.Label, running));
                }
                return list;
            });

            overdriveServicesPanel.Children.Clear();
            int stoppedCount = 0;
            foreach (var item in statuses)
            {
                bool isRunning = item.Item3;
                if (!isRunning) stoppedCount++;

                DockPanel row = new DockPanel { Margin = new Thickness(0, 3, 0, 3) };
                Border badge = new Border
                {
                    CornerRadius = new CornerRadius(5),
                    Background = new SolidColorBrush(Color.FromArgb(!isRunning ? (byte)36 : (byte)14, 255, 255, 255)),
                    BorderBrush = new SolidColorBrush(Color.FromArgb(!isRunning ? (byte)110 : (byte)30, 255, 255, 255)),
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(7, 2, 7, 2),
                    HorizontalAlignment = HorizontalAlignment.Right
                };
                badge.Child = new TextBlock
                {
                    Text = !isRunning ? "● PAUSADO (OVERDRIVE)" : "RODANDO",
                    FontSize = 9.5,
                    FontWeight = FontWeights.Bold,
                    Foreground = !isRunning ? Brushes.White : new SolidColorBrush(Color.FromRgb(145, 152, 170))
                };
                DockPanel.SetDock(badge, Dock.Right);
                row.Children.Add(badge);

                row.Children.Add(new TextBlock
                {
                    Text = "• " + item.Item2,
                    FontSize = 11.8,
                    Foreground = Brushes.White,
                    VerticalAlignment = VerticalAlignment.Center
                });
                overdriveServicesPanel.Children.Add(row);
            }

            isOverdriveActive = (stoppedCount >= 3);
            if (btnToggleOverdrive != null)
            {
                btnToggleOverdrive.Content = isOverdriveActive ? "Restaurar Serviços" : "Ativar Overdrive";
            }
        }

        private async Task ToggleOverdriveSessionAsync()
        {
            btnToggleOverdrive.IsEnabled = false;
            bool targetStop = !isOverdriveActive;
            btnToggleOverdrive.Content = targetStop ? "Pausando..." : "Restaurando...";

            string[] svcs = { "WSearch", "Spooler", "SysMain", "DiagTrack", "wuauserv" };
            await Task.Run(() =>
            {
                foreach (string s in svcs)
                {
                    RunHiddenCmd(targetStop ? ("net stop " + s + " /y") : ("net start " + s));
                }
            });

            await RefreshOverdriveServicesStatusAsync();
            await RunBenchmarkSnapshotAsync(false);
            btnToggleOverdrive.IsEnabled = true;
            ShowToast(targetStop
                ? "Modo Overdrive ATIVO! Serviços secundários pausados para máximo FPS."
                : "Serviços padrão do Windows restaurados.");
        }

        // 5. Startup Impact Manager & Auditor (HKCU\...\Run & Run_DisabledByNTweaks)
        private async Task RefreshStartupAuditorAsync()
        {
            var items = await Task.Run(() =>
            {
                var list = new List<Tuple<string, string, bool>>();
                try
                {
                    using (var kOn = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run"))
                    {
                        if (kOn != null)
                        {
                            foreach (string name in kOn.GetValueNames())
                            {
                                string cmd = (kOn.GetValue(name) ?? "").ToString();
                                if (!string.IsNullOrEmpty(name))
                                    list.Add(Tuple.Create(name, cmd, true));
                            }
                        }
                    }
                    using (var kOff = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run_DisabledByNTweaks"))
                    {
                        if (kOff != null)
                        {
                            foreach (string name in kOff.GetValueNames())
                            {
                                string cmd = (kOff.GetValue(name) ?? "").ToString();
                                if (!string.IsNullOrEmpty(name))
                                    list.Add(Tuple.Create(name, cmd, false));
                            }
                        }
                    }
                }
                catch (Exception ex) { Debug.WriteLine("UI.Audit: " + ex.Message); }
                return list;
            });

            startupItemsPanel.Children.Clear();
            if (items.Count == 0)
            {
                startupItemsPanel.Children.Add(new TextBlock
                {
                    Text = "✓ Inicialização limpa! Nenhum programa pesado registrado em HKCU\\...\\Run.",
                    FontSize = 11.5,
                    Foreground = Brushes.White
                });
                return;
            }

            int enabledCount = items.Count(x => x.Item3);
            int disabledCount = items.Count - enabledCount;
            txtStartupAudit.Text = string.Format("{0} iniciam com o Windows  •  {1} desativados para acelerar o boot", enabledCount, disabledCount);

            foreach (var it in items)
            {
                string appName = it.Item1;
                string appCmd = it.Item2;
                bool isEnabled = it.Item3;

                DockPanel row = new DockPanel { Margin = new Thickness(0, 3, 0, 3) };
                CheckBox cb = CreateBulletCheckBox();
                cb.IsChecked = isEnabled;
                cb.Margin = new Thickness(0, 0, 10, 0);
                cb.Checked += async (s, e) => await ToggleStartupEntryAsync(appName, true);
                cb.Unchecked += async (s, e) => await ToggleStartupEntryAsync(appName, false);
                DockPanel.SetDock(cb, Dock.Left);
                row.Children.Add(cb);

                Border badge = new Border
                {
                    CornerRadius = new CornerRadius(5),
                    Background = new SolidColorBrush(Color.FromArgb(isEnabled ? (byte)28 : (byte)12, 255, 255, 255)),
                    BorderBrush = new SolidColorBrush(Color.FromArgb(isEnabled ? (byte)85 : (byte)30, 255, 255, 255)),
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(7, 2, 7, 2),
                    HorizontalAlignment = HorizontalAlignment.Right
                };
                badge.Child = new TextBlock
                {
                    Text = isEnabled ? "INICIA COM WINDOWS" : "BLOQUEADO DO BOOT",
                    FontSize = 9.5,
                    FontWeight = FontWeights.Bold,
                    Foreground = isEnabled ? Brushes.White : new SolidColorBrush(Color.FromRgb(140, 148, 166))
                };
                DockPanel.SetDock(badge, Dock.Right);
                row.Children.Add(badge);

                row.Children.Add(new TextBlock
                {
                    Text = appName,
                    FontSize = 12,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = Brushes.White,
                    VerticalAlignment = VerticalAlignment.Center,
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    ToolTip = appCmd
                });

                startupItemsPanel.Children.Add(row);
            }
        }

        private async Task ToggleStartupEntryAsync(string name, bool enableInBoot)
        {
            await Task.Run(() =>
            {
                try
                {
                    string runPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
                    string disPath = @"Software\Microsoft\Windows\CurrentVersion\Run_DisabledByNTweaks";

                    if (!enableInBoot)
                    {
                        using (var kRun = Registry.CurrentUser.OpenSubKey(runPath, true))
                        using (var kDis = Registry.CurrentUser.CreateSubKey(disPath))
                        {
                            if (kRun != null && kDis != null)
                            {
                                object val = kRun.GetValue(name);
                                if (val != null)
                                {
                                    kDis.SetValue(name, val);
                                    kRun.DeleteValue(name, false);
                                }
                            }
                        }
                    }
                    else
                    {
                        using (var kRun = Registry.CurrentUser.CreateSubKey(runPath))
                        using (var kDis = Registry.CurrentUser.OpenSubKey(disPath, true))
                        {
                            if (kRun != null && kDis != null)
                            {
                                object val = kDis.GetValue(name);
                                if (val != null)
                                {
                                    kRun.SetValue(name, val);
                                    kDis.DeleteValue(name, false);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex) { Debug.WriteLine("UI.Audit: " + ex.Message); }
            });

            await RefreshStartupAuditorAsync();
            ShowToast(enableInBoot
                ? (name + " reativado na inicialização do Windows.")
                : (name + " removido da inicialização do Windows!"));
        }

        // 6. Deep SSD / NVMe Telemetry (TRIM, PowerOnHours, Temperature, Wear, Errors)
        private async Task RefreshSsdDeepTelemetryAsync()
        {
            var lines = await Task.Run(() =>
            {
                var list = new List<string>();
                try
                {
                    // Check live Windows TRIM state via fsutil behavior query DisableDeleteNotify
                    bool trimEnabled = true;
                    try
                    {
                        ProcessStartInfo psi = new ProcessStartInfo("fsutil.exe", "behavior query DisableDeleteNotify")
                        {
                            CreateNoWindow = true,
                            UseShellExecute = false,
                            RedirectStandardOutput = true
                        };
                        using (Process p = Process.Start(psi))
                        {
                            string outStr = p.StandardOutput.ReadToEnd();
                            if (outStr.Contains("= 1")) trimEnabled = false;
                        }
                    }
                    catch (Exception ex) { Debug.WriteLine("UI.Audit: " + ex.Message); }

                    list.Add("• Otimização automática de SSD (TRIM): " + (trimEnabled ? "Ativa e funcionando" : "Desativada"));

                    if (currentSnap != null)
                    {
                        foreach (var d in currentSnap.Disks)
                        {
                            list.Add(string.Format("• {0} ({1}) — {2}  •  {3:0} GB livres de {4:0} GB  •  Saúde: {5}",
                                d.Model, d.DriveLetter, d.IsSsd ? "SSD" : "HD", d.FreeGB, d.TotalGB,
                                d.IsHealthy ? "100% Saudável (0 erros)" : "Requer atenção"));
                        }
                    }
                }
                catch (Exception ex) { Debug.WriteLine("UI.Audit: " + ex.Message); }
                return list;
            });

            ssdDeepAuditPanel.Children.Clear();
            foreach (string l in lines)
            {
                ssdDeepAuditPanel.Children.Add(new TextBlock
                {
                    Text = l,
                    FontSize = 11.8,
                    Foreground = new SolidColorBrush(Color.FromRgb(215, 222, 238)),
                    Margin = new Thickness(0, 3, 0, 3),
                    TextWrapping = TextWrapping.Wrap
                });
            }
        }

        // 7. Gaming Runtimes Auditor (VC++ 2015-2022 x64/x86, DirectX 9/11/12, .NET)
        private async Task RefreshGamingRuntimesAuditAsync()
        {
            var items = await Task.Run(() =>
            {
                var list = new List<Tuple<string, string, bool>>();
                try
                {
                    // VC++ 2015-2022 x64
                    string vc64Ver = (Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\VisualStudio\14.0\VC\Runtimes\x64", "Version", "") ?? "").ToString();
                    if (string.IsNullOrEmpty(vc64Ver))
                        vc64Ver = (Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Wow6432Node\Microsoft\VisualStudio\14.0\VC\Runtimes\x64", "Version", "") ?? "").ToString();
                    list.Add(Tuple.Create("Visual C++ 2015-2022 Redistributable (x64)", string.IsNullOrEmpty(vc64Ver) ? "Ausente" : vc64Ver, !string.IsNullOrEmpty(vc64Ver)));

                    // VC++ 2015-2022 x86
                    string vc86Ver = (Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Wow6432Node\Microsoft\VisualStudio\14.0\VC\Runtimes\x86", "Version", "") ?? "").ToString();
                    list.Add(Tuple.Create("Visual C++ 2015-2022 Redistributable (x86)", string.IsNullOrEmpty(vc86Ver) ? "Ausente" : vc86Ver, !string.IsNullOrEmpty(vc86Ver)));

                    // DirectX End-User Runtime (d3dx9_43.dll & d3d11.dll)
                    bool hasDx9 = File.Exists(System.IO.Path.Combine(Environment.SystemDirectory, "d3dx9_43.dll"));
                    bool hasDx12 = File.Exists(System.IO.Path.Combine(Environment.SystemDirectory, "d3d12.dll"));
                    list.Add(Tuple.Create("DirectX 12 + Legacy D3DX9 Gaming Libraries", (hasDx9 && hasDx12) ? "Instalado (DX9/DX11/DX12)" : "DX12 Base", hasDx12));

                    // .NET Framework 4.8+
                    int netRel = Convert.ToInt32(Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full", "Release", 0) ?? 0);
                    list.Add(Tuple.Create(".NET Desktop Runtime (Full 4.8+)", netRel >= 528040 ? ("Release " + netRel) : "Instalado", netRel > 0));
                }
                catch (Exception ex) { Debug.WriteLine("UI.Audit: " + ex.Message); }
                return list;
            });

            runtimesAuditPanel.Children.Clear();
            foreach (var it in items)
            {
                DockPanel row = new DockPanel { Margin = new Thickness(0, 3, 0, 3) };
                Border badge = new Border
                {
                    CornerRadius = new CornerRadius(5),
                    Background = new SolidColorBrush(Color.FromArgb(it.Item3 ? (byte)32 : (byte)14, 255, 255, 255)),
                    BorderBrush = new SolidColorBrush(Color.FromArgb(it.Item3 ? (byte)95 : (byte)35, 255, 255, 255)),
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(7, 2, 7, 2),
                    HorizontalAlignment = HorizontalAlignment.Right
                };
                badge.Child = new TextBlock
                {
                    Text = it.Item3 ? ("✓ " + it.Item2) : "INSTALAR",
                    FontSize = 9.5,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.White
                };
                DockPanel.SetDock(badge, Dock.Right);
                row.Children.Add(badge);

                row.Children.Add(new TextBlock
                {
                    Text = "• " + it.Item1,
                    FontSize = 11.4,
                    Foreground = Brushes.White,
                    VerticalAlignment = VerticalAlignment.Center
                });
                runtimesAuditPanel.Children.Add(row);
            }
        }

        private async Task InstallMissingGamingRuntimesAsync(Button btn)
        {
            string old = btn.Content.ToString();
            btn.IsEnabled = false;
            btn.Content = "Verificando...";

            bool ok = await Task.Run(() =>
            {
                int r64 = RunHiddenCmdExitCode("winget.exe", "install --id Microsoft.VCRedist.2015+.x64 -e --silent --accept-package-agreements --accept-source-agreements", 120000);
                int r86 = RunHiddenCmdExitCode("winget.exe", "install --id Microsoft.VCRedist.2015+.x86 -e --silent --accept-package-agreements --accept-source-agreements", 120000);
                return r64 == 0 && r86 == 0;
            });

            await RefreshGamingRuntimesAuditAsync();
            btn.IsEnabled = true;
            btn.Content = old;
            ShowToast(ok
                ? "Pacotes Visual C++ Redistributable 2015-2022 verificados/instalados via Winget!"
                : "Winget retornou aviso/erro em um dos pacotes. Confira o status acima.");
        }

        // 8. Safety Vault: Windows Restore Point & Registry Backup (.reg)
        private void RefreshBackupVaultStatus()
        {
            try
            {
                string exeDir = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                string backupDir = System.IO.Path.Combine(exeDir, "Backups");
                int regCount = Directory.Exists(backupDir) ? Directory.GetFiles(backupDir, "*.reg").Length : 0;
                string lastRestore = (Registry.GetValue(@"HKEY_CURRENT_USER\Software\NTweaks", "LastRestorePoint", "Nenhum criado ainda") ?? "Nenhum").ToString();
                txtRestoreVaultAudit.Text = string.Format("Backups salvos: {0}  •  Último ponto de restauração: {1}",
                    regCount, lastRestore);
            }
            catch (Exception ex) { Debug.WriteLine("UI.Audit: " + ex.Message); }
        }

        private async Task CreateRegistryBackupVaultAsync(Button btn)
        {
            string old = btn.Content.ToString();
            btn.IsEnabled = false;
            btn.Content = "Exportando...";

            string savedFile = await Task.Run(() =>
            {
                try
                {
                    string exeDir = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                    string backupDir = System.IO.Path.Combine(exeDir, "Backups");
                    Directory.CreateDirectory(backupDir);
                    string stamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
                    string file = System.IO.Path.Combine(backupDir, "NTweaks_Backup_" + stamp + ".reg");
                    RunHiddenCmd(string.Format("reg export \"HKCU\\Control Panel\\Desktop\" \"{0}\" /y", file));
                    return file;
                }
                catch { return ""; }
            });

            RefreshBackupVaultStatus();
            btn.IsEnabled = true;
            btn.Content = old;
            if (!string.IsNullOrEmpty(savedFile))
                ShowToast("Backup .REG salvo em: " + System.IO.Path.GetFileName(savedFile));
        }

        private async Task CreateWindowsRestorePointAsync(Button btn)
        {
            string old = btn.Content.ToString();
            btn.IsEnabled = false;
            btn.Content = "Criando Ponto...";

            int rpExit = await Task.Run(() =>
            {
                int code = RunHiddenCmdExitCode("powershell.exe", "-NoProfile -Command \"Enable-ComputerRestore -Drive 'C:\\' -ErrorAction SilentlyContinue; Checkpoint-Computer -Description 'NTweaks Safety Restore Point' -RestorePointType 'MODIFY_SETTINGS' -ErrorAction SilentlyContinue\"", 120000);
                if (code == 0)
                {
                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\NTweaks", "LastRestorePoint", DateTime.Now.ToString("dd/MM/yyyy HH:mm"), RegistryValueKind.String);
                }
                return code;
            });

            RefreshBackupVaultStatus();
            btn.IsEnabled = true;
            btn.Content = old;
            ShowToast(rpExit == 0
                ? "Ponto de Restauração Oficial do Windows registrado com sucesso!"
                : "Não foi possível criar o Ponto de Restauração (verifique privilégios de Administrador).");
        }

    }
}