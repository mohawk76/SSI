namespace SSI1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            var zakladki = new TabControl { Dock = DockStyle.Fill };
            zakladki.TabPages.Add(NowaZakladka("Lab 1 - grupowanie", new Lab1Control()));
            zakladki.TabPages.Add(NowaZakladka("Lab 2 - ewolucyjne", new Lab2Control()));
            Controls.Add(zakladki);
        }

        private static TabPage NowaZakladka(string nazwa, Control zawartosc)
        {
            zawartosc.Dock = DockStyle.Fill;
            var strona = new TabPage(nazwa);
            strona.Controls.Add(zawartosc);
            return strona;
        }
    }
}
