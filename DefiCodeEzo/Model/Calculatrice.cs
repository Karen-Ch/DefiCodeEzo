using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;


namespace DefiCodeEzo.Model
{
    public class Calculatrice
    {
        private string _operationText;

        public string OperationText
        { get; set; }

        public Calculatrice(string operationText)
        {
            OperationText = operationText;
        }

        public string Traiter()
        {
            if (!EstValide(out string message))
                return message;
            try
            {
                var tokens = CreerToken(OperationText);
                return Ordener(tokens);
            }
            catch (DivideByZeroException)
            { return "Erreur : division par zéro"; }
            catch (Exception)
            { return "Erreur : expression invalide"; }
        }

        private List<string> CreerToken(string operationText)
        {
            operationText = operationText.Replace(" ", "").Replace(',', '.');

            var matches = Regex.Matches(operationText, @"sqrt|\d+(?:[.,]\d+)?|[+\-*/^()]");
            return new List<string>(matches.Select(matches => matches.Value));
        }


        private string Ordener(List<string> tokens)
        {
            string resultat = "";
            if (tokens.Count == 0)
                return resultat;

            List<string> ordene = [];
            List<string> temporaire = new(tokens);
            List<string> melange = [];

            for (var i = 0; i < tokens.Count; i++)
            {
                switch (tokens[i])
                {
                    case "sqrt":
                        return Math.Sqrt(double.Parse(tokens[i + 2], CultureInfo.InvariantCulture)).ToString();

                    case "^":
                        {
                            int x = i;
                            var priorite = Math.Pow(double.Parse(tokens[i - 1], CultureInfo.InvariantCulture), double.Parse(tokens[i + 1], CultureInfo.InvariantCulture)).ToString();
                            if (tokens.Count == 3)
                                return priorite;
                            melange = AjusterTokens(tokens, priorite, x);
                            return Ordener(melange);
                        }
                    case "(":
                        {
                            int p1 = tokens.IndexOf("(");
                            int p2 = tokens.IndexOf(")");
                            if (p2 <= p1)
                            { throw new Exception("Erreur: Parenthèses non fermées"); }
                            else
                            {
                                ordene = tokens.GetRange(p1 + 1, p2 - 1);
                                var priorite = Calculer(ordene);
                                priorite = double.Parse(priorite, CultureInfo.GetCultureInfo("fr-CA")).ToString(CultureInfo.InvariantCulture);
                                melange.AddRange(tokens.Take(p1));
                                melange.Add(priorite);
                                melange.AddRange(tokens.Skip(p2 + 1));
                                return resultat = Ordener(melange);
                            };
                        }
                    case "*" when !tokens.Contains("("):
                    case "/" when !tokens.Contains("("):
                        {
                            if (tokens.Count == 3)
                                return resultat = Calculer(temporaire);

                            int index = i;
                            ordene.Add(tokens[i - 1]);
                            ordene.Add(tokens[i]);
                            ordene.Add(tokens[i + 1]);
                            string priorite = Calculer(ordene);
                            priorite = double.Parse(priorite, CultureInfo.GetCultureInfo("fr-CA")).ToString(CultureInfo.InvariantCulture);
                            melange = AjusterTokens(tokens, priorite, index);
                            return resultat = Ordener(melange);
                        }
                    default:
                        {
                            if (tokens[i] == "-" && (tokens[i + 1] == "-"))
                            {
                                temporaire.RemoveRange(i, 2);
                                temporaire.Insert(i, "+");
                            }
                            if ((tokens[i] == "-" && (tokens[i + 1] == "+")) || (tokens[i] == "+" && (tokens[i + 1] == "-")))
                            {
                                temporaire.RemoveRange(i, 2);
                                temporaire.Insert(i, "-");
                            }
                            if (i == tokens.Count - 1)
                            {
                                resultat = Calculer(temporaire);
                            }
                            break;
                        }
                }
            }
            return resultat;
        }

        private bool EstValide(out string message)
        {
            message = "";
            OperationText = OperationText.Replace(" ", "");
            if (string.IsNullOrEmpty(OperationText))
            {
                message = "Erreur : l'expression est vide";
                return false;
            }
            if (!Regex.IsMatch(OperationText, @"sqrt|\d+(?:[.,]\d+)?|[+\-*/^()]"))
            {
                message = "Erreur : caractères invalides dans l'expression";
                return false;
            }
            return true;
        }

        private List<string> AjusterTokens(List<string> tokens, string priorite, int index)
        {

            List<string> listesMixtes = new();
            for (int j = 0; j < tokens.Count; j++)
            {
                if (j == index - 1 || j == index + 1)
                {
                    continue;

                }
                else if (j == index)
                {
                    listesMixtes.Add(priorite);
                }
                else
                {
                    listesMixtes.Add(tokens[j]);
                }
            }
            return listesMixtes;
        }

        static string Calculer(List<string> ordenne)
        {
            double resultat = 0;
            int x = 0;
            if (ordenne == null || ordenne.Count < 2)
                throw new ArgumentException("Expression invalide");
            if (ordenne[0] == "-")
            {
                resultat = -double.Parse(ordenne[1], CultureInfo.InvariantCulture);
                x = 2;
            }
            else
            {
                resultat = double.Parse(ordenne[0], CultureInfo.InvariantCulture);
                x = 1;
            }
            for (int i = x; i < ordenne.Count - 1; i += 2)
            {
                string operateur = ordenne[i];
                double suivante = double.Parse(ordenne[i + 1], CultureInfo.InvariantCulture);
                resultat = operateur switch
                {
                    "+" => resultat + suivante,
                    "-" => resultat - suivante,
                    "*" => resultat * suivante,
                    "/" => suivante == 0 ? throw new DivideByZeroException() : resultat / suivante,
                    _ => throw new InvalidOperationException("Operador inválido")
                };
            }
            return resultat.ToString("F1", CultureInfo.GetCultureInfo("fr-CA"));
        }
    }
}
