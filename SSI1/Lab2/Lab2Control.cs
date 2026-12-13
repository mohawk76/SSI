using System.Globalization;
using System.Text;

namespace SSI1
{
    /// <summary>Zakładka lab 2: algorytmy ewolucyjne (1+1, PSO, strategia mi+lambda).</summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public class Lab2Control : LabControlBase
    {
        private const int Ziarno = 2005;
        private const double XMin = 0, XMax = 100;

        /// <summary>Domyślny czas jednej klatki (iteracji) animacji; zmienia się suwakiem w zakładce.</summary>
        private const int DomyslneOpoznienieKlatkiMs = 1500;

        // Animacja (1+1, PSO, strategia): algorytm liczy się z góry, a timer rysuje kolejne klatki co czas z suwaka.
        private readonly System.Windows.Forms.Timer _animacja = new() { Interval = DomyslneOpoznienieKlatkiMs };
        private List<Action> _klatki = [];
        private int _nrKlatki;

        public Lab2Control()
        {
            _animacja.Tick += (_, _) => Uruchom(PokazNastepnaKlatke);
            DodajKontrolke(StworzSuwakSzybkosci());

            DodajAkcje("1+1 scenariusz 1", () => Scen1Plus1(1));
            DodajAkcje("1+1 scenariusz 2", () => Scen1Plus1(2));
            DodajAkcje("1+1 scenariusz 3", () => Scen1Plus1(3));
            DodajAkcje("Raport 1+1 (3 scenariusze, same PNG)", Raport1Plus1);
            DodajAkcje("PSO scenariusz 1 (N=4, rGlob=1, bezwład 0)", () => ScenPso(1));
            DodajAkcje("PSO scenariusz 2 (N=4, rGlob=1, bezwład 0.7)", () => ScenPso(2));
            DodajAkcje("PSO scenariusz 3 (N=20, rLok=0.8, rGlob=0.05)", () => ScenPso(3));
            DodajAkcje("Raport strategia mi+lambda (mi=4, lambda=10, 20 iteracji)", RaportStrategia);
            PrzyZaladowaniu(RysujTloFunkcji);
        }

        /// <summary>Suwak czasu klatki animacji (100-3000 ms) dla wszystkich przycisków. Działa też w trakcie animacji.</summary>
        private Control StworzSuwakSzybkosci()
        {
            var etykieta = new Label { Dock = DockStyle.Top, Height = 20 };
            var suwak = new TrackBar
            {
                Dock = DockStyle.Fill, Minimum = 100, Maximum = 3000,
                TickFrequency = 500, SmallChange = 100, LargeChange = 500,
                Value = DomyslneOpoznienieKlatkiMs
            };
            void Zastosuj()
            {
                _animacja.Interval = suwak.Value;
                etykieta.Text = $"Czas jednej klatki (iteracji): {suwak.Value} ms (większy = wolniej)";
            }
            suwak.ValueChanged += (_, _) => Zastosuj();
            Zastosuj();

            var panel = new Panel { Height = 60 };
            panel.Controls.Add(suwak);   // Fill najpierw, potem etykieta Top
            panel.Controls.Add(etykieta);
            return panel;
        }

        /// <summary>Przycisk, który przed akcją zatrzymuje trwającą animację (żeby nie rysowała po wykresie innej akcji).</summary>
        private void DodajAkcje(string tekst, Action akcja) =>
            DodajPrzycisk(tekst, () => { _animacja.Stop(); akcja(); });

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _animacja.Dispose();
            base.Dispose(disposing);
        }

        // ---------- Raport 1+1 ----------

        /// <summary>
        /// Scenariusz 1: x0 losowy, rozrzut 10, x i y na początku i po 5, 10, 15 iteracjach.
        /// Scenariusz 2: inny x0 losowy, rozrzut 10, y i rozrzut na początku i po kolejnych 20 krokach.
        /// Scenariusz 3: x0 z [15;35], rozrzut 5, x i y na początku i po kolejnych 20 krokach.
        /// </summary>
        private void Raport1Plus1()
        {
            var sb = new StringBuilder();
            var rng = new Random(Ziarno);
            var klatki = new List<Action>(); // animacja: scenariusze 1, 2 i 3 jeden po drugim

            Scenariusz1Plus1(sb, "Scenariusz 1: x0 losowy, rozrzut=10", x0Min: XMin, x0Max: XMax,
                rozrzut: 10, iteracjeDoPokazania: [0, 5, 10, 15], rng, "raport1plus1_sc1.png", klatki);
            Scenariusz1Plus1(sb, "Scenariusz 2: inny x0 losowy, rozrzut=10", x0Min: XMin, x0Max: XMax,
                rozrzut: 10, iteracjeDoPokazania: Enumerable.Range(0, 21).ToArray(), rng, "raport1plus1_sc2.png", klatki);
            Scenariusz1Plus1(sb, "Scenariusz 3: x0 z [15;35], rozrzut=5", x0Min: 15, x0Max: 35,
                rozrzut: 5, iteracjeDoPokazania: Enumerable.Range(0, 21).ToArray(), rng, "raport1plus1_sc3.png", klatki);

            Raport = sb.ToString();
            Odtwarzaj(klatki);
        }

