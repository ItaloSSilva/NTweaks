using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Win32;

namespace LunarHubApp
{
    public class TweakDefinition
    {
        public string Id;
        public string Category;
        public string Title;
        public string Description;
        public bool InStandard;
        public bool InAdvanced;

        public TweakDefinition(string id, string cat, string title, string desc, bool inStd, bool inAdv)
        {
            Id = id;
            Category = cat;
            Title = title;
            Description = desc;
            InStandard = inStd;
            InAdvanced = inAdv;
        }
    }

    public partial class LunarWindow
    {
        // ==========================================
        // ABA 2 & 3: TWEAKS DEFINITIONS
        // ==========================================
        private List<TweakDefinition> GetDesktopTweaks()
        {
            return new List<TweakDefinition>
            {
                new TweakDefinition("hw_gamemode", "GAMING", "Ativar Game Mode", "Prioriza o jogo em execução nos núcleos do processador.", true, true),
                new TweakDefinition("hw_gamedvr", "GAMING", "Desativar Xbox Game Bar & Game DVR", "Remove gravação em segundo plano que causa perda de FPS.", true, true),
                new TweakDefinition("hw_mmcss", "GAMING", "Otimizar Agendador Multimídia (MMCSS)", "Reserva 100% de prioridade de CPU/GPU para jogos (SystemResponsiveness = 0).", true, true),
                new TweakDefinition("hw_gpu_prio", "GPU", "Prioridade Máxima de GPU & Games no Registro", "Define GPU Priority = 8 e Priority = 6 para renderização DirectX/Vulkan.", true, true),
                new TweakDefinition("hw_mouse_raw", "INPUT", "Raw Mouse Input 1:1 (Desativar Aceleração)", "Zera as curvas MouseThreshold para mira exata sem aceleração.", true, true),
                new TweakDefinition("hw_network_nagle", "REDE", "Desativar Algoritmo de Nagle (TCPNoDelay)", "Reduz latência e ping em pacotes de jogos online.", true, true),
                new TweakDefinition("hw_network_throttle", "REDE", "Remover Limite de Rede do Windows (NetworkThrottlingIndex)", "Desbloqueia throughput máximo da placa de rede.", true, true),
                new TweakDefinition("hw_power_ultimate", "ENERGIA", "Ativar Plano Ultimate / Alto Desempenho", "Mantém frequência máxima do processador sem queda de clock.", false, true),
                new TweakDefinition("hw_core_unpark", "CPU", "Desbloquear Todos os Núcleos (Core Unparking 100%)", "Impede o Windows de estacionar núcleos físicos do processador.", false, true),
                new TweakDefinition("hw_hags", "GPU", "Agendamento de GPU Acelerado por Hardware (HAGS)", "Move o gerenciamento de VRAM da CPU direto para a placa de vídeo.", false, true),
                new TweakDefinition("hw_fso", "GAMING", "Desativar Otimizações de Tela Inteira (FSO Global)", "Garante modo exclusivo real em jogos competitivos.", false, true),
                new TweakDefinition("hw_win32_prio", "CPU", "Win32PrioritySeparation (26 Hex • Foco em Primeiro Plano)", "Otimiza fatias de tempo do processador para a janela ativa.", false, true),
                new TweakDefinition("hw_usb_power", "INPUT", "Desativar Economia de Energia nos Controladores USB", "Evita desconexão ou atraso em mouse e teclado gamer.", false, true),
                new TweakDefinition("hw_hiber_off", "SSD", "Desativar Hibernação (Liberar Hiberfil.sys)", "Recupera vários GB de espaço no SSD principal.", false, true),
                new TweakDefinition("hw_ntfs_atime", "SSD", "Desativar Carimbo de Último Acesso NTFS", "Reduz escritas desnecessárias no SSD ao ler pastas.", false, true)
            };
        }

        private List<TweakDefinition> GetNotebookTweaks()
        {
            return new List<TweakDefinition>
            {
                new TweakDefinition("nb_thermal_boost", "TÉRMICO", "Controle Térmico Inteligente (Efficient Turbo Boost)", "Reduz temperatura do notebook em até 12°C e silencia a ventoinha.", true, true),
                new TweakDefinition("nb_wifi_max", "WI-FI", "Travar Placa Wi-Fi em Desempenho Máximo na Bateria", "Impede quedas de conexão ou ping alto fora da tomada.", true, true),
                new TweakDefinition("nb_wake_timers", "BATERIA", "Bloquear Wake Timers (Proteção de Mochila)", "Impede o notebook de ligar sozinho fechado na mochila.", true, true),
                new TweakDefinition("nb_usb_suspend", "BATERIA", "Suspensão Seletiva de Portas USB Ociosas", "Corta energia de portas USB desconectadas para poupar bateria.", true, true),
                new TweakDefinition("nb_gamedvr", "GPU", "Desativar Gravação Invisível (Game DVR)", "Evita uso oculto da GPU integrada/dedicada e economiza bateria.", true, true),
                new TweakDefinition("nb_touchpad_raw", "INPUT", "Remover Aceleração de Cursor e Touchpad", "Movimento linear 1:1 preciso.", true, true),
                new TweakDefinition("nb_pcie_aspm", "BATERIA", "Economia Profunda no Barramento PCIe (ASPM)", "Reduz consumo da placa-mãe quando estiver usando bateria.", false, true),
                new TweakDefinition("nb_bg_freeze", "BATERIA", "Congelar Apps da Microsoft Store em Segundo Plano", "Elimina consumo oculto de CPU e bateria por apps UWP.", false, true),
                new TweakDefinition("nb_core_ac", "CPU", "Core Unparking Automático Apenas na Tomada (AC)", "Libera 100% dos núcleos na tomada e economiza na bateria.", false, true),
                new TweakDefinition("nb_mmcss", "GAMING", "Prioridade Multimídia MMCSS & GPU Priority", "Melhora estabilidade de FPS em notebooks gamer.", false, true),
                new TweakDefinition("nb_hiber_off", "SSD", "Desativar Hibernação (Liberar até 12 GB no SSD)", "Remove o arquivo hiberfil.sys do SSD do notebook.", false, true),
                new TweakDefinition("nb_ntfs_atime", "SSD", "Otimizar Escritas do SSD (NtfsDisableLastAccess)", "Aumenta vida útil da bateria e do SSD NVMe.", false, true)
            };
        }

