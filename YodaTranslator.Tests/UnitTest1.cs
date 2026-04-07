using YodaTraducteur;

namespace YodaTranslator.Tests
{
    public class UnitTest1
    {
        private readonly Traducteur _traducteur = new Traducteur();

        [Fact]
        public void Test_PhaseSimple()
        {
            string entree = "La confiance en toi, cultiver tu dois.";
            string attendu = "Tu dois cultiver la confiance en toi.";

            string resultat = _traducteur.Traduire(entree);

            Assert.Equal(attendu, resultat);
        }

        [Fact]
        public void Test_PhaseComplexe()
        {
            string entree = "Craindre l'échec, tu ne dois; apprendre, il te fera.";
            string attendu = "Tu ne dois craindre l'échec, il te fera apprendre.";

            string resultat = _traducteur.Traduire(entree);

            Assert.Equal(attendu, resultat);
        }

        [Fact]
        public void Test_PhaseNormale_PasDeTraduction ()
        {
            string entree = "Ils sont trop choupi ces Ewoks.";
            string attendu = "Ils sont trop choupi ces Ewoks.";

            string resultat = _traducteur.Traduire(entree);

            Assert.Equal(attendu, resultat);
        }

        [Fact]
        public void Test_PhraseDarkVador_LanceException()
        {
            string entree = "Ssshh‑haaah... Viens du côté obscur, Ssshh‑haaah... Nous avons des cookies";

            Assert.Throws<ForceObscureDetecteeException>(() => _traducteur.Traduire(entree));
        }

        [Fact]
        public void TestBonus_EntreeVide_RetourneVide()
        {
            Assert.Equal(string.Empty, _traducteur.Traduire(string.Empty));
        }

        [Fact]
        public void TestBonus_EntreNull_RetourneNull()
        {
            Assert.Null(_traducteur.Traduire(null!));
        }

    }

}