        private void Scen1Plus1(int nr)
        {
            var sb = new StringBuilder();
            var rng = new Random(Ziarno + nr); // własne ziarno: wynik nie zależy od kolejności klikania
            var klatki = new List<Action>();

            switch (nr)
            {
                case 1:
                    Scenariusz1Plus1(sb, "Scenariusz 1: x0 losowy, rozrzut=10", XMin, XMax, 10,
                        [0, 5, 10, 15], rng, "raport1plus1_sc1.png", klatki);
                    break;
                case 2:
                    Scenariusz1Plus1(sb, "Scenariusz 2: inny x0 losowy, rozrzut=10", XMin, XMax, 10,
                        Enumerable.Range(0, 21).ToArray(), rng, "raport1plus1_sc2.png", klatki);
                    break;
                default:
                    Scenariusz1Plus1(sb, "Scenariusz 3: x0 z [15;35], rozrzut=5", 15, 35, 5,
                        Enumerable.Range(0, 21).ToArray(), rng, "raport1plus1_sc3.png", klatki);
                    break;
            }
            Raport = sb.ToString();
            Odtwarzaj(klatki);
        }

        /// <summary>Uruchamia 1+1, wypisuje raport i zapisuje PNG. Do <paramref name="klatki"/> dodaje po jednej klatce
        /// na iterację 0..max(iteracjeDoPokazania): wykres z punktami do tej iteracji włącznie.</summary>
        private void Scenariusz1Plus1(StringBuilder sb, string tytul, double x0Min, double x0Max, double rozrzut,
            int[] iteracjeDoPokazania, Random rng, string plikPng, List<Action> klatki)
        {
            var stany = new List<Stan1Plus1>();
            Algorytm1Plus1.Uruchom(x0Min, x0Max, rozrzut, wspPrzyrostu: 1.1, lIteracji: 100, XMin, XMax, rng, stany.Add);

            sb.AppendLine(tytul);
            sb.AppendLine("iter        x        y   rozrzut");
            foreach (var s in stany.Where(s => iteracjeDoPokazania.Contains(s.Iteracja)))
                sb.AppendLine($"{s.Iteracja,4} {L(s.X),8} {L(s.Y),8} {L(s.Rozrzut),9}");
            sb.AppendLine();

            RysujTrajektorie1D(stany, tytul, plikPng);

            for (int k = 0; k <= iteracjeDoPokazania.Max(); k++)
            {
                var doIteracji = k; // własna kopia dla domknięcia
                klatki.Add(() => RysujTrajektorie1D(stany.Where(s => s.Iteracja <= doIteracji).ToList(),
                    $"{tytul}, iteracja {doIteracji}", null));
            }
        }

        // ---------- Animacja ----------

        /// <summary>Pokazuje pierwszą klatkę od razu, a kolejne co czas z suwaka. Ostatnia klatka zostaje na ekranie.</summary>
        private void Odtwarzaj(List<Action> klatki)
        {
            _klatki = klatki;
            _nrKlatki = 0;
            PokazNastepnaKlatke();
            if (_nrKlatki < _klatki.Count)
                _animacja.Start();
        }

        private void PokazNastepnaKlatke()
        {
            if (_nrKlatki >= _klatki.Count)
            {
                _animacja.Stop();
                return;
            }
            _klatki[_nrKlatki++]();
        }

        // ---------- PSO ----------

