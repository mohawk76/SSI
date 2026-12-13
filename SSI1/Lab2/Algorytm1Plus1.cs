namespace SSI1
{
    /// <summary>Stan po iteracji (0 = stan początkowy, przed pętlą). X to x, nie xpot.</summary>
    public record Stan1Plus1(int Iteracja, double X, double Y, double Rozrzut);

    public static class Algorytm1Plus1
    {
        /// <param name="x0Min">Dolny koniec zakresu losowania punktu startowego (scenariusze 1-2: xMin, scenariusz 3: 15).</param>
        /// <param name="x0Max">Górny koniec zakresu losowania punktu startowego (scenariusze 1-2: xMax, scenariusz 3: 35).</param>
        /// <param name="rozrzut">Początkowy rozrzut (raport: 10, w scenariuszu 3: 5).</param>
        /// <param name="wspPrzyrostu">Np. 1.1.</param>
        /// <param name="lIteracji">Np. 100.</param>
        /// <param name="xMin">Dolny koniec zakresu zmienności (0).</param>
        /// <param name="xMax">Górny koniec zakresu zmienności (100).</param>
        /// <param name="rng">Generator losowy (stałe ziarno = powtarzalny raport).</param>
        /// <param name="poIteracji">Wywołaj dla iteracji 0 (po obliczeniu y startowego) i po każdej iteracji pętli.</param>
        public static Stan1Plus1 Uruchom(
            double x0Min, double x0Max, double rozrzut, double wspPrzyrostu, int lIteracji,
            double xMin, double xMax, Random rng, Action<Stan1Plus1>? poIteracji = null)
        {
            // 1. x0 = losowa z [x0Min; x0Max] (x0Min + rng.NextDouble() * (x0Max - x0Min)); x = x0, y = Funkcje.F1D(x). Zgłoś stan iteracji 0 przez poIteracji.
            var x0 = x0Min + rng.NextDouble() * (x0Max - x0Min);
            var y0 = Funkcje.F1D(x0);
            poIteracji?.Invoke(new Stan1Plus1(0, x0, y0, rozrzut));

            // 2. Pętla lIteracji razy:
            //    a) xpot = x + losowa z [-rozrzut; +rozrzut]
            //       (rng.NextDouble() daje [0;1), więc: (2 * rng.NextDouble() - 1) * rozrzut).
            //    b) Jeśli xpot wyszło poza [xMin; xMax], popraw je wybraną metodą
            //       (np. obcięcie Math.Clamp albo odbicie od brzegu). Opisz wybór w raporcie.
            //    c) ypot = Funkcje.F1D(xpot).
            //    d) ypot >= y: x = xpot; y = ypot; rozrzut *= wspPrzyrostu.
            //       ypot <  y: rozrzut /= wspPrzyrostu (x i y bez zmian).
            //    e) Zgłoś stan (numer iteracji od 1, x, y, rozrzut) przez poIteracji.
            // 3. Zwróć stan końcowy.
            for(int i = 1; i <= lIteracji; i++)
            {
                var xpot = x0 + (2 * rng.NextDouble() - 1) * rozrzut;
                xpot = Math.Clamp(xpot, xMin, xMax);

                var ypot = Funkcje.F1D(xpot);
                if (ypot >= y0)
                {
                    x0 = xpot;
                    y0 = ypot;
                    rozrzut *= wspPrzyrostu;
                }
                else
                {
                    rozrzut /= wspPrzyrostu;
                }

                poIteracji?.Invoke(new Stan1Plus1(i, x0, y0, rozrzut));
            }

            return new Stan1Plus1(lIteracji, x0, y0, rozrzut);
        }
    }
}
