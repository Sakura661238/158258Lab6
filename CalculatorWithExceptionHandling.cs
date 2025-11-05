using System;

namespace CalculatorWithExceptionHandling
{
    class CalculatorWithExceptionHandling
    {
        static void Main()
        {
            Console.WriteLine("=== Simple Calculator ===");
            // Infinite loop: continuously receive input (until user exits)
            while (true)
            {
                double a = 0, b = 0;
                char op = ' ';
                bool isInputValid = true;
                bool shouldExit = false; 

                # region 1. Input validation (prevention: use if/else + TryParse to avoid format errors)
                // Input first operand
                Console.Write("\nPlease enter the first number: ");
                string inputA = Console.ReadLine();
                // If input is Q, exit the program
                if (inputA.Equals("Q", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Program exited!");
                    break;
                }
                // TryParse: returns true if conversion succeeds, false otherwise (prevents FormatException)
                if (!double.TryParse(inputA, out a))
                {
                    Console.WriteLine("Error: Please enter a valid number!");
                    isInputValid = false;
                }

                // Input operator (only allow +-*/)
                if (isInputValid)
                {
                    Console.Write("Please enter an operator (+-*/): ");
                    string inputOp = Console.ReadLine();
                    if (!char.TryParse(inputOp, out op) || !new char[] { '+', '-', '*', '/' }.Contains(op))
                    {
                        Console.WriteLine("Error: Please enter a valid operator (+-*/)!");
                        isInputValid = false;
                    }
                }

                // Input second operand
                if (isInputValid)
                {
                    Console.Write("Please enter the second number: ");
                    string inputB = Console.ReadLine();
                    if (!double.TryParse(inputB, out b))
                    {
                        Console.WriteLine("Error: Please enter a valid number!");
                        isInputValid = false;
                    }
                }
                # endregion

                # region 2. Calculation and exception handling (try-catch/try-catch-finally/multiple exception catching)
                if (isInputValid)
                {
                    try
                    {
                        double result = 0;
                        // Calculate based on operator (additional prevention for division by zero)
                        switch (op)
                        {
                            case '+':
                                result = a + b;
                                break;
                            case '-':
                                result = a - b;
                                break;
                            case '*':
                                result = a * b;
                                break;
                            case '/':
                                // Prevention: check if divisor is zero in advance (avoids DivideByZeroException)
                                if (b == 0)
                                {
                                    throw new DivideByZeroException("Divisor cannot be zero!"); // Manually throw exception
                                }
                                result = a / b;
                                break;
                        }
                        // Calculation successful: output result
                        Console.WriteLine($"\nCalculation result: {a} {op} {b} = {result}");
                    }
                    # region 3. Multiple exception catching (order: specific → general)
                    catch (DivideByZeroException ex)
                    {
                        // Catch "division by zero" exception
                        Console.WriteLine("Error: " + ex.Message);
                    }
                    catch (FormatException ex)
                    {
                        // Catch "format error" exception (fallback, though prevented by TryParse)
                        Console.WriteLine("Error: Invalid input format!" + ex.Message);
                    }
                    catch (Exception ex)
                    {
                        // Catch all other unexpected exceptions (fallback)
                        Console.WriteLine("Unknown error: " + ex.Message);
                    }
                    # endregion
                    # region 4. try-catch-finally (execute regardless of exceptions)
                    finally
                    {
                        // Cleanup/prompt logic: ask user if they want to continue
                        Console.Write("\nContinue calculation? (Y/N): ");
                        string continueInput = Console.ReadLine();
                        if (continueInput.Equals("N", StringComparison.OrdinalIgnoreCase))
                        {   
                            shouldExit = true;
                            Console.WriteLine("Program exited!");
                           
                        }
                    }
                    #endregion
                    if (shouldExit)
                    {
                        break;
                    }
                }
                # endregion
            }
        }
    }
}