        /// <summary>
        /// Scenariusz 1: N=4, rGlob=1, rInercji=0, rLok=0: najlepszy i najgorszy punkt przed ewolucją i po 5 iteracjach.
        /// Scenariusz 2: to samo z rInercji=0.7 i TYMI SAMYMI punktami startowymi (to samo ziarno generatora, niezależnie od kolejności klikania).
        /// Scenariusz 3: rGlob=0.05, rInercji=0, rLok=0.8, N=20: wykresy po wylosowaniu, po 3 i po 13 iteracjach.
        /// Raport i PNG-i powstają od razu, potem animacja pokazuje wszystkie iteracje ze śladami ruchu osobników.
        /// </summary>
        private void ScenPso(int nr)
        {
            var sb = new StringBuilder();
            var stany = new List<StanPso>();
            var tytul = ScenariuszPso(sb, nr, stany);
            Raport = sb.ToString();

            var ostatnia = stany[^1].Iteracja;
            var klatki = Enumerable.Range(0, stany.Count).Select(k => (Action)(() =>
                RysujPunkty2D(stany[k].Polozenia, $"{tytul}, iteracja {stany[k].Iteracja}/{ostatnia}", null,
                    stany[k].XGlob, stany.Take(k + 1).Select(s => s.Polozenia).ToList()))).ToList();
            Odtwarzaj(klatki);
        }

        /// <summary>Uruchamia scenariusz PSO, zapisuje raport i PNG-i, a stany wszystkich iteracji dodaje do <paramref name="stany"/>.
        /// Zwraca tytuł scenariusza.</summary>
        private string ScenariuszPso(StringBuilder sb, int nr, List<StanPso> stany)
        {
            if (nr is 1 or 2)
            {
                var rInercji = nr == 1 ? 0.0 : 0.7;
                var tytul = $"PSO {nr}: N=4, rGlob=1, rInercji={rInercji.ToString(CultureInfo.InvariantCulture)}, rLok=0";
                sb.AppendLine(tytul);
                Pso.Uruchom(4, rInercji, rGlob: 1, rLok: 0, XMin, XMax, iteracje: 5, new Random(Ziarno), stan =>
                {
                    stany.Add(stan);
                    if (stan.Iteracja is 0 or 5)
                    {
                        int best = Array.IndexOf(stan.Oceny, stan.Oceny.Max());
                        int worst = Array.IndexOf(stan.Oceny, stan.Oceny.Min());
                        sb.AppendLine($"  iter {stan.Iteracja}: najlepszy ({L(stan.Polozenia[best][0])}, {L(stan.Polozenia[best][1])}) F={L(stan.Oceny[best])}; " +
                                      $"najgorszy ({L(stan.Polozenia[worst][0])}, {L(stan.Polozenia[worst][1])}) F={L(stan.Oceny[worst])}");
                        RysujPunkty2D(stan.Polozenia, $"{tytul}, iteracja {stan.Iteracja}", $"raportpso{nr}_iter{stan.Iteracja}.png");
                    }
                });
                sb.AppendLine();
                return tytul;
            }
            else
            {
                const string t3 = "PSO 3: N=20, rGlob=0.05, rInercji=0, rLok=0.8";
                sb.AppendLine(t3 + " (wykresy PNG: iteracje 0, 3, 13)");
                Pso.Uruchom(20, 0, 0.05, 0.8, XMin, XMax, iteracje: 13, new Random(Ziarno), stan =>
                {
                    stany.Add(stan);
                    if (stan.Iteracja is 0 or 3 or 13)
                        RysujPunkty2D(stan.Polozenia, $"{t3}, iteracja {stan.Iteracja}", $"raportpso3_iter{stan.Iteracja}.png");
                });
                return t3;
            }
        }

        // ---------- Raport strategia mi+lambda ----------

        private void RaportStrategia()
        {
            var sb = new StringBuilder();
            const string tytul = "Strategia mi+lambda: mi=4, lambda=10, turniej=2, mutacja=10";
            sb.AppendLine(tytul);
            sb.AppendLine("iter   najlepszy x1       x2        F");

            var stany = new List<StanStrategii>();
            var stan = StrategiaMiLambda.Uruchom(4, 10, turniejRozmiar: 2, mutacjaPoziom: 10, iteracje: 20,
                XMin, XMax, new Random(Ziarno), s =>
                {
                    stany.Add(s);
                    int best = Array.IndexOf(s.Oceny, s.Oceny.Max());
                    sb.AppendLine($"{s.Iteracja,4} {L(s.Rodzice[best][0]),14} {L(s.Rodzice[best][1]),9} {L(s.Oceny[best]),8}");
                });

            RysujPunkty2D(stan.Rodzice, $"{tytul}, stan końcowy", "raport_strategia_koniec.png");
            Raport = sb.ToString();

            var klatki = stany.Select(s => (Action)(() =>
                RysujPunkty2D(s.Rodzice, $"{tytul}, iteracja {s.Iteracja}/{stan.Iteracja}", null))).ToList();
            Odtwarzaj(klatki);
        }

