


public readonly struct ValidationResult
{
    public bool isValid { get; }
    public string errorMessage { get; }

    private ValidationResult(bool ok, string msg)
    {
        isValid = ok;
        errorMessage = msg ?? string.Empty;
    }

    public static ValidationResult ok() => new ValidationResult(true, string.Empty);
    public static ValidationResult fail(string msg) => new ValidationResult(false, msg);
}
