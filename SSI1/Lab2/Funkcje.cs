namespace SSI1
{
    /// <summary>Funkcje przystosowania z lab 2 (do maksymalizacji).</summary>
    public static class Funkcje
    {
        /// <summary>Problem 1D: sin(x/10)*sin(x/200), x w [0; 100], radiany.</summary>
        public static double F1D(double x) => Math.Sin(x / 10.0) * Math.Sin(x / 200.0);

        /// <summary>Problem 2D: x1, x2 w [0; 100].</summary>
        public static double F2D(double x1, double x2) =>
            Math.Sin(x1 * 0.05) + Math.Sin(x2 * 0.05) + 0.4 * Math.Sin(x1 * 0.15) * Math.Sin(x2 * 0.15);

        public static double F2D(double[] x) => F2D(x[0], x[1]);
    }
}
