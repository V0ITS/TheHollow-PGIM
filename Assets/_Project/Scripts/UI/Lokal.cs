using System.Globalization;

namespace TheHollowBelow.UI
{
    // Indonesian presentation helpers: dates use Indonesian day/month names; proper nouns stay untranslated.
    public static class Lokal
    {
        public static readonly CultureInfo Id = Make();
        private static CultureInfo Make()
        {
            try { return CultureInfo.GetCultureInfo("id-ID"); }
            catch (CultureNotFoundException) { return CultureInfo.InvariantCulture; }
        }
    }
}
