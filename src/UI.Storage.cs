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

namespace LunarHubApp
{
    public partial class LunarWindow
    {
        private bool storageTabLoadedOnce = false;
        private bool isScanningStorage = false;
        private FullStorageAnalysisReport cachedStorageReport;
        private string selectedStorageDrive = "";

        private TextBlock txtStorageTotalReclaimable;
        private TextBlock txtStorageSubtitle;
        private Button btnScanStorage;
        private Button btnCleanStorage;
        private WrapPanel storagePartitionPillsPanel;
        private TextBlock txtStorageSelectedDriveTitle;
        private UniformGrid storageDrivesGrid;
        private StackPanel storageCategoriesStack;
        private TextBlock txtStorageCatMeta;
        private StackPanel storageProgramsStack;
        private TextBlock txtStorageProgMeta;
        private StackPanel storageLargeFilesStack;
        private TextBlock txtStorageLargeMeta;

        private Panel BuildStorageAnalyzerTab()
        {
            StackPanel root = new StackPanel();

            // 1. Hero Action Bento Card
            Border hero = CreateCard();
            hero.Margin = new Thickness(0, 0, 0, 10);
            DockPanel hDock = new DockPanel();

            StackPanel hBtns = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            btnScanStorage = CreateSecondaryButton("Analisar Partição");
            btnScanStorage.Height = 36;
            btnScanStorage.Margin = new Thickness(0, 0, 8, 0);
            btnScanStorage.Click += async (s, e) => await RefreshStorageAnalysisAsync(true);

            btnCleanStorage = CreateActionButton("Limpar Selecionados");
            btnCleanStorage.Width = 178;
            btnCleanStorage.Height = 36;
            btnCleanStorage.IsEnabled = false;
            btnCleanStorage.Click += async (s, e) => await ExecuteSelectedStorageCleanupAsync();

            hBtns.Children.Add(btnScanStorage);
            hBtns.Children.Add(btnCleanStorage);
            DockPanel.SetDock(hBtns, Dock.Right);
            hDock.Children.Add(hBtns);

            StackPanel hInfo = new StackPanel { Margin = new Thickness(0, 0, 14, 0) };
            hInfo.Children.Add(CreateLabel("ANALISADOR DE ARMAZENAMENTO POR PARTIÇÃO"));
            txtStorageTotalReclaimable = CreateValueTitle("Selecione uma partição abaixo para analisar...");
            txtStorageTotalReclaimable.FontSize = 18;
            hInfo.Children.Add(txtStorageTotalReclaimable);
            txtStorageSubtitle = new TextBlock
            {
                Text = "Escolha a partição (C:, D:, etc.) para verificar caches seguros, programas grandes e arquivos >= 100 MB separadamente.",
                FontSize = 11.5,
                Foreground = BrTextSecondary(),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 2, 0, 0)
            };
            hInfo.Children.Add(txtStorageSubtitle);
            hDock.Children.Add(hInfo);
            hero.Child = hDock;
            root.Children.Add(hero);

            // 1B. Partition Selector Pills (Click to pick C:\, D:\, etc.)
            Border selectorCard = CreateCard();
            selectorCard.Margin = new Thickness(0, 0, 0, 8);
            selectorCard.Padding = new Thickness(14, 12, 14, 6);
            StackPanel selSp = new StackPanel();
            DockPanel selHead = new DockPanel { Margin = new Thickness(0, 0, 0, 8) };
            txtStorageSelectedDriveTitle = new TextBlock
            {
                Text = "Partição ativa: --",
                FontSize = 11,
                FontFamily = FontMono,
                Foreground = BrAzure(),
                VerticalAlignment = VerticalAlignment.Center
            };
            DockPanel.SetDock(txtStorageSelectedDriveTitle, Dock.Right);
            selHead.Children.Add(txtStorageSelectedDriveTitle);
            selHead.Children.Add(CreateLabel("ESCOLHA A PARTIÇÃO PARA ANALISAR"));
            selSp.Children.Add(selHead);

            storagePartitionPillsPanel = new WrapPanel { Orientation = Orientation.Horizontal };
            selSp.Children.Add(storagePartitionPillsPanel);
            selectorCard.Child = selSp;
            root.Children.Add(selectorCard);

