namespace qrcode.generator
{
    /// <summary>
    /// Équivalent de <c>qrcode.generator.Binarizer</c> : écriture binaire d'un exposant (utilisée par
    /// <see cref="Cryptage"/>). Algorithme Java reproduit tel quel : les zéros de poids faible sont perdus
    /// (12 → "11"), sans effet pour l'exposant 13 utilisé ("1101").
    /// </summary>
    public class Binarizer
    {
        public int E;

        public Binarizer(int e) { E = e; }

        public string ToBin()
        {
            string resultat = "";
            var bits = new List<bool>();
            if (E == 1) bits.Add(true);
            else if (E == 0) bits.Add(false);
            while (true)
            {
                int quotient = E / 2;
                if (quotient == 0) break;
                if (quotient != 1)
                {
                    bits.Add(E % 2 == 1);
                    E = quotient;
                    continue;
                }
                bits.Add(E % 2 == 1);
                bits.Add(true);
                break;
            }
            // BitSet Java : bit (taille-1-j) = bits[j], puis lecture de 0 à length() (dernier bit à 1 inclus)
            var bitSet = new bool[bits.Count];
            for (int j = 0, k = bits.Count - 1; k >= 0; j++, k--) bitSet[k] = bits[j];
            int longueur = Array.LastIndexOf(bitSet, true) + 1;
            for (int i = 0; i < longueur; i++) resultat = resultat + (bitSet[i] ? "1" : "0");
            return resultat;
        }
    }
}
