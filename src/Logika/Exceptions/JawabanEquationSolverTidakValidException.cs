namespace Logika;

/// <summary>
/// Exception yang dilempar ketika input operasi, ekspresi persamaan, atau jawaban pada mode Equation Solver tidak valid.
/// </summary>
public class JawabanEquationSolverTidakValidException : Exception
{
    public JawabanEquationSolverTidakValidException(string pesan)
        : base(pesan)
    {
    }

    public JawabanEquationSolverTidakValidException(string pesan, Exception innerException)
        : base(pesan, innerException)
    {
    }
}
