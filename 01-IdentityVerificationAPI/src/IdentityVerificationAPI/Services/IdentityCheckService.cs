public class IdentityCheckService : IIdentityCheckService
{
    public IdentityResponse Analyze(IdentityRequest req)
    {
        int score = 0;

        // Regra 1: verificar cpf simples (fake)
        if (string.IsNullOrWhiteSpace(req.Cpf) || req.Cpf.Length != 11)
            return new IdentityResponse
            {
                IsValid = false,
                Message = "CPF inválido."
            };

        // Regra 2: idade
        var age = DateTime.Now.Year - req.BirthDate.Year;
        if (age < 18) score += 50;
        if (age > 70) score += 20;

        // Regra 3: Se o nome tiver muito curto considerar → suspeito
        if (req.Name.Length < 5) score += 30;

        return new IdentityResponse
        {
            IsValid = score < 70,
            RiskScore = score,
            Message = score < 70 ? "Aprovado" : "Alto risco"
        };
    }
}