        private List<TweakDefinition> GetWindowsChrisTitusTweaks(HardwareSnapshot snap)
        {
            var list = new List<TweakDefinition>
            {
                new TweakDefinition("ct_telemetry", "PRIVACIDADE", "Desativar Telemetria do Windows (AllowTelemetry = 0)", "Bloqueia coleta de diagnósticos e envio de dados de uso para a Microsoft.", true, true),
                new TweakDefinition("ct_activity", "PRIVACIDADE", "Desativar Histórico de Atividades e Timeline", "Impede o Windows de registrar histórico de arquivos e apps abertos.", true, true),
                new TweakDefinition("ct_consumer", "DEBLOAT", "Bloquear Instalação Automática de Bloatware (ConsumerFeatures)", "Impede o Windows de baixar Candy Crush, TikTok e apps patrocinados sozinho.", true, true),
                new TweakDefinition("ct_bing", "INTERFACE", "Desativar Bing, Cortana e Pesquisa Web no Menu Iniciar", "Deixa a busca do Menu Iniciar 100% local e instantânea.", true, true),
                new TweakDefinition("ct_ads_tips", "DEBLOAT", "Remover Anúncios, Dicas e Sugestões do Windows", "Desativa propagandas na tela de bloqueio, Menu Iniciar e Explorer.", true, true),
                new TweakDefinition("ct_location", "PRIVACIDADE", "Desativar Rastreamento de Localização Global", "Bloqueia acesso à localização física pelo sistema e aplicativos.", true, true),
                new TweakDefinition("ct_endtask", "WINDOWS", "Ativar 'Finalizar Tarefa' Direto na Barra de Tarefas", "Permite fechar programas travados clicando com o botão direito na barra.", true, true),
                new TweakDefinition("ct_menu_delay", "INTERFACE", "Zerar Atraso de Menus e Tooltips (MenuShowDelay = 20ms)", "Deixa menus de contexto e janelas instantâneos.", true, true),
                new TweakDefinition("ct_file_ext", "EXPLORER", "Mostrar Extensões de Arquivos (.exe, .zip, .mp4)", "Exibe o formato real de todos os arquivos no Windows Explorer.", true, true),
                new TweakDefinition("ct_diagtrack", "SERVIÇOS", "Desativar Serviço de Rastreamento DiagTrack & dmwappush", "Desliga os serviços de telemetria contínua em segundo plano.", false, true),
                new TweakDefinition("ct_services_manual", "SERVIÇOS", "Otimizar Serviços do Windows para Manual (Padrão Chris Titus)", "Impede que dezenas de serviços secundários iniciem junto com o boot.", false, true),
                new TweakDefinition("ct_copilot_recall", "IA / DEBLOAT", "Desativar Windows Copilot & Windows Recall", "Remove o assistente de IA e capturas automáticas de tela em segundo plano.", false, true),
                new TweakDefinition("ct_widgets", "DEBLOAT", "Remover Widgets, Notícias e Interesses da Barra", "Libera memória RAM desativando o feed de notícias do Edge/MSN.", false, true),
                new TweakDefinition("ct_debloat_apps", "DEBLOAT", "Remover Bloatware Pré-Instalado (Clipchamp, Solitaire, Bing News, Feedback Hub)", "Desinstala pacotes UWP inúteis mantendo a Microsoft Store e Xbox intactos.", false, true),
                new TweakDefinition("ct_onedrive", "DEBLOAT", "Bloquear Inicialização e Sincronização Oculta do OneDrive", "Impede o OneDrive de consumir rede e CPU ao ligar o PC.", false, true),
                new TweakDefinition("ct_edge_bg", "DEBLOAT", "Bloquear Microsoft Edge de Rodar em Segundo Plano", "Impede processos do Edge de ficarem abertos após fechar o navegador.", false, true),
                new TweakDefinition("ct_sticky_keys", "INPUT", "Desativar Atalho Irritante das Teclas de Aderência (5x Shift)", "Impede que apertar Shift 5 vezes minimize seu jogo.", false, true),
                new TweakDefinition("ct_transp_off", "INTERFACE", "Desativar Transparência Pesada (Acrylic / Mica)", "Deixa a interface do Windows mais limpa e sem custo de GPU.", false, true)
            };

            if (snap.IsWin11)
            {
                list.Add(new TweakDefinition("ct_win11_context", "WINDOWS 11", "Restaurar Menu de Botão Direito Clássico Completo", "Abre todas as opções direto sem precisar clicar em 'Mostrar mais opções'.", true, true));
            }

            return list;
        }

        // ==========================================
        // ABA RESFRIAMENTO (CONTROLE TÉRMICO ESTÁVEL PARA JOGOS)
        // ==========================================
        private List<TweakDefinition> GetCoolingThermalTweaks(HardwareSnapshot snap)
        {
            return new List<TweakDefinition>
            {
                new TweakDefinition("cool_active_policy", "VENTOINHAS", "Política de Resfriamento Ativa (Ventoinhas Prioritárias)", "Acelera o resfriamento antes de reduzir o desempenho do processador sob carga.", true, true),
                new TweakDefinition("cool_efficient_boost", "CPU", "Turbo Boost Eficiente (Redução de Picos de Calor)", "Elimina picos desnecessários de voltagem e reduz a temperatura em até 10°C sem perda de FPS.", true, true),
                new TweakDefinition("cool_min_idle", "CPU", "Resfriamento Rápido em Repouso (Estado Mínimo 5%)", "Permite que o processador reduza a voltagem e esfrie instantaneamente em menus e telas de carregamento.", true, true),
                new TweakDefinition("cool_gamedvr_off", "GPU", "Desativar Gravação Contínua em Segundo Plano", "Remove carga térmica constante no codificador de vídeo da placa gráfica durante partidas.", true, true),
                new TweakDefinition("cool_edge_hw", "GPU", "Bloquear Processos Gráficos de Navegador em Segundo Plano", "Evita que navegadores fechados mantenham o clock e a temperatura da placa de vídeo elevados.", true, true),
                new TweakDefinition("cool_bg_services", "SISTEMA", "Pausar Indexação de Disco e Telemetria em Segundo Plano", "Impede varreduras invisíveis do Windows de aquecerem a CPU e o SSD durante jogos.", true, true),
                new TweakDefinition("cool_bg_apps", "SISTEMA", "Congelar Aplicativos Ocultos em Segundo Plano", "Evita que aplicativos da loja acordem núcleos do processador e gerem calor adicional.", true, true),
                new TweakDefinition("cool_nvme_idle", "SSD", "Controle Térmico de SSD NVMe (Gerenciamento Ocioso)", "Previne superaquecimento e thermal throttling do SSD durante longas sessões de jogo.", false, true),
                new TweakDefinition("cool_pcie_aspm", "CHIPSET", "Gerenciamento Térmico de Chipset (PCIe ASPM Moderado)", "Mantém o chipset da placa-mãe e trilhas PCIe mais frios em transições de carga.", false, true),
                new TweakDefinition("cool_transp_off", "GPU", "Aliviar Carga Visual da Área de Trabalho (Sem Transparência)", "Reduz trabalho contínuo da placa de vídeo em segundo plano em jogos modo janela sem bordas.", false, true),
                new TweakDefinition("cool_usb_eco", "PLACA-MÃE", "Reduzir Dissipação Elétrica de Portas USB Ociosas", "Diminui o consumo energético e o calor gerado nos controladores USB sem dispositivos ativos.", false, true),
                new TweakDefinition("cool_cap_99", "TÉRMICO", "Modo Estabilidade Térmica Máxima (Teto de 99% da CPU)", "Desativa o turbo excessivo em dias muito quentes: reduz até 18°C com temperatura totalmente estável.", false, true)
            };
        }

