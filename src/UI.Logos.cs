using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;

namespace LunarHubApp
{
    public partial class LunarWindow
    {
        private UIElement BuildManufacturerLogoVisual(string hardwareText, string categoryHint)
        {
            string h = (hardwareText ?? "").ToUpperInvariant();
            Canvas c = new Canvas { Width = 34, Height = 34, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };

            Action<string, double> addBrandLabel = (txt, left) =>
            {
                TextBlock tb = new TextBlock
                {
                    Text = txt,
                    FontSize = txt.Length > 6 ? 5.6 : 6.6,
                    FontWeight = FontWeights.ExtraBold,
                    Foreground = new SolidColorBrush(Color.FromRgb(220, 228, 245))
                };
                Canvas.SetLeft(tb, left);
                Canvas.SetTop(tb, 25.5);
                c.Children.Add(tb);
            };

            // 1. NVIDIA / GEFORCE / RTX / GTX / QUADRO
            if (h.Contains("NVIDIA") || h.Contains("GEFORCE") || h.Contains("RTX") || h.Contains("GTX") || h.Contains("QUADRO"))
            {
                // Official NVIDIA Eye Claw Spiral Vector
                System.Windows.Shapes.Path nvEye = new System.Windows.Shapes.Path
                {
                    Data = Geometry.Parse("M 3,15 C 8,6 22,6 30,15 C 23,23 11,23 6,16 C 10,10 20,10 25,15 C 21,19 13,19 10,15 C 12,13 17,13 19,15"),
                    Stroke = WhiteGrad(),
                    StrokeThickness = 2.1,
                    StrokeStartLineCap = PenLineCap.Round,
                    StrokeEndLineCap = PenLineCap.Round
                };
                nvEye.Effect = new DropShadowEffect { Color = Colors.White, BlurRadius = 8, ShadowDepth = 0, Opacity = 0.5 };
                c.Children.Add(nvEye);
                addBrandLabel("NVIDIA", 4.5);
                return c;
            }

            // 2. AMD / RYZEN / RADEON / THREADRIPPER / EPYC
            if (h.Contains("AMD") || h.Contains("RYZEN") || h.Contains("RADEON") || h.Contains("THREADRIPPER") || h.Contains("ATHLON"))
            {
                System.Windows.Shapes.Path amdArrow = new System.Windows.Shapes.Path
                {
                    Data = Geometry.Parse("M 17,3 L 29,3 L 29,15 L 25,11 L 20,16 L 16,12 L 21,7 Z M 15,13 L 19,17 L 14,22 L 19,22 L 15,25 L 6,25 L 6,16 L 10,12 L 10,17 Z"),
                    Fill = WhiteGrad()
                };
                amdArrow.Effect = new DropShadowEffect { Color = Colors.White, BlurRadius = 8, ShadowDepth = 0, Opacity = 0.45 };
                c.Children.Add(amdArrow);
                addBrandLabel(h.Contains("RADEON") ? "RADEON" : "AMD", h.Contains("RADEON") ? 3.5 : 8.5);
                return c;
            }

            // 3. INTEL / CORE / XEON / ARC / IRIS
            if (h.Contains("INTEL") || h.Contains("CORE I") || h.Contains("CORE(TM)") || h.Contains("XEON") || h.Contains("IRIS") || h.Contains("CELERON") || h.Contains("PENTIUM"))
            {
                Ellipse swirl = new Ellipse { Width = 28, Height = 15, Stroke = WhiteGrad(), StrokeThickness = 1.6 };
                Canvas.SetLeft(swirl, 3);
                Canvas.SetTop(swirl, 5);
                c.Children.Add(swirl);

                TextBlock tb = new TextBlock { Text = "intel", FontSize = 9.0, FontWeight = FontWeights.ExtraBold, Foreground = Brushes.White };
                Canvas.SetLeft(tb, 6.5);
                Canvas.SetTop(tb, 6);
                c.Children.Add(tb);
                addBrandLabel(h.Contains("ARC") ? "INTEL ARC" : "INTEL", h.Contains("ARC") ? 1.5 : 7);
                return c;
            }

            // 4. MSI (Micro-Star International / MAG / MPG / MEG / MS-)
            if (h.Contains("MSI") || h.Contains("MICRO-STAR") || h.Contains("MS-") || h.Contains("B550M GAMING") || h.Contains("TOMAHAWK") || h.Contains("MORTAR"))
            {
                System.Windows.Shapes.Path shield = new System.Windows.Shapes.Path
                {
                    Data = Geometry.Parse("M 17,2 L 28,5.5 L 26,18.5 L 17,24.5 L 8,18.5 L 6,5.5 Z M 13,8 L 21,8 L 19,13 L 22,15 L 14,20 L 16,14 L 12,13 Z"),
                    Stroke = WhiteGrad(),
                    StrokeThickness = 1.5,
                    Fill = new SolidColorBrush(Color.FromArgb(26, 255, 255, 255))
                };
                shield.Effect = new DropShadowEffect { Color = Colors.White, BlurRadius = 8, ShadowDepth = 0, Opacity = 0.45 };
                c.Children.Add(shield);
                addBrandLabel("MSI", 10);
                return c;
            }

            // 5. ASUS / ROG / TUF / PRIME / STRIX / ZEPHYRUS
            if (h.Contains("ASUS") || h.Contains("ROG") || h.Contains("TUF") || h.Contains("STRIX") || h.Contains("ZEPHYRUS") || h.Contains("ASUSTEK"))
            {
                System.Windows.Shapes.Path rogEye = new System.Windows.Shapes.Path
                {
                    Data = Geometry.Parse("M 4,15 L 13,7 L 29,9 L 21,19 Z M 14,13 L 26,11 L 20,16 Z"),
                    Stroke = WhiteGrad(),
                    StrokeThickness = 1.7,
                    Fill = new SolidColorBrush(Color.FromArgb(25, 255, 255, 255))
                };
                rogEye.Effect = new DropShadowEffect { Color = Colors.White, BlurRadius = 8, ShadowDepth = 0, Opacity = 0.45 };
                c.Children.Add(rogEye);
                addBrandLabel(h.Contains("ROG") ? "ASUS ROG" : (h.Contains("TUF") ? "ASUS TUF" : "ASUS"), h.Contains("ROG") || h.Contains("TUF") ? 2 : 8);
                return c;
            }

            // 6. GIGABYTE / AORUS
            if (h.Contains("GIGABYTE") || h.Contains("AORUS"))
            {
                System.Windows.Shapes.Path falcon = new System.Windows.Shapes.Path
                {
                    Data = Geometry.Parse("M 7,14 L 17,4 L 27,8 L 22,13 L 26,15 L 16,23 L 14,17 L 9,18 Z"),
                    Stroke = WhiteGrad(),
                    StrokeThickness = 1.6,
                    Fill = new SolidColorBrush(Color.FromArgb(25, 255, 255, 255))
                };
                falcon.Effect = new DropShadowEffect { Color = Colors.White, BlurRadius = 8, ShadowDepth = 0, Opacity = 0.45 };
                c.Children.Add(falcon);
                addBrandLabel(h.Contains("AORUS") ? "AORUS" : "GIGABYTE", h.Contains("AORUS") ? 6 : 2);
                return c;
            }

            // 7. ASROCK
            if (h.Contains("ASROCK"))
            {
                System.Windows.Shapes.Path asr = new System.Windows.Shapes.Path
                {
                    Data = Geometry.Parse("M 6,21 L 13,6 L 20,21 M 9,16 L 17,16 M 22,6 L 28,6 L 24,13 L 29,21"),
                    Stroke = WhiteGrad(),
                    StrokeThickness = 2.0,
                    StrokeStartLineCap = PenLineCap.Round
                };
                c.Children.Add(asr);
                addBrandLabel("ASROCK", 4.5);
                return c;
            }

            // 8. DELL / ALIENWARE
            if (h.Contains("DELL") || h.Contains("ALIENWARE") || h.Contains("INSPIRON") || h.Contains("LATITUDE") || h.Contains("VOSTRO"))
            {
                if (h.Contains("ALIENWARE"))
                {
                    System.Windows.Shapes.Path alien = new System.Windows.Shapes.Path
                    {
                        Data = Geometry.Parse("M 17,3 C 24,3 26,11 23,18 C 21,22 19,24 17,24 C 15,24 13,22 11,18 C 8,11 10,3 17,3 Z M 11,12 L 15,15 M 23,12 L 19,15"),
                        Stroke = WhiteGrad(),
                        StrokeThickness = 1.6
                    };
                    c.Children.Add(alien);
                    addBrandLabel("ALIENWARE", 1);
                }
                else
                {
                    Ellipse ring = new Ellipse { Width = 22, Height = 22, Stroke = WhiteGrad(), StrokeThickness = 1.7 };
                    Canvas.SetLeft(ring, 6);
                    Canvas.SetTop(ring, 2);
                    c.Children.Add(ring);
                    TextBlock dTxt = new TextBlock { Text = "DELL", FontSize = 7.2, FontWeight = FontWeights.ExtraBold, Foreground = Brushes.White };
                    Canvas.SetLeft(dTxt, 8);
                    Canvas.SetTop(dTxt, 8.5);
                    c.Children.Add(dTxt);
                    addBrandLabel("DELL", 9);
                }
                return c;
            }

            // 9. LENOVO / LEGION / THINKPAD / IDEAPAD
            if (h.Contains("LENOVO") || h.Contains("LEGION") || h.Contains("THINKPAD") || h.Contains("IDEAPAD") || h.Contains("LOQ"))
            {
                System.Windows.Shapes.Path legionY = new System.Windows.Shapes.Path
                {
                    Data = Geometry.Parse("M 17,3 A 10,10 0 1,1 16.9,3 M 11,8 L 17,14 L 23,8 M 17,14 L 17,21"),
                    Stroke = WhiteGrad(),
                    StrokeThickness = 1.8,
                    StrokeStartLineCap = PenLineCap.Round
                };
                c.Children.Add(legionY);
                addBrandLabel(h.Contains("LEGION") ? "LEGION" : "LENOVO", 5.5);
                return c;
            }

            // 10. ACER / NITRO / PREDATOR / ASPIRE
            if (h.Contains("ACER") || h.Contains("NITRO") || h.Contains("PREDATOR") || h.Contains("ASPIRE"))
            {
                System.Windows.Shapes.Path pred = new System.Windows.Shapes.Path
                {
                    Data = Geometry.Parse("M 8,4 L 17,2 L 26,4 L 24,18 L 17,24 L 10,18 Z M 12,9 L 15,13 M 22,9 L 19,13"),
                    Stroke = WhiteGrad(),
                    StrokeThickness = 1.6
                };
                c.Children.Add(pred);
                addBrandLabel(h.Contains("NITRO") ? "NITRO" : (h.Contains("PREDATOR") ? "PREDATOR" : "ACER"), h.Contains("PREDATOR") ? 2 : 8.5);
                return c;
            }

            // 11. HP / OMEN / VICTUS / PAVILION
            if (h.Contains("HEWLETT") || h.Contains("HP ") || h.StartsWith("HP") || h.Contains("OMEN") || h.Contains("VICTUS") || h.Contains("ELITEBOOK"))
            {
                if (h.Contains("OMEN") || h.Contains("VICTUS"))
                {
                    System.Windows.Shapes.Path diamond = new System.Windows.Shapes.Path
                    {
                        Data = Geometry.Parse("M 17,3 L 28,13 L 17,23 L 6,13 Z"),
                        Stroke = WhiteGrad(),
                        StrokeThickness = 1.8
                    };
                    c.Children.Add(diamond);
                    addBrandLabel(h.Contains("OMEN") ? "HP OMEN" : "VICTUS", 5);
                }
                else
                {
                    Ellipse hpCircle = new Ellipse { Width = 22, Height = 22, Stroke = WhiteGrad(), StrokeThickness = 1.7 };
                    Canvas.SetLeft(hpCircle, 6);
                    Canvas.SetTop(hpCircle, 2);
                    c.Children.Add(hpCircle);
                    TextBlock hpTxt = new TextBlock { Text = "hp", FontSize = 10.5, FontWeight = FontWeights.ExtraBold, FontStyle = FontStyles.Italic, Foreground = Brushes.White };
                    Canvas.SetLeft(hpTxt, 11);
                    Canvas.SetTop(hpTxt, 5.5);
                    c.Children.Add(hpTxt);
                    addBrandLabel("HP", 12);
                }
                return c;
            }

            // 12. RAZER / SAMSUNG BOOK / APPLE
            if (h.Contains("RAZER") || h.Contains("BLADE"))
            {
                System.Windows.Shapes.Path rz = new System.Windows.Shapes.Path
                {
                    Data = Geometry.Parse("M 17,4 C 23,8 23,18 17,22 C 11,18 11,8 17,4 M 10,12 C 16,10 22,14 26,20"),
                    Stroke = WhiteGrad(),
                    StrokeThickness = 1.7
                };
                c.Children.Add(rz);
                addBrandLabel("RAZER", 7);
                return c;
            }

            // 13. SEAGATE (ST1000 / ST2000 /ST500 / BARRACUDA / FIRECUDA / IRONWOLF)
            if (h.Contains("ST1000") || h.Contains("ST2000") || h.Contains("ST500") || h.Contains("ST3000") || h.Contains("ST4000") || h.Contains("SEAGATE") || h.Contains("BARRACUDA"))
            {
                System.Windows.Shapes.Path wave1 = new System.Windows.Shapes.Path
                {
                    Data = Geometry.Parse("M 17,3 A 10.5,10.5 0 1,1 7,20 A 7.2,7.2 0 1,0 22,11 A 3.8,3.8 0 1,1 14,16"),
                    Stroke = WhiteGrad(),
                    StrokeThickness = 2.0,
                    StrokeStartLineCap = PenLineCap.Round,
                    StrokeEndLineCap = PenLineCap.Round
                };
                wave1.Effect = new DropShadowEffect { Color = Colors.White, BlurRadius = 7, ShadowDepth = 0, Opacity = 0.45 };
                c.Children.Add(wave1);
                addBrandLabel("SEAGATE", 2.5);
                return c;
            }

            // 14. WESTERN DIGITAL / WD / SANDISK (WDC / WD_BLACK / WD BLUE / SN770 / SN850)
            if (h.Contains("WDC") || h.Contains("WESTERN DIGITAL") || h.Contains("WD ") || h.Contains("WD_") || h.Contains("SN850") || h.Contains("SN770") || h.Contains("SN580") || h.Contains("SANDISK"))
            {
                System.Windows.Shapes.Path wdMark = new System.Windows.Shapes.Path
                {
                    Data = Geometry.Parse("M 4,6 L 8,21 L 12,11 L 16,21 L 20,6 M 22,6 L 28,6 C 31,6 31,21 28,21 L 22,21 Z"),
                    Stroke = WhiteGrad(),
                    StrokeThickness = 1.9,
                    StrokeStartLineCap = PenLineCap.Round,
                    StrokeLineJoin = PenLineJoin.Round
                };
                c.Children.Add(wdMark);
                addBrandLabel(h.Contains("SANDISK") ? "SANDISK" : "WD", h.Contains("SANDISK") ? 3 : 11);
                return c;
            }

            // 15. SAMSUNG (EVO / PRO / 980 / 990 / MZ-)
            if (h.Contains("SAMSUNG") || h.Contains("980 PRO") || h.Contains("990 PRO") || h.Contains("870 EVO") || h.Contains("MZ-"))
            {
                Ellipse samOval = new Ellipse { Width = 28, Height = 13, Stroke = WhiteGrad(), StrokeThickness = 1.6 };
                Canvas.SetLeft(samOval, 3);
                Canvas.SetTop(samOval, 6.5);
                c.Children.Add(samOval);
                TextBlock sTxt = new TextBlock { Text = "SAMSUNG", FontSize = 5.2, FontWeight = FontWeights.ExtraBold, Foreground = Brushes.White };
                Canvas.SetLeft(sTxt, 4.5);
                Canvas.SetTop(sTxt, 10);
                c.Children.Add(sTxt);
                addBrandLabel("SAMSUNG", 2);
                return c;
            }

            // 16. KINGSTON / HYPERX / FURY (SA400 / NV2 / KC3000)
            if (h.Contains("KINGSTON") || h.Contains("HYPERX") || h.Contains("FURY") || h.Contains("SA400") || h.Contains("KC3000") || h.Contains("NV2"))
            {
                System.Windows.Shapes.Path crown = new System.Windows.Shapes.Path
                {
                    Data = Geometry.Parse("M 6,20 L 6,8 L 12,14 L 17,6 L 22,14 L 28,8 L 28,20 Z"),
                    Stroke = WhiteGrad(),
                    StrokeThickness = 1.7,
                    Fill = new SolidColorBrush(Color.FromArgb(26, 255, 255, 255))
                };
                c.Children.Add(crown);
                addBrandLabel(h.Contains("FURY") ? "FURY" : "KINGSTON", h.Contains("FURY") ? 8.5 : 2);
                return c;
            }

            // 17. CORSAIR / VENGEANCE / DOMINATOR / MP600
            if (h.Contains("CORSAIR") || h.Contains("VENGEANCE") || h.Contains("DOMINATOR") || h.Contains("MP600"))
            {
                System.Windows.Shapes.Path sails = new System.Windows.Shapes.Path
                {
                    Data = Geometry.Parse("M 8,21 C 10,13 14,7 22,4 C 19,11 19,16 21,21 Z M 15,22 C 17,15 21,10 28,8 C 25,14 25,18 27,22 Z"),
                    Fill = WhiteGrad()
                };
                sails.Effect = new DropShadowEffect { Color = Colors.White, BlurRadius = 7, ShadowDepth = 0, Opacity = 0.45 };
                c.Children.Add(sails);
                addBrandLabel("CORSAIR", 3);
                return c;
            }

            // 18. CRUCIAL / MICRON / G.SKILL / XPG / ADATA / TEAMGROUP / LEXAR / KINGSPEC (NE-)
            if (h.Contains("CRUCIAL") || h.Contains("MICRON") || h.Contains("G.SKILL") || h.Contains("TRIDENT") ||
                h.Contains("XPG") || h.Contains("ADATA") || h.Contains("LEXAR") || h.Contains("TEAM") ||
                h.Contains("NE-") || h.Contains("KINGSPEC") || h.Contains("NVME") || h.Contains("SSD"))
            {
                string label = h.Contains("CRUCIAL") ? "CRUCIAL"
                             : h.Contains("G.SKILL") || h.Contains("TRIDENT") ? "G.SKILL"
                             : h.Contains("XPG") ? "XPG"
                             : h.Contains("ADATA") ? "ADATA"
                             : h.Contains("LEXAR") ? "LEXAR"
                             : h.Contains("TEAM") ? "T-FORCE"
                             : (h.Contains("NE-") || h.Contains("KINGSPEC")) ? "KINGSPEC"
                             : "NVMe SSD";

                System.Windows.Shapes.Path m2Chip = new System.Windows.Shapes.Path
                {
                    Data = Geometry.Parse("M 4,8 L 26,8 L 30,11 L 30,19 L 26,22 L 4,22 Z M 9,11 L 15,11 L 15,19 L 9,19 Z M 19,11 L 24,11 L 24,19 L 19,19 Z"),
                    Stroke = WhiteGrad(),
                    StrokeThickness = 1.6,
                    Fill = new SolidColorBrush(Color.FromArgb(20, 255, 255, 255))
                };
                m2Chip.Effect = new DropShadowEffect { Color = Colors.White, BlurRadius = 7, ShadowDepth = 0, Opacity = 0.4 };
                c.Children.Add(m2Chip);
                addBrandLabel(label, label.Length > 6 ? 2 : 5.5);
                return c;
            }

            // 19. REALTEK / MEDIATEK / QUALCOMM (AUDIO & NETWORK CHIPS)
            if (h.Contains("REALTEK") || h.Contains("MEDIATEK") || h.Contains("QUALCOMM") || h.Contains("KILLER"))
            {
                string chipBrand = h.Contains("REALTEK") ? "REALTEK"
                                 : h.Contains("MEDIATEK") ? "MEDIATEK"
                                 : "NETWORK";

                System.Windows.Shapes.Path icChip = new System.Windows.Shapes.Path
                {
                    Data = Geometry.Parse("M 9,6 L 25,6 L 25,22 L 9,22 Z M 5,10 L 9,10 M 5,14 L 9,14 M 5,18 L 9,18 M 25,10 L 29,10 M 25,14 L 29,14 M 25,18 L 29,18"),
                    Stroke = WhiteGrad(),
                    StrokeThickness = 1.6
                };
                c.Children.Add(icChip);
                addBrandLabel(chipBrand, 2.5);
                return c;
            }

            // 20. RAM / DDR4 / DDR5 MODULE FALLBACK (SK HYNIX / SAMSUNG / KINGSTON / GENERIC DIMM)
            if (categoryHint == "RAM" || h.Contains("DDR"))
            {
                string ramTag = h.Contains("HYNIX") ? "HYNIX"
                              : h.Contains("DDR5") ? "DDR5"
                              : "DDR4";

                System.Windows.Shapes.Path dimm = new System.Windows.Shapes.Path
                {
                    Data = Geometry.Parse("M 3,8 L 31,8 L 31,20 L 3,20 Z M 7,11 L 11,11 L 11,17 L 7,17 Z M 15,11 L 19,11 L 19,17 L 15,17 Z M 23,11 L 27,11 L 27,17 L 23,17 Z M 6,20 L 6,22 M 12,20 L 12,22 M 22,20 L 22,22 M 28,20 L 28,22"),
                    Stroke = WhiteGrad(),
                    StrokeThickness = 1.5
                };
                dimm.Effect = new DropShadowEffect { Color = Colors.White, BlurRadius = 7, ShadowDepth = 0, Opacity = 0.4 };
                c.Children.Add(dimm);
                addBrandLabel(ramTag, 7.5);
                return c;
            }

            // Dynamic Monogram Crest for any other detected brand
            string cleanWord = new string(h.TakeWhile(ch => char.IsLetterOrDigit(ch)).ToArray());
            if (string.IsNullOrEmpty(cleanWord)) cleanWord = "PC";
            if (cleanWord.Length > 6) cleanWord = cleanWord.Substring(0, 6);

            System.Windows.Shapes.Path hex = new System.Windows.Shapes.Path
            {
                Data = Geometry.Parse("M 17,3 L 28,8 L 28,19 L 17,24 L 6,19 L 6,8 Z"),
                Stroke = WhiteGrad(),
                StrokeThickness = 1.5,
                Fill = new SolidColorBrush(Color.FromArgb(20, 255, 255, 255))
            };
            c.Children.Add(hex);
            addBrandLabel(cleanWord, 5);
            return c;
        }
    }
}