            // 2. Drives Overview Grid
            storageDrivesGrid = new UniformGrid { Columns = 2, Margin = new Thickness(-6, 0, -6, 6) };
            root.Children.Add(storageDrivesGrid);

            // 3. Safe Cleanup Categories Bento Card
            Border catCard = CreateCard();
            catCard.Margin = new Thickness(0, 4, 0, 10);
            StackPanel catSp = new StackPanel();
            DockPanel catHead = new DockPanel { Margin = new Thickness(0, 0, 0, 10) };
            txtStorageCatMeta = new TextBlock { Text = "--", FontSize = 11, FontFamily = FontMono, Foreground = BrTextFaint(), VerticalAlignment = VerticalAlignment.Center };
            DockPanel.SetDock(txtStorageCatMeta, Dock.Right);
            catHead.Children.Add(txtStorageCatMeta);
            StackPanel catTitles = new StackPanel();
            catTitles.Children.Add(CreateLabel("LIMPEZA SEGURA RECOMENDADA"));
            catTitles.Children.Add(CreateValueTitle("O que pode ser removido com segurança agora"));
            catHead.Children.Add(catTitles);
            catSp.Children.Add(catHead);

            Border catWell = CreateInnerWell(12);
            storageCategoriesStack = new StackPanel();
            catWell.Child = storageCategoriesStack;
            catSp.Children.Add(catWell);
            catCard.Child = catSp;
            root.Children.Add(catCard);

            // 4. Largest Installed Programs (Safe Uninstaller)
            Border progCard = CreateCard();
            progCard.Margin = new Thickness(0, 0, 0, 10);
            StackPanel progSp = new StackPanel();
            DockPanel progHead = new DockPanel { Margin = new Thickness(0, 0, 0, 10) };
            txtStorageProgMeta = new TextBlock { Text = "--", FontSize = 11, FontFamily = FontMono, Foreground = BrTextFaint(), VerticalAlignment = VerticalAlignment.Center };
            DockPanel.SetDock(txtStorageProgMeta, Dock.Right);
            progHead.Children.Add(txtStorageProgMeta);
            StackPanel progTitles = new StackPanel();
            progTitles.Children.Add(CreateLabel("DESINSTALAÇÃO SEGURA · MAIORES PROGRAMAS"));
            progTitles.Children.Add(CreateValueTitle("Programas e Jogos que mais ocupam espaço (Drivers protegidos)"));
            progHead.Children.Add(progTitles);
            progSp.Children.Add(progHead);

            Border progWell = CreateInnerWell(12);
            storageProgramsStack = new StackPanel();
            progWell.Child = storageProgramsStack;
            progSp.Children.Add(progWell);
            progCard.Child = progSp;
            root.Children.Add(progCard);

            // 5. Large Files (>= 100 MB) in User Folders
            Border largeCard = CreateCard();
            largeCard.Margin = new Thickness(0, 0, 0, 6);
            StackPanel largeSp = new StackPanel();
            DockPanel largeHead = new DockPanel { Margin = new Thickness(0, 0, 0, 10) };
            txtStorageLargeMeta = new TextBlock { Text = "--", FontSize = 11, FontFamily = FontMono, Foreground = BrTextFaint(), VerticalAlignment = VerticalAlignment.Center };
            DockPanel.SetDock(txtStorageLargeMeta, Dock.Right);
            largeHead.Children.Add(txtStorageLargeMeta);
            StackPanel largeTitles = new StackPanel();
            largeTitles.Children.Add(CreateLabel("ARQUIVOS GRANDES (>= 100 MB) EM DOWNLOADS / VÍDEOS / DOCUMENTOS"));
            largeTitles.Children.Add(CreateValueTitle("Revise e abra a pasta no Explorer antes de apagar"));
            largeHead.Children.Add(largeTitles);
            largeSp.Children.Add(largeHead);

            Border largeWell = CreateInnerWell(12);
            storageLargeFilesStack = new StackPanel();
            largeWell.Child = storageLargeFilesStack;
            largeSp.Children.Add(largeWell);
            largeCard.Child = largeSp;
            root.Children.Add(largeCard);