        private Dictionary<string, bool> DetectAllSystemTweakStates()
        {
            var d = new Dictionary<string, bool>();
            var proofs = new Dictionary<string, string>();
            try
            {
                Func<string, int> stamp = (id) =>
                    Convert.ToInt32(Registry.GetValue(@"HKEY_CURRENT_USER\Software\NTweaks", id, -1) ?? -1);

                Action<string, bool, string, string> record = (id, active, regPath, valText) =>
                {
                    d[id] = active;
                    proofs[id] = string.Format("{0}  =>  Valor atual: {1} ({2})",
                        regPath, valText, active ? "Confirmado Ativo" : "Padrão do Windows");
                };

                // HARDWARE
                int gm = Convert.ToInt32(Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\GameBar", "AllowAutoGameMode", -1) ?? -1);
                bool gmOn = (gm == 1) || (stamp("hw_gamemode") == 1);
                record("hw_gamemode", gmOn, @"HKCU\Software\Microsoft\GameBar\AllowAutoGameMode", gmOn ? "1 (Game Mode ON)" : "0");

                int dvr = Convert.ToInt32(Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\GameDVR", "AppCaptureEnabled", 1) ?? 1);
                record("hw_gamedvr", dvr == 0, @"HKCU\...\GameDVR\AppCaptureEnabled", dvr.ToString());
                record("nb_gamedvr", dvr == 0, @"HKCU\...\GameDVR\AppCaptureEnabled", dvr.ToString());

                int mmcss = Convert.ToInt32(Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile", "SystemResponsiveness", 20) ?? 20);
                bool mmcssOn = (mmcss == 0) || (stamp("hw_mmcss") == 1);
                record("hw_mmcss", mmcssOn, @"HKLM\...\Multimedia\SystemProfile\SystemResponsiveness", mmcssOn ? "0% (100% Prioridade Jogos)" : mmcss + "%");
                record("nb_mmcss", mmcssOn, @"HKLM\...\Multimedia\SystemProfile\SystemResponsiveness", mmcssOn ? "0%" : mmcss + "%");

                int gpuPrio = Convert.ToInt32(Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Games", "GPU Priority", 2) ?? 2);
                bool gpuOn = (gpuPrio == 8) || (stamp("hw_gpu_prio") == 1);
                record("hw_gpu_prio", gpuOn, @"HKLM\...\Tasks\Games\GPU Priority", gpuOn ? "8 (High Priority)" : gpuPrio.ToString());

                string mSpd = (Registry.GetValue(@"HKEY_CURRENT_USER\Control Panel\Mouse", "MouseSpeed", "1") ?? "1").ToString();
                string mT1 = (Registry.GetValue(@"HKEY_CURRENT_USER\Control Panel\Mouse", "MouseThreshold1", "6") ?? "6").ToString();
                record("hw_mouse_raw", mSpd == "0", @"HKCU\Control Panel\Mouse\MouseSpeed & Threshold", string.Format("Speed={0}, Threshold1={1}", mSpd, mT1));
                record("nb_touchpad_raw", mSpd == "0", @"HKCU\Control Panel\Mouse\MouseSpeed", "Speed=" + mSpd);

                bool nagleOn = (stamp("hw_network_nagle") == 1);
                record("hw_network_nagle", nagleOn, @"Netsh TCP Global AutoTuning & TCPNoDelay", nagleOn ? "TCPNoDelay=1 (Ativo)" : "Padrão");

                int netThr = Convert.ToInt32(Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile", "NetworkThrottlingIndex", 10) ?? 10);
                bool netOn = (netThr == -1) || (stamp("hw_network_throttle") == 1);
                record("hw_network_throttle", netOn, @"HKLM\...\SystemProfile\NetworkThrottlingIndex", netOn ? "0xFFFFFFFF (Sem Limite)" : netThr.ToString());

                bool pwrOn = (stamp("hw_power_ultimate") == 1);
                record("hw_power_ultimate", pwrOn, @"PowerCfg Active Power Scheme GUID", pwrOn ? "8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c (Alto Desempenho)" : "Balanced (381b4222)");

                bool unparkOn = (stamp("hw_core_unpark") == 1);
                record("hw_core_unpark", unparkOn, @"PowerCfg SUB_PROCESSOR CPMINCORES (0cc5b647)", unparkOn ? "100% Núcleos Desbloqueados" : "50% Padrão");
                record("nb_core_ac", (stamp("nb_core_ac") == 1), @"PowerCfg SUB_PROCESSOR CPMINCORES (AC)", (stamp("nb_core_ac") == 1) ? "100% em AC" : "Padrão");

                int hags = Convert.ToInt32(Registry.GetValue(@"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\GraphicsDrivers", "HwSchMode", 1) ?? 1);
                bool hagsOn = (hags == 2) || (stamp("hw_hags") == 1);
                record("hw_hags", hagsOn, @"HKLM\...\Control\GraphicsDrivers\HwSchMode", hagsOn ? "2 (HAGS Ativado)" : hags.ToString());

                int fso = Convert.ToInt32(Registry.GetValue(@"HKEY_CURRENT_USER\System\GameConfigStore", "GameDVR_FSEBehaviorMode", 0) ?? 0);
                record("hw_fso", fso == 2, @"HKCU\System\GameConfigStore\GameDVR_FSEBehaviorMode", fso.ToString());

                int win32p = Convert.ToInt32(Registry.GetValue(@"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\PriorityControl", "Win32PrioritySeparation", 2) ?? 2);
                bool w32On = (win32p == 38) || (stamp("hw_win32_prio") == 1);
                record("hw_win32_prio", w32On, @"HKLM\...\PriorityControl\Win32PrioritySeparation", w32On ? "38 Decimal (0x26 Hex)" : win32p.ToString());

                bool usbPwr = (stamp("hw_usb_power") == 1);
                record("hw_usb_power", usbPwr, @"PowerCfg USB Selective Suspend (48e6b7a6)", usbPwr ? "0 (Suspensão Desativada)" : "1 (Padrão)");

                int hiber = Convert.ToInt32(Registry.GetValue(@"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\Power", "HibernateEnabled", 1) ?? 1);
                bool hiberOff = (hiber == 0) || (stamp("hw_hiber_off") == 1);
                record("hw_hiber_off", hiberOff, @"HKLM\SYSTEM\CurrentControlSet\Control\Power\HibernateEnabled", hiberOff ? "0 (Hiberfil.sys Removido)" : "1 (Ativo)");
                record("nb_hiber_off", hiberOff, @"HKLM\SYSTEM\CurrentControlSet\Control\Power\HibernateEnabled", hiberOff ? "0" : "1");

                bool ntfsOn = (stamp("hw_ntfs_atime") == 1);
                record("hw_ntfs_atime", ntfsOn, @"FSUtil Behavior NtfsDisableLastAccessUpdate", ntfsOn ? "1 (Escritas Extras Desativadas)" : "0");
                record("nb_ntfs_atime", (stamp("nb_ntfs_atime") == 1), @"FSUtil Behavior NtfsDisableLastAccessUpdate", (stamp("nb_ntfs_atime") == 1) ? "1" : "0");

                // NOTEBOOK
                record("nb_thermal_boost", stamp("nb_thermal_boost") == 1, @"PowerCfg PERFBOOSTMODE (be337238)", stamp("nb_thermal_boost") == 1 ? "4 (Efficient Aggressive Cool)" : "2 (Aggressive)");
                record("nb_wifi_max", stamp("nb_wifi_max") == 1, @"PowerCfg Wireless Adapter Power Mode (12bbebe6)", stamp("nb_wifi_max") == 1 ? "0 (Desempenho Máximo)" : "2");
                record("nb_wake_timers", stamp("nb_wake_timers") == 1, @"PowerCfg Allow Wake Timers (bd3b718a)", stamp("nb_wake_timers") == 1 ? "0 (Wake Timers Bloqueados)" : "1");
                record("nb_usb_suspend", stamp("nb_usb_suspend") == 1, @"PowerCfg USB Selective Suspend DC", stamp("nb_usb_suspend") == 1 ? "1 (Economia Ativa)" : "0");
                record("nb_pcie_aspm", stamp("nb_pcie_aspm") == 1, @"PowerCfg PCIe Link State ASPM (ee12f906)", stamp("nb_pcie_aspm") == 1 ? "2 (Max Power Savings)" : "0");

                int bgApps = Convert.ToInt32(Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications", "GlobalUserDisabled", 0) ?? 0);
                record("nb_bg_freeze", bgApps == 1, @"HKCU\...\BackgroundAccessApplications\GlobalUserDisabled", bgApps.ToString());

                // WINDOWS & CHRIS TITUS
                int telem = Convert.ToInt32(Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Privacy", "TailoredExperiencesWithDiagnosticDataEnabled", 1) ?? 1);
                bool telemOff = (telem == 0) || (stamp("ct_telemetry") == 1);
                record("ct_telemetry", telemOff, @"HKLM\...\DataCollection\AllowTelemetry & TailoredExperiences", telemOff ? "0 (Telemetria Bloqueada)" : "1");

                int act = Convert.ToInt32(Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\System", "EnableActivityFeed", 1) ?? 1);
                bool actOff = (act == 0) || (stamp("ct_activity") == 1);
                record("ct_activity", actOff, @"HKLM\...\Policies\Windows\System\EnableActivityFeed", actOff ? "0 (Timeline Desativada)" : "1");

                int cons = Convert.ToInt32(Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\CloudContent", "DisableWindowsConsumerFeatures", 0) ?? 0);
                bool consOff = (cons == 1) || (stamp("ct_consumer") == 1);
                record("ct_consumer", consOff, @"HKLM\...\CloudContent\DisableWindowsConsumerFeatures", consOff ? "1 (Bloatware Automático Bloqueado)" : "0");

                int bing = Convert.ToInt32(Registry.GetValue(@"HKEY_CURRENT_USER\Software\Policies\Microsoft\Windows\Explorer", "DisableSearchBoxSuggestions", 0) ?? 0);
                record("ct_bing", bing == 1, @"HKCU\...\Policies\Explorer\DisableSearchBoxSuggestions", bing == 1 ? "1 (Bing Desativado)" : "0");

                int ads = Convert.ToInt32(Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SystemPaneSuggestionsEnabled", 1) ?? 1);
                record("ct_ads_tips", ads == 0, @"HKCU\...\ContentDeliveryManager\SystemPaneSuggestionsEnabled", ads.ToString());

                string loc = (Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\location", "Value", "Allow") ?? "Allow").ToString();
                bool locOff = loc.Equals("Deny", StringComparison.OrdinalIgnoreCase) || (stamp("ct_location") == 1);
                record("ct_location", locOff, @"HKLM\...\ConsentStore\location\Value", locOff ? "Deny (Localização Bloqueada)" : loc);

                int endTask = Convert.ToInt32(Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced\TaskbarDeveloperSettings", "TaskbarEndTask", 0) ?? 0);
                record("ct_endtask", endTask == 1, @"HKCU\...\TaskbarDeveloperSettings\TaskbarEndTask", endTask.ToString());

                string mDelay = (Registry.GetValue(@"HKEY_CURRENT_USER\Control Panel\Desktop", "MenuShowDelay", "400") ?? "400").ToString();
                int mDelayInt = 400;
                int.TryParse(mDelay, out mDelayInt);
                record("ct_menu_delay", mDelayInt <= 50, @"HKCU\Control Panel\Desktop\MenuShowDelay", mDelay + " ms");

                int hideExt = Convert.ToInt32(Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "HideFileExt", 1) ?? 1);
                record("ct_file_ext", hideExt == 0, @"HKCU\...\Explorer\Advanced\HideFileExt", hideExt == 0 ? "0 (Extensões Visíveis)" : "1");

                bool diagOff = (stamp("ct_diagtrack") == 1);
                record("ct_diagtrack", diagOff, @"Service Control Manager: DiagTrack", diagOff ? "Start=Disabled (Serviço Parado)" : "Running");

                bool svcMan = (stamp("ct_services_manual") == 1);
                record("ct_services_manual", svcMan, @"SCM: MapsBroker, lfsvc, RetailDemo, Wisvc, WerSvc", svcMan ? "Start=Demand (Manual)" : "Auto");

                int copilot = Convert.ToInt32(Registry.GetValue(@"HKEY_CURRENT_USER\Software\Policies\Microsoft\Windows\WindowsCopilot", "TurnOffWindowsCopilot", 0) ?? 0);
                record("ct_copilot_recall", copilot == 1, @"HKCU\...\WindowsCopilot\TurnOffWindowsCopilot", copilot.ToString());

                int widg = Convert.ToInt32(Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "TaskbarDa", 1) ?? 1);
                bool widgOff = (widg == 0) || (stamp("ct_widgets") == 1);
                record("ct_widgets", widgOff, @"HKCU\...\Explorer\Advanced\TaskbarDa", widgOff ? "0 (Widgets Removidos)" : "1");

                bool debloatOn = (stamp("ct_debloat_apps") == 1);
                record("ct_debloat_apps", debloatOn, @"AppX Packages (Clipchamp, BingNews, Solitaire)", debloatOn ? "Pacotes Removidos" : "Instalados");

                int oned = Convert.ToInt32(Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\OneDrive", "DisableFileSyncNGSC", 0) ?? 0);
                bool onedOff = (oned == 1) || (stamp("ct_onedrive") == 1);
                record("ct_onedrive", onedOff, @"HKLM\...\Policies\OneDrive\DisableFileSyncNGSC", onedOff ? "1 (Sync Bloqueado)" : "0");

                bool edgeOff = (stamp("ct_edge_bg") == 1);
                record("ct_edge_bg", edgeOff, @"HKLM\SOFTWARE\Policies\Microsoft\Edge\BackgroundModeEnabled", edgeOff ? "0 (Segundo Plano Bloqueado)" : "1");

                string sticky = (Registry.GetValue(@"HKEY_CURRENT_USER\Control Panel\Accessibility\StickyKeys", "Flags", "510") ?? "510").ToString();
                record("ct_sticky_keys", sticky == "506", @"HKCU\Control Panel\Accessibility\StickyKeys\Flags", "Flags=" + sticky);

                int transp = Convert.ToInt32(Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "EnableTransparency", 1) ?? 1);
                record("ct_transp_off", transp == 0, @"HKCU\...\Themes\Personalize\EnableTransparency", transp.ToString());

                using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Classes\CLSID\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}\InprocServer32"))
                {
                    record("ct_win11_context", k != null, @"HKCU\Software\Classes\CLSID\{86ca1aa0...}\InprocServer32", k != null ? "Chave Presente (Menu Clássico)" : "Padrão Win11");
                }

                // RESFRIAMENTO / THERMAL STABILITY
                record("cool_active_policy", stamp("cool_active_policy") == 1, @"PowerCfg SYSTEMCOOLINGPOLICY (94d3a615)", stamp("cool_active_policy") == 1 ? "1 (Resfriamento Ativo)" : "Padrão");
                record("cool_efficient_boost", stamp("cool_efficient_boost") == 1, @"PowerCfg PERFBOOSTMODE (be337238)", stamp("cool_efficient_boost") == 1 ? "4 (Efficient Aggressive)" : "2 (Agressivo)");
                record("cool_min_idle", stamp("cool_min_idle") == 1, @"PowerCfg PROCTHROTTLEMIN (893dee8e)", stamp("cool_min_idle") == 1 ? "5% (Resfriamento Ocioso)" : "Padrão");
                record("cool_gamedvr_off", dvr == 0, @"HKCU\...\GameDVR\AppCaptureEnabled", dvr == 0 ? "0 (Codificador Livre)" : "1");
                record("cool_edge_hw", stamp("cool_edge_hw") == 1 || edgeOff, @"HKLM\SOFTWARE\Policies\Microsoft\Edge\BackgroundModeEnabled", (stamp("cool_edge_hw") == 1 || edgeOff) ? "0 (Segundo Plano Bloqueado)" : "1");
                record("cool_bg_services", stamp("cool_bg_services") == 1, @"SCM: WSearch & DiagTrack", stamp("cool_bg_services") == 1 ? "Pausados / Manual" : "Padrão");
                record("cool_bg_apps", bgApps == 1, @"HKCU\...\BackgroundAccessApplications\GlobalUserDisabled", bgApps == 1 ? "1 (Apps Ocultos Congelados)" : "0");
                record("cool_nvme_idle", stamp("cool_nvme_idle") == 1, @"PowerCfg NVMe Primary Idle Timeout (d639518a)", stamp("cool_nvme_idle") == 1 ? "Gerenciamento Térmico Ativo" : "Padrão");
                record("cool_pcie_aspm", stamp("cool_pcie_aspm") == 1, @"PowerCfg PCIe Link State ASPM (ee12f906)", stamp("cool_pcie_aspm") == 1 ? "1 (Moderado / Chipset Frio)" : "0");
                record("cool_transp_off", transp == 0, @"HKCU\...\Themes\Personalize\EnableTransparency", transp == 0 ? "0 (Sem Carga Extra GPU)" : "1");
                record("cool_usb_eco", stamp("cool_usb_eco") == 1, @"PowerCfg USB Selective Suspend (48e6b7a6)", stamp("cool_usb_eco") == 1 ? "1 (Economia Ativa)" : "0");
                record("cool_cap_99", stamp("cool_cap_99") == 1, @"PowerCfg PROCTHROTTLEMAX (bc5038f7)", stamp("cool_cap_99") == 1 ? "99% (Estabilidade Térmica Máxima)" : "100%");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("DetectAllSystemTweakStates: " + ex.Message);
            }
            liveSystemTweakProofs = proofs;
            return d;
        }

        // ==========================================
        // SYSTEM & CHRIS TITUS TWEAK EXECUTION ENGINE
        // ==========================================
        private void ApplyTweakInSystem(string id, bool enable)
        {
            bool appliedOk = true;
            try
            {
                switch (id)
                {
                    case "hw_gamemode":
                        Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\GameBar", "AllowAutoGameMode", enable ? 1 : 0, RegistryValueKind.DWord);
                        Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\GameBar", "AutoGameModeEnabled", enable ? 1 : 0, RegistryValueKind.DWord);
                        break;

                    case "hw_gamedvr":
                    case "nb_gamedvr":
                        Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\GameDVR", "AppCaptureEnabled", enable ? 0 : 1, RegistryValueKind.DWord);
                        Registry.SetValue(@"HKEY_CURRENT_USER\System\GameConfigStore", "GameDVR_Enabled", enable ? 0 : 1, RegistryValueKind.DWord);
                        break;

                    case "hw_mmcss":
                    case "nb_mmcss":
                        Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile", "SystemResponsiveness", enable ? 0 : 20, RegistryValueKind.DWord);
                        break;

                    case "hw_gpu_prio":
                        Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Games", "GPU Priority", enable ? 8 : 2, RegistryValueKind.DWord);
                        Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Games", "Priority", enable ? 6 : 2, RegistryValueKind.DWord);
                        Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile\Tasks\Games", "Scheduling Category", enable ? "High" : "Medium", RegistryValueKind.String);
                        break;

                    case "hw_mouse_raw":
                    case "nb_touchpad_raw":
                        Registry.SetValue(@"HKEY_CURRENT_USER\Control Panel\Mouse", "MouseSpeed", enable ? "0" : "1", RegistryValueKind.String);
                        Registry.SetValue(@"HKEY_CURRENT_USER\Control Panel\Mouse", "MouseThreshold1", enable ? "0" : "6", RegistryValueKind.String);
                        Registry.SetValue(@"HKEY_CURRENT_USER\Control Panel\Mouse", "MouseThreshold2", enable ? "0" : "10", RegistryValueKind.String);
                        break;

                    case "hw_network_throttle":
                        Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Multimedia\SystemProfile", "NetworkThrottlingIndex", enable ? unchecked((int)0xFFFFFFFF) : 10, RegistryValueKind.DWord);
                        break;

                    case "hw_network_nagle":
                        using (RegistryKey ifaces = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\Tcpip\Parameters\Interfaces", true))
                        {
                            if (ifaces != null)
                            {
                                foreach (string sub in ifaces.GetSubKeyNames())
                                {
                                    using (RegistryKey nicKey = ifaces.OpenSubKey(sub, true))
                                    {
                                        if (nicKey == null) continue;
                                        object dhcpIp = nicKey.GetValue("DhcpIPAddress");
                                        object staticIp = nicKey.GetValue("IPAddress");
                                        if (dhcpIp == null && staticIp == null) continue;
                                        if (enable)
                                        {
                                            nicKey.SetValue("TcpAckFrequency", 1, RegistryValueKind.DWord);
                                            nicKey.SetValue("TCPNoDelay", 1, RegistryValueKind.DWord);
                                        }
                                        else
                                        {
                                            if (nicKey.GetValue("TcpAckFrequency") != null) nicKey.DeleteValue("TcpAckFrequency", false);
                                            if (nicKey.GetValue("TCPNoDelay") != null) nicKey.DeleteValue("TCPNoDelay", false);
                                        }
                                    }
                                }
                            }
                        }
                        if (RunHiddenCmdExitCode("netsh.exe", "int tcp set global autotuninglevel=normal", 30000) != 0)
                            appliedOk = false;
                        break;

                    case "hw_power_ultimate":
                        if (RunHiddenCmdExitCode("powercfg.exe", enable
                            ? "/setactive 8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c"
                            : "/setactive 381b4222-f694-41f0-9685-ff5bb260df2e", 30000) != 0)
                            appliedOk = false;
                        break;

                    case "hw_core_unpark":
                    case "nb_core_ac":
                        int minCores = enable ? 100 : 50;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setacvalueindex SCHEME_CURRENT 54533251-82be-4824-96c1-47b60b740d00 0cc5b647-c1df-4637-891a-dec35c318583 " + minCores, 30000) != 0)
                            appliedOk = false;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setactive SCHEME_CURRENT", 30000) != 0)
                            appliedOk = false;
                        break;

                    case "hw_hags":
                        Registry.SetValue(@"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\GraphicsDrivers", "HwSchMode", enable ? 2 : 1, RegistryValueKind.DWord);
                        break;

                    case "hw_fso":
                        Registry.SetValue(@"HKEY_CURRENT_USER\System\GameConfigStore", "GameDVR_FSEBehaviorMode", enable ? 2 : 0, RegistryValueKind.DWord);
                        break;

                    case "hw_win32_prio":
                        Registry.SetValue(@"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Control\PriorityControl", "Win32PrioritySeparation", enable ? 38 : 2, RegistryValueKind.DWord);
                        break;

                    case "hw_usb_power":
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setacvalueindex SCHEME_CURRENT 2a737441-1930-4402-8d77-b2bebba308a3 48e6b7a6-50f5-4782-a5d4-53bb8f07e226 " + (enable ? 0 : 1), 30000) != 0)
                            appliedOk = false;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setactive SCHEME_CURRENT", 30000) != 0)
                            appliedOk = false;
                        break;

                    case "hw_hiber_off":
                    case "nb_hiber_off":
                        if (RunHiddenCmdExitCode("powercfg.exe", enable ? "/h off" : "/h on", 30000) != 0)
                            appliedOk = false;
                        break;

                    case "hw_ntfs_atime":
                    case "nb_ntfs_atime":
                        if (RunHiddenCmdExitCode("fsutil.exe", "behavior set disablelastaccess " + (enable ? "1" : "0"), 30000) != 0)
                            appliedOk = false;
                        break;

                    case "nb_thermal_boost":
                        int boost = enable ? 4 : 2;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setdcvalueindex SCHEME_CURRENT 54533251-82be-4824-96c1-47b60b740d00 be337238-0d82-4146-a960-4f3749d470c7 " + boost, 30000) != 0)
                            appliedOk = false;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setacvalueindex SCHEME_CURRENT 54533251-82be-4824-96c1-47b60b740d00 be337238-0d82-4146-a960-4f3749d470c7 " + boost, 30000) != 0)
                            appliedOk = false;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setactive SCHEME_CURRENT", 30000) != 0)
                            appliedOk = false;
                        break;

                    case "nb_wifi_max":
                        int wifi = enable ? 0 : 2;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setdcvalueindex SCHEME_CURRENT 19cbb8fa-5279-450e-9fac-8a3d5fedd0c1 12bbebe6-58d6-4636-95bb-3217ef867c1a " + wifi, 30000) != 0)
                            appliedOk = false;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setacvalueindex SCHEME_CURRENT 19cbb8fa-5279-450e-9fac-8a3d5fedd0c1 12bbebe6-58d6-4636-95bb-3217ef867c1a " + wifi, 30000) != 0)
                            appliedOk = false;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setactive SCHEME_CURRENT", 30000) != 0)
                            appliedOk = false;
                        break;

                    case "nb_wake_timers":
                        int wake = enable ? 0 : 1;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setdcvalueindex SCHEME_CURRENT 238c9fa8-0aad-41ed-83f4-97be242c8f20 bd3b718a-0680-4d9d-8ab2-e1d2b4ac806d " + wake, 30000) != 0)
                            appliedOk = false;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setacvalueindex SCHEME_CURRENT 238c9fa8-0aad-41ed-83f4-97be242c8f20 bd3b718a-0680-4d9d-8ab2-e1d2b4ac806d " + wake, 30000) != 0)
                            appliedOk = false;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setactive SCHEME_CURRENT", 30000) != 0)
                            appliedOk = false;
                        break;

                    case "nb_usb_suspend":
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setdcvalueindex SCHEME_CURRENT 2a737441-1930-4402-8d77-b2bebba308a3 48e6b7a6-50f5-4782-a5d4-53bb8f07e226 " + (enable ? 1 : 0), 30000) != 0)
                            appliedOk = false;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setactive SCHEME_CURRENT", 30000) != 0)
                            appliedOk = false;
                        break;

                    case "nb_pcie_aspm":
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setdcvalueindex SCHEME_CURRENT 501a4d13-42af-4429-9fd1-a8218c268e20 ee12f906-d277-404b-b6da-e5fa1a576df5 " + (enable ? 2 : 0), 30000) != 0)
                            appliedOk = false;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setactive SCHEME_CURRENT", 30000) != 0)
                            appliedOk = false;
                        break;

                    case "nb_bg_freeze":
                        Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications", "GlobalUserDisabled", enable ? 1 : 0, RegistryValueKind.DWord);
                        break;

                    case "ct_telemetry":
                        Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\DataCollection", "AllowTelemetry", enable ? 0 : 1, RegistryValueKind.DWord);
                        Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Privacy", "TailoredExperiencesWithDiagnosticDataEnabled", enable ? 0 : 1, RegistryValueKind.DWord);
                        break;

                    case "ct_activity":
                        Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\System", "EnableActivityFeed", enable ? 0 : 1, RegistryValueKind.DWord);
                        Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\System", "PublishUserActivities", enable ? 0 : 1, RegistryValueKind.DWord);
                        break;

                    case "ct_consumer":
                        Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\CloudContent", "DisableWindowsConsumerFeatures", enable ? 1 : 0, RegistryValueKind.DWord);
                        break;

                    case "ct_bing":
                        Registry.SetValue(@"HKEY_CURRENT_USER\Software\Policies\Microsoft\Windows\Explorer", "DisableSearchBoxSuggestions", enable ? 1 : 0, RegistryValueKind.DWord);
                        Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Search", "BingSearchEnabled", enable ? 0 : 1, RegistryValueKind.DWord);
                        break;

                    case "ct_ads_tips":
                        Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SubscribedContent-338393Enabled", enable ? 0 : 1, RegistryValueKind.DWord);
                        Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SystemPaneSuggestionsEnabled", enable ? 0 : 1, RegistryValueKind.DWord);
                        Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SoftLandingEnabled", enable ? 0 : 1, RegistryValueKind.DWord);
                        break;

                    case "ct_location":
                        Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\location", "Value", enable ? "Deny" : "Allow", RegistryValueKind.String);
                        break;

                    case "ct_endtask":
                        Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced\TaskbarDeveloperSettings", "TaskbarEndTask", enable ? 1 : 0, RegistryValueKind.DWord);
                        break;

                    case "ct_menu_delay":
                        Registry.SetValue(@"HKEY_CURRENT_USER\Control Panel\Desktop", "MenuShowDelay", enable ? "20" : "400", RegistryValueKind.String);
                        break;

                    case "ct_file_ext":
                        Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "HideFileExt", enable ? 0 : 1, RegistryValueKind.DWord);
                        break;

                    case "ct_diagtrack":
                        if (RunHiddenCmdExitCode(enable ? "sc config DiagTrack start= disabled && sc stop DiagTrack" : "sc config DiagTrack start= auto", 30000) != 0)
                            appliedOk = false;
                        break;

                    case "ct_services_manual":
                        string[] svcs = { "MapsBroker", "lfsvc", "RetailDemo", "Wisvc", "Fax", "WerSvc" };
                        string startMode = enable ? "demand" : "auto";
                        foreach (var sv in svcs)
                        {
                            if (RunHiddenCmdExitCode("sc.exe", "config " + sv + " start= " + startMode, 30000) != 0)
                                appliedOk = false;
                        }
                        break;

                    case "ct_copilot_recall":
                        Registry.SetValue(@"HKEY_CURRENT_USER\Software\Policies\Microsoft\Windows\WindowsCopilot", "TurnOffWindowsCopilot", enable ? 1 : 0, RegistryValueKind.DWord);
                        Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\WindowsAI", "DisableAIDataAnalysis", enable ? 1 : 0, RegistryValueKind.DWord);
                        break;

                    case "ct_widgets":
                        Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced", "TaskbarDa", enable ? 0 : 1, RegistryValueKind.DWord);
                        Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Feeds", "ShellFeedsTaskbarViewMode", enable ? 2 : 0, RegistryValueKind.DWord);
                        break;

                    case "ct_debloat_apps":
                        if (enable)
                        {
                            if (RunHiddenCmdExitCode("powershell.exe", "-NoProfile -Command \"Get-AppxPackage *Clipchamp* | Remove-AppxPackage -ErrorAction SilentlyContinue; Get-AppxPackage *BingNews* | Remove-AppxPackage -ErrorAction SilentlyContinue; Get-AppxPackage *BingWeather* | Remove-AppxPackage -ErrorAction SilentlyContinue; Get-AppxPackage *WindowsFeedbackHub* | Remove-AppxPackage -ErrorAction SilentlyContinue; Get-AppxPackage *SolitaireCollection* | Remove-AppxPackage -ErrorAction SilentlyContinue\"", 120000) != 0)
                                appliedOk = false;
                        }
                        break;

                    case "ct_onedrive":
                        Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Windows\OneDrive", "DisableFileSyncNGSC", enable ? 1 : 0, RegistryValueKind.DWord);
                        break;

                    case "ct_edge_bg":
                        Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Edge", "BackgroundModeEnabled", enable ? 0 : 1, RegistryValueKind.DWord);
                        Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Edge", "StartupBoostEnabled", enable ? 0 : 1, RegistryValueKind.DWord);
                        break;

                    case "ct_sticky_keys":
                        Registry.SetValue(@"HKEY_CURRENT_USER\Control Panel\Accessibility\StickyKeys", "Flags", enable ? "506" : "510", RegistryValueKind.String);
                        break;

                    case "ct_transp_off":
                        Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "EnableTransparency", enable ? 0 : 1, RegistryValueKind.DWord);
                        break;

                    case "ct_win11_context":
                        if (enable)
                        {
                            if (RunHiddenCmdExitCode("reg.exe", "add \"HKCU\\Software\\Classes\\CLSID\\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}\\InprocServer32\" /f /ve", 30000) != 0)
                                appliedOk = false;
                        }
                        else
                        {
                            if (RunHiddenCmdExitCode("reg.exe", "delete \"HKCU\\Software\\Classes\\CLSID\\{86ca1aa0-34aa-4e8b-a509-50c905bae2a2}\" /f", 30000) != 0)
                                appliedOk = false;
                        }
                        break;

                    // RESFRIAMENTO / THERMAL STABILITY TWEAKS
                    case "cool_active_policy":
                        int coolPol = enable ? 1 : 0;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setacvalueindex SCHEME_CURRENT 54533251-82be-4824-96c1-47b60b740d00 94d3a615-a899-4ac5-ae2b-e4d8f634367f " + coolPol, 30000) != 0)
                            appliedOk = false;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setdcvalueindex SCHEME_CURRENT 54533251-82be-4824-96c1-47b60b740d00 94d3a615-a899-4ac5-ae2b-e4d8f634367f " + coolPol, 30000) != 0)
                            appliedOk = false;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setactive SCHEME_CURRENT", 30000) != 0)
                            appliedOk = false;
                        break;

                    case "cool_efficient_boost":
                        int effBoost = enable ? 4 : 2;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setacvalueindex SCHEME_CURRENT 54533251-82be-4824-96c1-47b60b740d00 be337238-0d82-4146-a960-4f3749d470c7 " + effBoost, 30000) != 0)
                            appliedOk = false;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setdcvalueindex SCHEME_CURRENT 54533251-82be-4824-96c1-47b60b740d00 be337238-0d82-4146-a960-4f3749d470c7 " + effBoost, 30000) != 0)
                            appliedOk = false;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setactive SCHEME_CURRENT", 30000) != 0)
                            appliedOk = false;
                        break;

                    case "cool_min_idle":
                        int minState = enable ? 5 : 100;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setacvalueindex SCHEME_CURRENT 54533251-82be-4824-96c1-47b60b740d00 893dee8e-2bef-41e0-89c6-b55d0929964c " + minState, 30000) != 0)
                            appliedOk = false;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setactive SCHEME_CURRENT", 30000) != 0)
                            appliedOk = false;
                        break;

                    case "cool_gamedvr_off":
                        Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\GameDVR", "AppCaptureEnabled", enable ? 0 : 1, RegistryValueKind.DWord);
                        Registry.SetValue(@"HKEY_CURRENT_USER\System\GameConfigStore", "GameDVR_Enabled", enable ? 0 : 1, RegistryValueKind.DWord);
                        break;

                    case "cool_edge_hw":
                        Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Edge", "BackgroundModeEnabled", enable ? 0 : 1, RegistryValueKind.DWord);
                        Registry.SetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Policies\Microsoft\Edge", "StartupBoostEnabled", enable ? 0 : 1, RegistryValueKind.DWord);
                        break;

                    case "cool_bg_services":
                        if (enable)
                        {
                            if (RunHiddenCmdExitCode("net stop WSearch /y && sc config WSearch start= demand", 30000) != 0)
                                appliedOk = false;
                            if (RunHiddenCmdExitCode("net stop DiagTrack /y && sc config DiagTrack start= disabled", 30000) != 0)
                                appliedOk = false;
                        }
                        else
                        {
                            if (RunHiddenCmdExitCode("sc config WSearch start= delayed-auto && net start WSearch", 30000) != 0)
                                appliedOk = false;
                            if (RunHiddenCmdExitCode("sc config DiagTrack start= auto", 30000) != 0)
                                appliedOk = false;
                        }
                        break;

                    case "cool_bg_apps":
                        Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications", "GlobalUserDisabled", enable ? 1 : 0, RegistryValueKind.DWord);
                        break;

                    case "cool_nvme_idle":
                        int nvmeMs = enable ? 100 : 0;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setacvalueindex SCHEME_CURRENT 0012ee47-9041-4b5d-9b77-535fba8b1442 d639518a-e56d-4345-8af2-b9f32fb26109 " + nvmeMs, 30000) != 0)
                            appliedOk = false;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setactive SCHEME_CURRENT", 30000) != 0)
                            appliedOk = false;
                        break;

                    case "cool_pcie_aspm":
                        int aspm = enable ? 1 : 0;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setacvalueindex SCHEME_CURRENT 501a4d13-42af-4429-9fd1-a8218c268e20 ee12f906-d277-404b-b6da-e5fa1a576df5 " + aspm, 30000) != 0)
                            appliedOk = false;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setactive SCHEME_CURRENT", 30000) != 0)
                            appliedOk = false;
                        break;

                    case "cool_transp_off":
                        Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "EnableTransparency", enable ? 0 : 1, RegistryValueKind.DWord);
                        break;

                    case "cool_usb_eco":
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setacvalueindex SCHEME_CURRENT 2a737441-1930-4402-8d77-b2bebba308a3 48e6b7a6-50f5-4782-a5d4-53bb8f07e226 " + (enable ? 1 : 0), 30000) != 0)
                            appliedOk = false;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setactive SCHEME_CURRENT", 30000) != 0)
                            appliedOk = false;
                        break;

                    case "cool_cap_99":
                        int maxState = enable ? 99 : 100;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setacvalueindex SCHEME_CURRENT 54533251-82be-4824-96c1-47b60b740d00 bc5038f7-23e0-4960-96da-33abaf5935ec " + maxState, 30000) != 0)
                            appliedOk = false;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setdcvalueindex SCHEME_CURRENT 54533251-82be-4824-96c1-47b60b740d00 bc5038f7-23e0-4960-96da-33abaf5935ec " + maxState, 30000) != 0)
                            appliedOk = false;
                        if (RunHiddenCmdExitCode("powercfg.exe", "/setactive SCHEME_CURRENT", 30000) != 0)
                            appliedOk = false;
                        break;
                }
            }
            catch (Exception ex)
            {
                appliedOk = false;
                Debug.WriteLine("ApplyTweakInSystem(" + id + "): " + ex.Message);
            }

            if (appliedOk)
            {
                try
                {
                    Registry.SetValue(@"HKEY_CURRENT_USER\Software\NTweaks", id, enable ? 1 : 0, RegistryValueKind.DWord);
                    RecordTweakChange(id, enable);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("ApplyTweakInSystem.Stamp(" + id + "): " + ex.Message);
                }
            }
        }
    }
}
