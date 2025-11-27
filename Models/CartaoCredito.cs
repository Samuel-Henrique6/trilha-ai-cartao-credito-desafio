using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace trilha_ai_cartao_credito_desafio.Models
{
    public class CartaoCredito
    {
        public string cardCode { get; set; }

        public enum CardBrand
        {
            Visa,
            MasterCard,
            AmericanExpress,
            Discover,
            Hipercard,
            DinersClub,
            JCB,
            EnRoute,
            Aura,
            Voyager,
            Desconhecida
        }

        private static readonly (CardBrand Brand, Regex Pattern)[] BrandPatterns = new[]
        {
            (CardBrand.Visa, new Regex(@"^4\d{12}(\d{3})?(\d{3})?$", RegexOptions.Compiled)), // 13, 16 ou 19 dígitos
            (CardBrand.AmericanExpress, new Regex(@"^(34|37)\d{13}$", RegexOptions.Compiled)), // 15 dígitos
            (CardBrand.DinersClub, new Regex(@"^3(0[0-5]|[68])\d{11}$", RegexOptions.Compiled)), // 14 dígitos
            (CardBrand.JCB, new Regex(@"^35(2[8-9]|[3-8]\d)\d{12,15}$", RegexOptions.Compiled)), // 16–19 dígitos
            (CardBrand.EnRoute, new Regex(@"^(2014|2149)\d{11}$", RegexOptions.Compiled)), // 15 dígitos
            (CardBrand.Voyager, new Regex(@"^8699\d{11}$", RegexOptions.Compiled)), // 15 dígitos
            (CardBrand.Aura, new Regex(@"^(50|5078)\d{14}$", RegexOptions.Compiled)), // 16 dígitos
            (CardBrand.Hipercard, new Regex(@"^6062\d{12}(\d{3})?$", RegexOptions.Compiled)), // 16 ou 19 dígitos
            // MasterCard via regex (inclui 51–55 e 2221–2720; 16 dígitos)
            (CardBrand.MasterCard, new Regex(@"^(?:5[1-5]\d{14}|2(?:2(?:2[1-9]|[3-9]\d)|[3-6]\d{2}|7(?:[01]\d|20))\d{12})$", RegexOptions.Compiled)),
            // Discover via regex (inclui 6011, 65, 644–649 e 622126–622925; 16–19 dígitos)
            (CardBrand.Discover, new Regex(@"^(?:6011\d{12}|65\d{14}|64[4-9]\d{13}|622(?:12[6-9]|1[3-9]\d|[2-8]\d{2}|9(?:0\d|1\d|2[0-5]))\d{10})$", RegexOptions.Compiled)),
        };

        public static (bool valido, string bandeira) Validar(string cardCode)
        {
            if (string.IsNullOrWhiteSpace(cardCode)) return (false, "Invalido");
            var digits = new string(cardCode.Where(char.IsDigit).ToArray());
            if (digits.Length < 13) return (false, "Invalido");

            var brand = DetectarBandeiraRegex(digits);
            var luhnOk = Luhn(digits);
            if (!luhnOk) return (false, brand == CardBrand.Desconhecida ? "Invalido" : brand.ToString());
            return (brand != CardBrand.Desconhecida, brand.ToString());
        }

        private static bool Luhn(string numero)
        {
            int soma = 0;
            bool duplica = false;
            for (int i = numero.Length - 1; i >= 0; i--)
            {
                int n = numero[i] - '0';
                if (duplica)
                {
                    n *= 2;
                    if (n > 9) n -= 9;
                }
                soma += n;
                duplica = !duplica;
            }
            return soma % 10 == 0;
        }

        private static CardBrand DetectarBandeiraRegex(string numero)
        {
            foreach (var (brand, pattern) in BrandPatterns)
                if (pattern.IsMatch(numero)) return brand;

            return CardBrand.Desconhecida;
        }

    }
}