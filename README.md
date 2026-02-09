# Boolean Function Analyzer: Self-Duality Checker

This C# application provides a specialized tool for analyzing Boolean functions represented by their value vectors. Its primary purpose is to determine whether a given function is **self-dual**.

### Mathematical Context
In Boolean algebra, a function $f(x_1, \dots, x_n)$ is **self-dual** if it satisfies the condition:
$$f(x_1, \dots, x_n) = \neg f(\neg x_1, \dots, \neg x_n)$$

The program verifies this by checking the value vector. For a function to be self-dual, the values at opposite positions in its vector (of length $2^n$) must be different ($0$ and $1$ or vice versa).

This project was developed as part of the discrete mathematics curriculum at **Lviv Polytechnic National University**.

### Key Features
* **Variable Count Detection:** Automatically calculates the number of variables ($n$) based on the vector length using $log_2$ logic.
* **Strict Validation:** * Checks if the vector length is a power of 2 (required for valid Boolean functions).
    * Ensures input consists only of binary digits (0 and 1).
    * Minimum length requirement (at least one variable).
* **Robust Error Handling:** Uses `try-catch` blocks and LINQ for efficient data parsing and exception management.
* **Localization Friendly:** Includes `UTF-8` encoding support for consistent display across different console environments.

### Technical Stack
* **Language:** C# (.NET Core)
* **Key Technologies:** LINQ (Language Integrated Query), Mathematical functions (`Math.Log2`), String parsing.

### How to Use
1. Run the program.
2. Enter the value vector of your Boolean function (e.g., `0 1` for a self-dual function $f(x)=x$).
3. The program will output the number of variables and the result of the self-duality check.
4. Choose to analyze another function or exit.
