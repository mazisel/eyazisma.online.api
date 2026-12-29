using System.Collections.Generic;
using eyazisma.online.api.Classes;
using eyazisma.online.api.Enums;
using eyazisma.online.api.Extensions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace eyazisma.online.api.test
{
    [TestClass]
    public class IletisimBilgisiTests
    {
        private static IletisimBilgisi GecerliIletisim()
        {
            return new IletisimBilgisi
            {
                Telefon = "+903120000000",
                Faks = "+903120000001",
                EPosta = "posta@example.org",
                WebAdresi = "https://example.org",
                KepAdresi = "test@hs01.kep.tr",
                Adres = new MetinTip { DilID = "TR", Deger = "Örnek Adres" },
                Il = new IsimTip { DilID = "TR", Deger = "Ankara" },
                Ilce = new IsimTip { DilID = "TR", Deger = "Çankaya" },
                Ulke = new IsimTip { DilID = "TR", Deger = "Türkiye" }
            };
        }

        [DataTestMethod]
        [DataRow(PaketVersiyonTuru.Versiyon1X)]
        [DataRow(PaketVersiyonTuru.Versiyon2X)]
        public void Dogrula_GecerliAlanlarIcinUyariVermez(PaketVersiyonTuru surum)
        {
            var iletisim = GecerliIletisim();
            if (surum == PaketVersiyonTuru.Versiyon1X)
                iletisim.KepAdresi = null;

            var hatalar = new List<DogrulamaHatasi>();
            Assert.IsTrue(iletisim.Dogrula(surum, ref hatalar));
            Assert.AreEqual(0, hatalar.Count);
        }

        [DataTestMethod]
        [DataRow(PaketVersiyonTuru.Versiyon1X, nameof(IletisimBilgisi.Telefon))]
        [DataRow(PaketVersiyonTuru.Versiyon1X, nameof(IletisimBilgisi.Faks))]
        [DataRow(PaketVersiyonTuru.Versiyon1X, nameof(IletisimBilgisi.EPosta))]
        [DataRow(PaketVersiyonTuru.Versiyon1X, nameof(IletisimBilgisi.WebAdresi))]
        [DataRow(PaketVersiyonTuru.Versiyon2X, nameof(IletisimBilgisi.Telefon))]
        [DataRow(PaketVersiyonTuru.Versiyon2X, nameof(IletisimBilgisi.Faks))]
        [DataRow(PaketVersiyonTuru.Versiyon2X, nameof(IletisimBilgisi.EPosta))]
        [DataRow(PaketVersiyonTuru.Versiyon2X, nameof(IletisimBilgisi.WebAdresi))]
        [DataRow(PaketVersiyonTuru.Versiyon2X, nameof(IletisimBilgisi.KepAdresi))]
        public void Dogrula_YalnizcaEksikVeyaGecersizAlaniBildirir(PaketVersiyonTuru surum, string alan)
        {
            foreach (var deger in new[] { null, "", "   ", "gecersiz" })
            {
                var iletisim = GecerliIletisim();
                typeof(IletisimBilgisi).GetProperty(alan).SetValue(iletisim, deger);
                var hatalar = new List<DogrulamaHatasi>();

                Assert.IsFalse(iletisim.Dogrula(surum, ref hatalar));
                Assert.AreEqual(1, hatalar.Count);
                var bos = string.IsNullOrWhiteSpace(deger);
                var beklenenTur = bos || alan == nameof(IletisimBilgisi.Faks)
                    ? DogrulamaHataTuru.Uyari
                    : DogrulamaHataTuru.Onemli;
                Assert.AreEqual(beklenenTur, hatalar[0].HataTuru);
                Assert.AreEqual(alan + (bos ? " alanı boş olmamalıdır." : " alanı formatı uygun değildir."),
                    hatalar[0].Hata);
            }
        }
    }
}
