using System;
using trilha_ai_cartao_credito_desafio.Models;

class Program
{
	static void Main()
	{
		
            List<string> numberCode = new List<string> {
                "5178 3597 4283 6732", // MasterCard válido
                "4485 8240 4134 1859", // Visa válido
                "3753 373670 12690", // American Express válido
                "3029 885977 8734", // Diners Club válido
                "6011 7316 7988 4589", // Discover válido
                "2014 5898779 1172", // EnRoute válido
                "3557 0223 1900 7956", // JCB válido
                "86995 9412 74014 1",  // Voyager válido
                "6062 8221 9288 8518", // Hipercard válido
                "5024 1085 7003 6741", // Aura válido
            };
            
			foreach (var numero in numberCode)
            {
                var resultado = CartaoCredito.Validar(numero);
                Console.WriteLine($"Número: {numero} - Válido: {resultado.valido} - Bandeira: {resultado.bandeira}");
            }
		
	}
}
