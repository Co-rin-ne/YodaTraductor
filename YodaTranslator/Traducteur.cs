namespace YodaTraducteur
{
    public class ForceObscureDetecteeException : Exception
    {
    public ForceObscureDetecteeException(string message) : base(message) { }
    }
    public class Traducteur
    {
        public string CapitalizeFirstChar(string texte)
        {
            if (string.IsNullOrEmpty(texte))
                return texte;
            return char.ToUpper(texte[0]) + texte.Substring(1);
        }
        public string Traduire(string entree)
        {
            if (string.IsNullOrEmpty(entree))
            return entree;

            if (entree.ToLower().Contains("ssshh"))
                throw new ForceObscureDetecteeException("Tu as invoqué la Force obscure !");

            if (!entree.Contains(" tu") && !entree.Contains(" il"))
                return entree;

            string[] morceaux = entree.TrimEnd('.').Split(new char[] { ',', ';' });
            List<string> groupesFinaux = new List<string>();

            int i = 0;
            while (i < morceaux.Length)
            {
                string morceau = morceaux[i].Trim();
                bool contientSujet = morceau.Contains(" tu") || morceau.Contains(" il")
                                || morceau.StartsWith("tu ") || morceau.StartsWith("il ");

                if (!contientSujet)
                {
                    string complement = morceau;

                    if (i + 1 < morceaux.Length)
                    {
                        string suivant = morceaux[i + 1].Trim();

                        string sujet = suivant.Contains(" tu") || suivant.StartsWith("tu") ? "tu" : "il";
                        int idx = suivant.IndexOf(sujet);

                        string avantSujet = idx > 0 ? suivant.Substring(0, idx).Trim() : "";
                        string sujetEtVerbe = suivant.Substring(idx).Trim();

                        string groupe = sujetEtVerbe
                                    + (avantSujet.Length > 0 ? " " + avantSujet : "")
                                    + " " + complement.ToLower();

                        groupesFinaux.Add(groupe);
                        i += 2; 
                        continue;
                    }
                }

                i++;
            }

            string resultat = string.Join(", ", groupesFinaux).Trim();
            return CapitalizeFirstChar(resultat.ToLower()) + ".";
        }
    }
}