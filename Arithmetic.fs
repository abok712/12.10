module Arithmetic

/// Adds two numbers.
let add (a: float) (b: float) : float =
    a + b

/// Subtracts the second number from the first.
let subtract (a: float) (b: float) : float =
    a - b

/// Multiplies two numbers.
let multiply (a: float) (b: float) : float =
    a * b

/// Divides the first number by the second, returning an error for division by zero.
let divide (a: float) (b: float) : Result<float, string> =
    if b = 0.0 then
        Error "Division by zero is not allowed."
    else
        Ok (a / b)

// Example usage:
printfn "Addition: %g" (add 5.0 3.0)
printfn "Subtraction: %g" (subtract 5.0 3.0)
printfn "Multiplication: %g" (multiply 5.0 3.0)
printfn "Division: %A" (divide 5.0 0.0)