            return root;
        }

        private async Task RefreshStorageAnalysisAsync(bool showToastNotice)
        {
            if (isScanningStorage) return;
            isScanningStorage = true;
            if (btnScanStorage != null) { btnScanStorage.IsEnabled = false; btnScanStorage.Content = "Analisando..."; }
            if (btnCleanStorage != null) btnCleanStorage.IsEnabled = false;
            if (txtStorageTotalReclaimable != null) txtStorageTotalReclaimable.Text = "Verificando discos, caches e programas...";

            try
            {
                FullStorageAnalysisReport rep = await RunFullStorageAnalysisAsync(selectedStorageDrive);
                cachedStorageReport = rep;
                selectedStorageDrive = rep.SelectedDriveRoot;
                storageTabLoadedOnce = true;

                if (txtBadgeStorage != null)
                {
                    double gb = rep.TotalSafeReclaimableBytes / 1073741824.0;
                    txtBadgeStorage.Text = gb >= 1.0 ? (gb.ToString("0.0") + "G") : ((rep.TotalSafeReclaimableBytes / 1048576.0).ToString("0") + "M");
                }

                if (txtStorageSelectedDriveTitle != null && !string.IsNullOrEmpty(selectedStorageDrive))
                {
                    txtStorageSelectedDriveTitle.Text = "Analisando: " + selectedStorageDrive.TrimEnd('\\');
                }

                RenderStoragePartitionPills(rep.Drives);
                RenderStorageDrives(rep.Drives);
                RenderStorageCategories(rep.Categories);
                RenderStoragePrograms(rep.Programs);
                RenderStorageLargeFiles(rep.LargeFiles);
                UpdateSelectedCleanupHeader();

                if (showToastNotice)
                {
                    ShowToast(string.Format("Partição {0} analisada: {1} seguros para liberar!",
                        selectedStorageDrive.TrimEnd('\\'), FormatBytesReadable(rep.TotalSafeReclaimableBytes)));
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("RefreshStorageAnalysisAsync: " + ex.Message);
            }
            finally
            {
                isScanningStorage = false;
                if (btnScanStorage != null) { btnScanStorage.IsEnabled = true; btnScanStorage.Content = "Analisar Partição"; }
            }
        }

        private void RenderStoragePartitionPills(List<DriveSpaceSummary> drives)
        {
            if (storagePartitionPillsPanel == null) return;
            storagePartitionPillsPanel.Children.Clear();

            foreach (DriveSpaceSummary d in drives)
            {
                string driveRoot = NormalizeDriveRoot(d.Name);
                bool isSel = string.Equals(driveRoot, selectedStorageDrive, StringComparison.OrdinalIgnoreCase);
                SolidColorBrush statusCol = d.UsedPct >= 90 ? BrCritical() : (d.UsedPct >= 75 ? BrWarning() : BrOptimal());

                Border pill = new Border
                {
                    CornerRadius = new CornerRadius(10),
                    Background = isSel ? BrNavActiveBg() : BrSurfaceWell(),
                    BorderBrush = isSel ? BrAzure() : BorderLineBrush(),
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(12, 7, 12, 7),
                    Margin = new Thickness(0, 0, 8, 8),
                    Cursor = Cursors.Hand
                };

                pill.MouseLeftButtonUp += async (s, e) =>
                {
                    if (isScanningStorage) return;
                    selectedStorageDrive = driveRoot;
                    await RefreshStorageAnalysisAsync(false);
                };
                pill.MouseEnter += (s, e) => { if (!isSel) pill.BorderBrush = BrAzureBorder(); };
                pill.MouseLeave += (s, e) => { if (!isSel) pill.BorderBrush = BorderLineBrush(); };

                StackPanel row = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
                row.Children.Add(new Ellipse { Width = 7, Height = 7, Fill = statusCol, Margin = new Thickness(0, 0, 8, 0), VerticalAlignment = VerticalAlignment.Center });
                row.Children.Add(new TextBlock
                {
                    Text = string.Format("{0} ({1}) · {2:0.0} GB livres ({3}% usado)", d.Name, d.Label, d.FreeGB, d.UsedPct),
                    FontSize = 11.5,
                    FontFamily = FontMono,
                    FontWeight = isSel ? FontWeights.Bold : FontWeights.Normal,
                    Foreground = isSel ? BrAzure() : BrTextPrimary()
                });
                pill.Child = row;
                storagePartitionPillsPanel.Children.Add(pill);
            }
        }

        private void UpdateSelectedCleanupHeader()
        {
            if (cachedStorageReport == null) return;
            long selectedBytes = cachedStorageReport.Categories.Where(c => c.Selected).Sum(c => c.SizeBytes);
            int selectedCount = cachedStorageReport.Categories.Count(c => c.Selected && c.SizeBytes > 0);
            string drvLabel = string.IsNullOrEmpty(selectedStorageDrive) ? "Partição" : selectedStorageDrive.TrimEnd('\\');
            txtStorageTotalReclaimable.Text = string.Format("Partição {0} · {1} recuperáveis com segurança",
                drvLabel, FormatBytesReadable(cachedStorageReport.TotalSafeReclaimableBytes));
            txtStorageSubtitle.Text = string.Format("Selecionado na partição {0}: {1} em {2} categoria(s). Nenhum arquivo pessoal ou driver será removido.",
                drvLabel, FormatBytesReadable(selectedBytes), selectedCount);
            btnCleanStorage.IsEnabled = (selectedBytes > 0);
            btnCleanStorage.Content = selectedBytes > 0 ? ("Limpar " + FormatBytesReadable(selectedBytes)) : "Nada selecionado";
        }

        private void RenderStorageDrives(List<DriveSpaceSummary> drives)
        {
            storageDrivesGrid.Children.Clear();
            storageDrivesGrid.Columns = Math.Max(1, Math.Min(3, drives.Count));
            foreach (DriveSpaceSummary d in drives)
            {
                string driveRoot = NormalizeDriveRoot(d.Name);
                bool isSel = string.Equals(driveRoot, selectedStorageDrive, StringComparison.OrdinalIgnoreCase);
                SolidColorBrush col = d.UsedPct >= 90 ? BrCritical() : (d.UsedPct >= 75 ? BrWarning() : BrOptimal());
                Border c = CreateCard();
                if (isSel) c.BorderBrush = BrAzure();
                c.Cursor = Cursors.Hand;
                c.MouseLeftButtonUp += async (s, e) =>
                {
                    if (isScanningStorage || isSel) return;
                    selectedStorageDrive = driveRoot;
                    await RefreshStorageAnalysisAsync(false);
                };
                StackPanel sp = new StackPanel();
                DockPanel head = new DockPanel();
                TextBlock pct = new TextBlock { Text = d.UsedPct + "%", FontSize = 14, FontFamily = FontMono, FontWeight = FontWeights.Bold, Foreground = col };
                DockPanel.SetDock(pct, Dock.Right);
                head.Children.Add(pct);
                head.Children.Add(new TextBlock
                {
                    Text = d.Name + "  " + d.Label + " (" + d.FileSystem + ")" + (isSel ? "  [ATIVA]" : ""),
                    FontSize = 12.5,
                    FontWeight = FontWeights.Bold,
                    Foreground = isSel ? BrAzure() : BrTextPrimary()
                });
                sp.Children.Add(head);

                sp.Children.Add(new TextBlock
                {
                    Text = string.Format("{0:0.0} GB livres de {1:0.0} GB ({2:0.0} GB usados)", d.FreeGB, d.TotalGB, d.UsedGB),
                    FontSize = 11,
                    FontFamily = FontMono,
                    Foreground = BrTextSecondary(),
                    Margin = new Thickness(0, 4, 0, 8)
                });

                Border track = new Border { Height = 6, CornerRadius = new CornerRadius(3), Background = BrSurfaceWell() };
                Border fill = new Border { Height = 6, CornerRadius = new CornerRadius(3), HorizontalAlignment = HorizontalAlignment.Left, Background = col, Width = Math.Max(8, (d.UsedPct / 100.0) * 260.0) };
                track.Child = fill;
                sp.Children.Add(track);

                c.Child = sp;
                storageDrivesGrid.Children.Add(c);
            }
        }

        private void RenderStorageCategories(List<StorageCleanCategory> cats)
        {
            storageCategoriesStack.Children.Clear();
            txtStorageCatMeta.Text = cats.Count + " categorias analisadas";

            foreach (StorageCleanCategory cat in cats)
            {
                StorageCleanCategory item = cat;
                bool isSafe = item.SafetyTag == "SEGURO";
                SolidColorBrush tagCol = isSafe ? BrOptimal() : BrWarning();
                SolidColorBrush tagBg = isSafe ? BrOptimalTrack() : BrWarningTrack();

                Border row = new Border
                {
                    BorderBrush = BorderLineBrush(),
                    BorderThickness = new Thickness(0, 0, 0, 1),
                    Padding = new Thickness(6, 8, 6, 8)
                };

                DockPanel dp = new DockPanel();

                StackPanel right = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
                right.Children.Add(new TextBlock
                {
                    Text = FormatBytesReadable(item.SizeBytes),
                    FontSize = 12,
                    FontFamily = FontMono,
                    FontWeight = FontWeights.Bold,
                    Foreground = item.SizeBytes > 0 ? BrTextPrimary() : BrTextFaint(),
                    VerticalAlignment = VerticalAlignment.Center
                });
                right.Children.Add(new TextBlock
                {
                    Text = " (" + item.FileCount + ")",
                    FontSize = 10.5,
                    FontFamily = FontMono,
                    Foreground = BrTextFaint(),
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(2, 0, 6, 0)
                });
                right.Children.Add(CreateGenericHelpPopupButton(item.Title, item.Description, item.WhySafe, "É SEGURO APAGAR?", tagCol));
                DockPanel.SetDock(right, Dock.Right);
                dp.Children.Add(right);

                CheckBox cb = new CheckBox
                {
                    IsChecked = item.Selected,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, 0, 10, 0),
                    Cursor = Cursors.Hand
                };
                cb.Checked += (s, e) => { item.Selected = true; UpdateSelectedCleanupHeader(); };
                cb.Unchecked += (s, e) => { item.Selected = false; UpdateSelectedCleanupHeader(); };
                DockPanel.SetDock(cb, Dock.Left);
                dp.Children.Add(cb);

                StackPanel mid = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                StackPanel topLine = new StackPanel { Orientation = Orientation.Horizontal };
                Border pill = new Border { CornerRadius = new CornerRadius(4), Background = tagBg, Padding = new Thickness(6, 1, 6, 1), Margin = new Thickness(0, 0, 8, 0) };
                pill.Child = new TextBlock { Text = item.SafetyTag, FontSize = 9.5, FontFamily = FontMono, FontWeight = FontWeights.Bold, Foreground = tagCol };
                topLine.Children.Add(pill);
                topLine.Children.Add(new TextBlock { Text = item.Title, FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = BrTextPrimary() });
                mid.Children.Add(topLine);
                mid.Children.Add(new TextBlock { Text = item.Description, FontSize = 11, Foreground = BrTextSecondary(), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 2, 0, 0) });
                dp.Children.Add(mid);

                row.Child = dp;
                storageCategoriesStack.Children.Add(row);
            }
        }

        private void RenderStoragePrograms(List<InstalledProgramItem> progs)
        {
            storageProgramsStack.Children.Clear();
            txtStorageProgMeta.Text = progs.Count + " programas listados (ordenados por tamanho)";

            if (progs.Count == 0)
            {
                storageProgramsStack.Children.Add(new TextBlock { Text = "Nenhum programa grande (> 20 MB) encontrado no registro.", FontSize = 11.8, Foreground = BrTextSecondary() });
                return;
            }

            foreach (InstalledProgramItem prog in progs)
            {
                InstalledProgramItem item = prog;
                DockPanel row = new DockPanel { Margin = new Thickness(0, 4, 0, 4) };

                StackPanel right = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
                string szTxt = item.SizeMB >= 1024.0 ? string.Format("{0:0.00} GB", item.SizeMB / 1024.0) : string.Format("{0:0} MB", item.SizeMB);
                right.Children.Add(new TextBlock { Text = szTxt, FontSize = 11.5, FontFamily = FontMono, FontWeight = FontWeights.Bold, Foreground = BrAzure(), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) });

                Button btnUninst = CreateSecondaryButton("Desinstalar");
                btnUninst.Height = 27;
                btnUninst.FontSize = 10.8;
                btnUninst.Click += (s, e) =>
                {
                    bool ok = LaunchOfficialProgramUninstaller(item.UninstallCommand);
                    ShowToast(ok ? ("Desinstalador oficial de '" + item.Name + "' aberto.") : "Não foi possível abrir o desinstalador deste programa.");
                };
                right.Children.Add(btnUninst);
                DockPanel.SetDock(right, Dock.Right);
                row.Children.Add(right);

                StackPanel left = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
                left.Children.Add(new TextBlock { Text = item.Name, FontSize = 12, FontWeight = FontWeights.SemiBold, Foreground = BrTextPrimary(), TextTrimming = TextTrimming.CharacterEllipsis });
                left.Children.Add(new TextBlock { Text = item.Publisher, FontSize = 10.8, Foreground = BrTextFaint() });
                row.Children.Add(left);

                storageProgramsStack.Children.Add(row);
            }
        }

        private void RenderStorageLargeFiles(List<LargeUserFileItem> files)
        {
            storageLargeFilesStack.Children.Clear();
            txtStorageLargeMeta.Text = files.Count + " arquivo(s) >= 100 MB";

            if (files.Count == 0)
            {
                storageLargeFilesStack.Children.Add(new TextBlock { Text = "Nenhum arquivo acima de 100 MB encontrado em Downloads, Vídeos, Área de Trabalho ou Documentos.", FontSize = 11.8, Foreground = BrTextSecondary(), TextWrapping = TextWrapping.Wrap });
                return;
            }

            foreach (LargeUserFileItem file in files)
            {
                LargeUserFileItem item = file;
                DockPanel row = new DockPanel { Margin = new Thickness(0, 4, 0, 4) };

                StackPanel right = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
                string szTxt = item.SizeMB >= 1024.0 ? string.Format("{0:0.00} GB", item.SizeMB / 1024.0) : string.Format("{0:0} MB", item.SizeMB);
                right.Children.Add(new TextBlock { Text = szTxt, FontSize = 11.5, FontFamily = FontMono, FontWeight = FontWeights.Bold, Foreground = BrWarning(), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) });

                Button btnOpen = CreateSecondaryButton("Abrir Pasta");
                btnOpen.Height = 27;
                btnOpen.FontSize = 10.8;
                btnOpen.Click += (s, e) =>
                {
                    try { Process.Start("explorer.exe", "/select,\"" + item.FullPath + "\""); }
                    catch (Exception ex) { Debug.WriteLine("OpenLargeFileFolder: " + ex.Message); }
                };
                right.Children.Add(btnOpen);
                DockPanel.SetDock(right, Dock.Right);
                row.Children.Add(right);

                StackPanel left = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 10, 0) };
                left.Children.Add(new TextBlock { Text = "[" + item.FolderTag + "] " + item.FileName, FontSize = 11.8, FontWeight = FontWeights.SemiBold, Foreground = BrTextPrimary(), TextTrimming = TextTrimming.CharacterEllipsis });
                left.Children.Add(new TextBlock { Text = item.FullPath, FontSize = 10.2, FontFamily = FontMono, Foreground = BrTextFaint(), TextTrimming = TextTrimming.CharacterEllipsis });
                row.Children.Add(left);

                storageLargeFilesStack.Children.Add(row);
            }
        }

        private async Task ExecuteSelectedStorageCleanupAsync()
        {
            if (cachedStorageReport == null) return;
            btnCleanStorage.IsEnabled = false;
            btnCleanStorage.Content = "Limpando...";

            Tuple<long, int> res = await CleanSelectedStorageCategoriesAsync(cachedStorageReport.Categories);
            ShowToast(string.Format("Limpeza segura concluída: {0} liberados ({1} arquivo(s) removidos)!",
                FormatBytesReadable(res.Item1), res.Item2));

            await RefreshStorageAnalysisAsync(false);
        }
    }
}
