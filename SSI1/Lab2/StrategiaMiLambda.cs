namespace SSI1
{
    /// <summary>Pula rodzicielska po iteracji (kopie). Osobnik: [x1, x2].</summary>
    public record StanStrategii(int Iteracja, double[][] Rodzice, double[] Oceny);

    public static class StrategiaMiLambda
    {
        /// <param name="mi">Rozmiar puli rodzicielskiej (&gt; 1, sugerowane 4).</param>
        /// <param name="lambda">Rozmiar puli potomnej (znacznie większe od mi, sugerowane 10).</param>
        /// <param name="turniejRozmiar">&gt; 1 i znacznie mniejszy niż mi (sugerowane 2).</param>
        /// <param name="mutacjaPoziom">Sugerowane 100/10 = 10.</param>
        /// <param name="iteracje">Sugerowane 20.</param>
        /// <param name="xMin">Dolny koniec zakresu (0).</param>
        /// <param name="xMax">Górny koniec zakresu (100).</param>
        /// <param name="rng">Generator losowy.</param>
        /// <param name="poIteracji">Iteracja 0 = pula po wylosowaniu, potem po każdej iteracji.</param>
        public static StanStrategii Uruchom(
            int mi, int lambda, int turniejRozmiar, double mutacjaPoziom, int iteracje,
            double xMin, double xMax, Random rng, Action<StanStrategii>? poIteracji = null)
        {
            // 1. rodzice = mi losowych osobników [x1, x2] z [xMin; xMax].
            // 2. Pętla iteracje razy:
            //    2.1 Oceń rodziców (Funkcje.F2D).
            //    2.2 potomkowie = pusta lista.
            //    2.3 Powtórz lambda razy:
            //        - turniej: wylosuj turniejRozmiar osobników z rodziców (losowanie ze zwracaniem jest OK),
            //          wybierz najlepszego wg F2D; remis dowolnie,
            //        - skopiuj go (nowa tablica!) i zmutuj: do x1 i x2 dodaj losową z [-mutacjaPoziom; +mutacjaPoziom],
            //          przytnij do [xMin; xMax].
            //    2.4 Oceń potomków.
            //    2.5 Nowi rodzice = mi najlepszych z (rodzice + potomkowie) (OrderByDescending po F2D, Take(mi)).
            //    Zgłoś stan po iteracji przez poIteracji.
            // 3. Zwróć stan końcowy (najlepszy osobnik = rodzice[0] po sortowaniu).
            // Samokontrola z PDF:
            //   turniejRozmiar=1, mi=4, lambda=1, mutacja=3: tylko mutacja, zmiany chaotyczne,
            //   turniejRozmiar=4, mi=4, lambda=1, mutacja=3: reprodukowany zawsze najlepszy,
            //   turniejRozmiar=2, mi=3, lambda=5, mutacja=3: tylko 1-2 najlepszych osobników przetrwa.
            throw new NotImplementedException("strategia mi+lambda");
        }
    }
}