        // ---------- Wykresy ----------

        private void RysujTloFunkcji()
        {
            RysujPunkty2D([], "Funkcja F(x1, x2)", null);
        }

        /// <summary>Wykres 1D: krzywa funkcji dla całego zakresu + punkty kolejnych iteracji.</summary>
        private void RysujTrajektorie1D(List<Stan1Plus1> stany, string tytul, string? plikPng)
        {
            var plot = Wykres.Plot;
            plot.Clear();

            var xs = Enumerable.Range(0, 1001).Select(i => XMin + (XMax - XMin) * i / 1000.0).ToArray();
            var krzywa = plot.Add.Scatter(xs, xs.Select(Funkcje.F1D).ToArray());
            krzywa.MarkerSize = 0;
            krzywa.LineWidth = 1;
            krzywa.Color = ScottPlot.Color.FromHex("#0072BD");
            krzywa.LegendText = "sin(x/10)*sin(x/200)";

            var punkty = plot.Add.Scatter(stany.Select(s => s.X).ToArray(), stany.Select(s => s.Y).ToArray());
            punkty.LineStyle = ScottPlot.LineStyle.None;
            punkty.MarkerShape = ScottPlot.MarkerShape.FilledCircle;
            punkty.MarkerSize = 6;
            punkty.Color = ScottPlot.Colors.Red;
            punkty.LegendText = "Kolejne x (po każdej iteracji)";

            plot.Title(tytul);
            plot.XLabel("x");
            plot.Grid.IsVisible = false;
            plot.Axes.SetLimits(XMin, XMax, -0.4, 0.4);
            plot.ShowLegend(ScottPlot.Alignment.UpperRight);
            OdswiezIZapisz(plikPng);
        }

        /// <summary>Wykres 2D: mapa F(x1, x2) w tle + osobniki jako punkty.</summary>
        private void RysujPunkty2D(double[][] punkty, string tytul, string? plikPng, double[]? xGlob = null,
            List<double[][]>? slady = null)
        {
            var plot = Wykres.Plot;
            plot.Clear();

            var dane = new double[101, 101]; // [x2, x1]
            for (int a = 0; a <= 100; a++)
                for (int b = 0; b <= 100; b++)
                    dane[a, b] = Funkcje.F2D(b, a);
            var mapa = plot.Add.Heatmap(dane);
            mapa.Extent = new ScottPlot.CoordinateRect(0, 101, 0, 101);

            // Ślady (animacja PSO): linia każdego osobnika przez jego położenia ze wszystkich dotychczasowych iteracji.
            if (slady is { Count: > 1 })
            {
                for (int j = 0; j < punkty.Length; j++)
                {
                    var sciezka = plot.Add.Scatter(slady.Select(p => p[j][0]).ToArray(), slady.Select(p => p[j][1]).ToArray());
                    sciezka.LineWidth = 1;
                    sciezka.MarkerSize = 3;
                    sciezka.Color = ScottPlot.Colors.White.WithAlpha(0.7);
                }
            }

            if (punkty.Length > 0)
            {
                var serie = plot.Add.Scatter(punkty.Select(p => p[0]).ToArray(), punkty.Select(p => p[1]).ToArray());
                serie.LineStyle = ScottPlot.LineStyle.None;
                serie.MarkerShape = ScottPlot.MarkerShape.FilledCircle;
                serie.MarkerSize = 9;
                serie.Color = ScottPlot.Colors.Red;
            }

            if (xGlob is not null) // najlepsze dotychczasowe rozwiązanie roju (tylko w animacji PSO)
            {
                var glob = plot.Add.Scatter(new[] { xGlob[0] }, new[] { xGlob[1] });
                glob.LineStyle = ScottPlot.LineStyle.None;
                glob.MarkerShape = ScottPlot.MarkerShape.FilledDiamond;
                glob.MarkerSize = 14;
                glob.Color = ScottPlot.Colors.White;
            }

            plot.Title(tytul);
            plot.XLabel("x1");
            plot.YLabel("x2");
            OdswiezIZapisz(plikPng);
        }
    }
}
