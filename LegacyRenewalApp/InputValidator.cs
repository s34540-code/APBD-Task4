using System;

namespace LegacyRenewalApp.Validation;

public static class InputValidator
{
    public static void EnsurePositive(int value, string name)
    {
        if (value <= 0)
            throw new ArgumentException($"{name} must be positive");
    }

    public static void EnsureNotEmpty(string value, string name)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{name} cannot be empty");
    }
}