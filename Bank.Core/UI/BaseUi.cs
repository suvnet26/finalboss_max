namespace Ui;

using Bank.Core.Services;
using Bank.Core.Models;
using Bank.Core.Repository;

public class BaseUi
{
    protected static string InputValidator(string prompt)
    {

        while (true)
        {
            System.Console.WriteLine(prompt);
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                System.Console.WriteLine("det kan inte vara tomt, försök igen");
            }
            else return input;
        }
    }

    //.  2003-09-10-0477
    protected static (bool succes, string message, string? personnummer) Validate_PersonalNumber_input(string Inputtext)
    {
        string? input = Inputtext;
        if (string.IsNullOrWhiteSpace(input) || input.Length != 15)
        {
            return (false, "Det måste vara 15 tecken", null);
        }
        if (input[4] != '-' || input[7] != '-' || input[10] != '-')
        {
            return (false, "bindesstrecken måste sitta på rätt plats", null);
        }

        for (int i = 0; i < input.Length; i++)
        {
            if (i == 4 || i == 7 || i == 10)
                continue;
            if (!char.IsDigit(input[i]))
            {
                return (false, "Alla andra tecken måste vara siffror.", null);
            }
        }
        return (true, "lyckades", input);
    }

    protected string ReadValidPersonalNumber(string prompt = "Skriv in ditt personnummer (xxxx-xx-xx-xxxx):")
    {
        while (true)
        {
            string plainInput = InputValidator(prompt);
            var validation = Validate_PersonalNumber_input(plainInput);

            if (validation.succes && validation.personnummer is not null)
            {
                return validation.personnummer;
            }

            Console.WriteLine(validation.message);
        }
    }

    protected static (bool IsDigit, string message, string? output) ReadNumericString(string input)
    {
        input = input.Trim();
        if (string.IsNullOrWhiteSpace(input))
        {
            return (false, "det kan inte vara tomt", null);
        }
        for (int i = 0; i < input.Length; i++)
        {
            if (!char.IsDigit(input[i]))
            {
                return (false, "du måste välja en siffra", null);
            }
        }
        return (true, "", input);
    }

    protected static (bool isvalid, string message, string? output) ReadNumericStringAccountNumber(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return (false, "det kan inte vara tomt", null);
        }
        input = input.Trim();
        if (input.Length != 12)
        {
            return (false, "det måste vara totalt 12 tecken", null);
        }
        if (input[4] != '-')
            return (false, "det måste vara ett (-) på plats 5", null);
        for (int i = 0; i < input.Length; i++)
        {
            if (i == 4)
                continue;

            if (!char.IsDigit(input[i]))
            {

                return (false, "du måste välja en siffra", null);
            }
        }
        return (true, "", input);
    }
    protected static (bool isvalid, string message, decimal output) AmountCheck(string Amount)
    {
        if (string.IsNullOrWhiteSpace(Amount))
        {
            return (false, "det kan inte vara tomt", 0);
        }
        string trimmedAmount = Amount.Trim();
        char[] amountC = trimmedAmount.ToArray();
        for (int i = 0; i < amountC.Length; i++)
        {
            if (amountC[i] == ',')
            {
                amountC[i] = '.';
            }
        }
        string validAmount = new string(amountC);
        bool isParsed = decimal.TryParse(validAmount, out decimal parsedAmount);
        if (isParsed == false)
        {
            return (false, "ogiltigt belopp ange en siffra", 0);
        }
        else
            if (parsedAmount <= 0)
            {
                return (false, "det måste vara större än 0", 0);
            }
            else return (true, "lyckat", parsedAmount);
    }
    protected static (bool isValid, string message, DateTime output) ValidateDateTimeInput(string prompt)
    {
        Console.WriteLine(prompt);
        string? inputDate = InputValidator(Console.ReadLine());

        if (string.IsNullOrWhiteSpace(inputDate))
        {
            return (false, "Input cannot be empty.", default);
        }

        if (DateTime.TryParse(inputDate, out DateTime parsedDate))
        {
            return (true, "Valid date.", parsedDate);
        }

        return (false, "Invalid date/time format.", default);
    }

}