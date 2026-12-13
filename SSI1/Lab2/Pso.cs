namespace SSI1
{
    /// <summary>Stan roju po iteracji. Polozenia[j][i]: i-ty atrybut (x1, x2) j-tego osobnika. Kopie tablic.</summary>
    /// <param name="XGlob">Najlepsze dotychczas znalezione rozwiązanie (wspólne dla roju).</param>
    public record StanPso(int Iteracja, double[][] Polozenia, double[] Oceny, double[] XGlob);

    public static class Pso
    {
        /// <param name="n">Liczba osobników (&gt; 1, sugerowane 4).</param>
        /// <param name="rInercji">Wpływ bezwładu, (0;1).</param>
        /// <param name="rGlob">Przyciąganie do optimum globalnego, (0;1).</param>
        /// <param name="rLok">Przyciąganie do optimum lokalnego, (0;1).</param>
        /// <param name="xMin">Dolny koniec zakresu (0).</param>
        /// <param name="xMax">Górny koniec zakresu (100).</param>
        /// <param name="iteracje">Liczba iteracji (sugerowane 30).</param>
        /// <param name="rng">Generator losowy.</param>
        /// <param name="poIteracji">Iteracja 0 = populacja po wylosowaniu, potem po każdej iteracji pętli.</param>
        public static StanPso Uruchom(
            int n, double rInercji, double rGlob, double rLok,
            double xMin, double xMax, int iteracje, Random rng,
            Action<StanPso>? poIteracji = null)
        {
            var xLok = new double[n][];
            var x = new double[n][];
            for (int j = 0; j < n; j++)
            {
                xLok[j] = new double[2];
                x[j] = new double[2];
                for (int i = 0; i < 2; i++)
                {
                    xLok[j][i] = xMin + rng.NextDouble() * (xMax - xMin);
                    x[j][i] = xLok[j][i];
                }
            }

            var V = new double[n][];
            for (int j = 0; j < n; j++)
            {
                V[j] = new double[2];
            }

            var oceny = x.Select(Funkcje.F2D).ToArray();
            var xGlob = x[Array.IndexOf(oceny, oceny.Max())].ToArray();
            var ocenaGlob = oceny.Max();
            var stan = new StanPso(0, x.Select(o => o.ToArray()).ToArray(), oceny, xGlob);
            poIteracji?.Invoke(stan);

            for (int iter = 1; iter <= iteracje; iter++)
            {
                oceny = x.Select(Funkcje.F2D).ToArray();

                var najlepszaOcena = oceny.Max();
                if (najlepszaOcena > ocenaGlob)
                {
                    ocenaGlob = najlepszaOcena;
                    xGlob = x[Array.IndexOf(oceny, najlepszaOcena)].ToArray();
                }

                for (int j = 0; j < n; j++)
                {
                    if (oceny[j] > Funkcje.F2D(xLok[j]))
                    {
                        xLok[j] = x[j].ToArray();
                    }


                    var rndGlob = rng.NextDouble();
                    var rndLok = rng.NextDouble();
                    for (int k = 0; k < 2; k++)
                    {
                        V[j][k] = V[j][k] * rInercji + (xGlob[k] - x[j][k]) * rGlob * rndGlob + (xLok[j][k] - x[j][k]) * rLok * rndLok;
                        x[j][k] = Math.Clamp(x[j][k] + V[j][k], xMin, xMax);
                    }
                }

                oceny = x.Select(Funkcje.F2D).ToArray();
                stan = new StanPso(iter, x.Select(o => o.ToArray()).ToArray(), oceny, xGlob.ToArray());
                poIteracji?.Invoke(stan);
            }

            return stan;
        }
    }
}
