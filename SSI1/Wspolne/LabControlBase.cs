using System.Diagnostics;
using System.Globalization;

namespace SSI1
{
    /// <summary>
    /// Wspólna baza zakładek labów: po lewej przyciski i tekst raportu, po prawej wykres.
    /// Zapewnia też jednolitą obsługę błędów (<see cref="Uruchom"/>) i zapis wykresów do PNG.
    /// </summary>
    [System.ComponentModel.DesignerCategory("Code")]
    public abstract class LabControlBase : UserControl
    {
        protected static readonly string KatalogWykresow =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wykresy");

        protected ScottPlot.WinForms.FormsPlot Wykres { get; } = new() { Dock = DockStyle.Fill };

        private readonly Panel _panelLewy = new() { Dock = DockStyle.Left, Width = 620, Padding = new Padding(6) };
        private readonly TextBox _txtRaport = new()
        {
            Dock = DockStyle.Fill, Font = new Font("Consolas", 9F), Multiline = true,
            ReadOnly = true, ScrollBars = ScrollBars.Both, WordWrap = false
        };

        protected LabControlBase()
        {
            _panelLewy.Controls.Add(_txtRaport); // indeks 0: element Fill musi być pierwszy
            Controls.Add(Wykres);
            Controls.Add(_panelLewy);
        }

        /// <summary>Tekst w polu raportu.</summary>
        protected string Raport
        {
            get => _txtRaport.Text;
            set => _txtRaport.Text = value;
        }

        /// <summary>Dodaje przycisk pod poprzednimi; kliknięcie idzie przez <see cref="Uruchom"/>.</summary>
        protected void DodajPrzycisk(string tekst, Action akcja)
        {
            var b = new Button { Dock = DockStyle.Top, Height = 40, Text = tekst };
            b.Click += (_, _) => Uruchom(akcja);
            _panelLewy.Controls.Add(b);
            _panelLewy.Controls.SetChildIndex(b, 1); // wcześniej dodane przyciski zostają wyżej
        }

        /// <summary>Dodaje dowolną kontrolkę (np. suwak) pod poprzednimi, w tej samej kolumnie co przyciski.</summary>
        protected void DodajKontrolke(Control kontrolka)
        {
            kontrolka.Dock = DockStyle.Top;
            _panelLewy.Controls.Add(kontrolka);
            _panelLewy.Controls.SetChildIndex(kontrolka, 1);
        }

        /// <summary>Akcja przy załadowaniu zakładki, z tą samą obsługą błędów co przyciski.</summary>
        protected void PrzyZaladowaniu(Action akcja) => Load += (_, _) => Uruchom(akcja);

        /// <summary>Zgłoś, gdy akcja nie ma wymaganych danych wejściowych (pokazywane jako ostrzeżenie).</summary>
        protected static InvalidOperationException BrakDanych(string opis) => new(opis);

        /// <summary>
        /// Jednolita obsługa błędów dla wszystkich akcji w zakładkach:
        /// NotImplementedException = informacja (algorytm jeszcze nie napisany),
        /// InvalidOperationException = ostrzeżenie (brak danych, zły stan),
        /// FileNotFoundException/IOException = błąd pliku, reszta = błąd z typem wyjątku.
        /// </summary>
        protected void Uruchom(Action akcja)
        {
            try
            {
                akcja();
            }
            catch (NotImplementedException ex)
            {
                Pokaz($"Jeszcze nie zaimplementowane: {ex.Message}", "Do zrobienia", MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                Pokaz(ex.Message, "Nie można uruchomić", MessageBoxIcon.Warning);
            }
            catch (IOException ex)
            {
                Pokaz($"Błąd pliku: {ex.Message}", "Błąd pliku", MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                Pokaz($"Nieoczekiwany błąd ({ex.GetType().Name}): {ex.Message}", "Błąd", MessageBoxIcon.Error);
            }
        }

        private static void Pokaz(string tekst, string tytul, MessageBoxIcon ikona) =>
            MessageBox.Show(tekst, tytul, MessageBoxButtons.OK, ikona);

        /// <summary>Odświeża wykres i, jeśli podano nazwę, zapisuje go do katalogu "wykresy" obok exe.</summary>
        protected void OdswiezIZapisz(string? plikPng)
        {
            Wykres.Refresh();
            if (plikPng is null)
                return;
            Directory.CreateDirectory(KatalogWykresow);
            Wykres.Plot.SavePng(Path.Combine(KatalogWykresow, plikPng), 1000, 800);
        }

        /// <summary>Liczba z 4 miejscami po przecinku, niezależnie od ustawień regionalnych.</summary>
        protected static string L(double v) => v.ToString("F4", CultureInfo.InvariantCulture);
    }
}
