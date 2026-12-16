using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace AdventOfCode2026.Day11;

public static class Part2
{
    [Obsolete("too slow")]
    public static long GetSolutionV6(List<string> input)
    {
        var reverseInstructions = new List<Instruction>();
        for (int i = input.Count - 1; i >= 0; i--)
        {
            var instruction = new Instruction(input[i]);
            reverseInstructions.Add(instruction);
        }

        var nextInputNumbers = new List<long> { 2026 };
        var counter = 0;
        foreach (var reverseInstruction in reverseInstructions)
        {
            var inputNumbers = new List<long>();
            inputNumbers.AddRange(nextInputNumbers);

            File.WriteAllText("newInput.txt", string.Empty); // newfile
            //var newInputNumbers = new List<long>();
            foreach (var inputNumber in inputNumbers)
            {
                var instructionResults = reverseInstruction.ReverseApply(inputNumber);

                if (instructionResults.Count != instructionResults.Distinct().ToList().Count)
                {
                    throw new ArgumentException("need to filter");
                }

                //newInputNumbers.AddRange(instructionResults);
                foreach (var instructionResult in instructionResults)
                {
                    File.AppendAllText("newInput.txt", instructionResult.ToString());
                    File.AppendAllText("newInput.txt", Environment.NewLine);
                }
            }

            nextInputNumbers = new List<long>();

            var newInput = File.ReadAllLines("newInput.txt");
            foreach (var line in newInput)
            {
                nextInputNumbers.Add(long.Parse(line));
            }

            counter++;
            Console.WriteLine($"Finished {counter} of {reverseInstructions.Count} instructions");
        }

        return nextInputNumbers.Count;
    }

    public static long GetSolutionV5(List<string> input)
    {
        var reverseInstructions = new List<Instruction>();
        for (int i = input.Count - 1; i >= 0; i--)
        {
            var instruction = new Instruction(input[i]);
            reverseInstructions.Add(instruction);
        }

        var nextPositiveInputNumbersLowerThenIntMax = new List<long> { 2026 };
        var nextPositiveInputNumbersHigherThenIntMax = new List<long>();
        var nextNegativeInputNumbersHigherTheIntMin = new List<long>();
        var nextNegativeInputNumbersLowerTheIntMin = new List<long>();

        var counter = 0;
        foreach (var reverseInstruction in reverseInstructions)
        {
            var positiveInputNumbersLowerThanIntMax = new List<long>();
            positiveInputNumbersLowerThanIntMax.AddRange(nextPositiveInputNumbersLowerThenIntMax);
            var positiveInputNumbersHigherThanIntMax = new List<long>();
            positiveInputNumbersHigherThanIntMax.AddRange(nextPositiveInputNumbersHigherThenIntMax);
            var negativeInputNumbersHigherThanIntMin = new List<long>();
            negativeInputNumbersHigherThanIntMin.AddRange(nextNegativeInputNumbersHigherTheIntMin);
            var negativeInputNumbersLowerThanIntMin = new List<long>();
            negativeInputNumbersLowerThanIntMin.AddRange(nextNegativeInputNumbersLowerTheIntMin);

            var newPositiveInputNumbersLowerThanIntMax = new List<long>();
            var newPositiveInputNumbersHigherThanIntMax = new List<long>();
            var newNegativeInputNumbersHigherThanIntMin = new List<long>();
            var newNegativeInputNumbersLowerThanIntMin = new List<long>();
            foreach (var positiveInputNumberLowerThenIntMax in positiveInputNumbersLowerThanIntMax)
            {
                var instructionResults = reverseInstruction.ReverseApply(positiveInputNumberLowerThenIntMax);

                newPositiveInputNumbersLowerThanIntMax.AddRange(instructionResults.Where(x => x >= 0 && x <= (int.MaxValue / 100)));
                newPositiveInputNumbersHigherThanIntMax.AddRange(instructionResults.Where(x => x > (int.MaxValue / 100)));
                newNegativeInputNumbersHigherThanIntMin.AddRange(instructionResults.Where(x => x < 0 && x >= (int.MinValue / 100)));
                newNegativeInputNumbersLowerThanIntMin.AddRange(instructionResults.Where(x => x < (int.MinValue / 100)));
            }
            foreach (var positiveInputNumberHigherThenIntMax in positiveInputNumbersHigherThanIntMax)
            {
                var instructionResults = reverseInstruction.ReverseApply(positiveInputNumberHigherThenIntMax);

                newPositiveInputNumbersLowerThanIntMax.AddRange(instructionResults.Where(x => x >= 0 && x <= (int.MaxValue / 100)));
                newPositiveInputNumbersHigherThanIntMax.AddRange(instructionResults.Where(x => x > (int.MaxValue / 100)));
                newNegativeInputNumbersHigherThanIntMin.AddRange(instructionResults.Where(x => x < 0 && x >= (int.MinValue / 100)));
                newNegativeInputNumbersLowerThanIntMin.AddRange(instructionResults.Where(x => x < (int.MinValue / 100)));
            }
            foreach (var negativeInputNumberHigherThanIntMin in negativeInputNumbersHigherThanIntMin)
            {
                var instructionResults = reverseInstruction.ReverseApply(negativeInputNumberHigherThanIntMin);

                newPositiveInputNumbersLowerThanIntMax.AddRange(instructionResults.Where(x => x >= 0 && x <= (int.MaxValue / 100)));
                newPositiveInputNumbersHigherThanIntMax.AddRange(instructionResults.Where(x => x > (int.MaxValue / 100)));
                newNegativeInputNumbersHigherThanIntMin.AddRange(instructionResults.Where(x => x < 0 && x >= (int.MinValue / 100)));
                newNegativeInputNumbersLowerThanIntMin.AddRange(instructionResults.Where(x => x < (int.MinValue / 100)));
            }
            foreach (var negativeInputNumberLowerThanIntMin in negativeInputNumbersLowerThanIntMin)
            {
                var instructionResults = reverseInstruction.ReverseApply(negativeInputNumberLowerThanIntMin);

                newPositiveInputNumbersLowerThanIntMax.AddRange(instructionResults.Where(x => x >= 0 && x <= (int.MaxValue / 100)));
                newPositiveInputNumbersHigherThanIntMax.AddRange(instructionResults.Where(x => x > (int.MaxValue / 100)));
                newNegativeInputNumbersHigherThanIntMin.AddRange(instructionResults.Where(x => x < 0 && x >= (int.MinValue / 100)));
                newNegativeInputNumbersLowerThanIntMin.AddRange(instructionResults.Where(x => x < (int.MinValue / 100)));
            }

            nextPositiveInputNumbersLowerThenIntMax = new List<long>();
            nextPositiveInputNumbersLowerThenIntMax.AddRange(newPositiveInputNumbersLowerThanIntMax);
            nextPositiveInputNumbersHigherThenIntMax = new List<long>();
            nextPositiveInputNumbersHigherThenIntMax.AddRange(newPositiveInputNumbersHigherThanIntMax);
            nextNegativeInputNumbersHigherTheIntMin = new List<long>();
            nextNegativeInputNumbersHigherTheIntMin.AddRange(newNegativeInputNumbersHigherThanIntMin);
            nextNegativeInputNumbersLowerTheIntMin = new List<long>();
            nextNegativeInputNumbersLowerTheIntMin.AddRange(newNegativeInputNumbersLowerThanIntMin);

            counter++;
            Console.WriteLine($"Finished {counter} of {reverseInstructions.Count} instructions");
        }

        return nextPositiveInputNumbersLowerThenIntMax.Count + nextNegativeInputNumbersHigherTheIntMin.Count;
    }
    [Obsolete("Runs out of memory")]
    public static long GetSolutionV4(List<string> input)
    {
        var reverseInstructions = new List<Instruction>();
        for (int i = input.Count - 1; i >= 0; i--)
        {
            var instruction = new Instruction(input[i]);
            reverseInstructions.Add(instruction);
        }

        var nextPositiveInputNumbersLowerThenIntMax = new List<long> { 2026 };
        var nextPositiveInputNumbersHigherThenIntMax = new List<long>();
        var nextNegativeInputNumbersHigherTheIntMin = new List<long>();
        var nextNegativeInputNumbersLowerTheIntMin = new List<long>();

        var counter = 0;
        foreach (var reverseInstruction in reverseInstructions)
        {
            var positiveInputNumbersLowerThanIntMax = new List<long>();
            positiveInputNumbersLowerThanIntMax.AddRange(nextPositiveInputNumbersLowerThenIntMax);
            var positiveInputNumbersHigherThanIntMax = new List<long>();
            positiveInputNumbersHigherThanIntMax.AddRange(nextPositiveInputNumbersHigherThenIntMax);
            var negativeInputNumbersHigherThanIntMin = new List<long>();
            negativeInputNumbersHigherThanIntMin.AddRange(nextNegativeInputNumbersHigherTheIntMin);
            var negativeInputNumbersLowerThanIntMin = new List<long>();
            negativeInputNumbersLowerThanIntMin.AddRange(nextNegativeInputNumbersLowerTheIntMin);

            var newPositiveInputNumbersLowerThanIntMax = new List<long>();
            var newPositiveInputNumbersHigherThanIntMax = new List<long>();
            var newNegativeInputNumbersHigherThanIntMin = new List<long>();
            var newNegativeInputNumbersLowerThanIntMin = new List<long>();
            foreach (var positiveInputNumberLowerThenIntMax in positiveInputNumbersLowerThanIntMax)
            {
                var instructionResults = reverseInstruction.ReverseApply(positiveInputNumberLowerThenIntMax);

                newPositiveInputNumbersLowerThanIntMax.AddRange(instructionResults.Where(x => x >= 0 && x <= int.MaxValue));
                newPositiveInputNumbersHigherThanIntMax.AddRange(instructionResults.Where(x => x > int.MaxValue));
                newNegativeInputNumbersHigherThanIntMin.AddRange(instructionResults.Where(x => x < 0 && x >= int.MinValue));
                newNegativeInputNumbersLowerThanIntMin.AddRange(instructionResults.Where(x => x < int.MinValue));
            }
            foreach (var positiveInputNumberHigherThenIntMax in positiveInputNumbersHigherThanIntMax)
            {
                var instructionResults = reverseInstruction.ReverseApply(positiveInputNumberHigherThenIntMax);

                newPositiveInputNumbersLowerThanIntMax.AddRange(instructionResults.Where(x => x >= 0 && x <= int.MaxValue));
                newPositiveInputNumbersHigherThanIntMax.AddRange(instructionResults.Where(x => x > int.MaxValue));
                newNegativeInputNumbersHigherThanIntMin.AddRange(instructionResults.Where(x => x < 0 && x >= int.MinValue));
                newNegativeInputNumbersLowerThanIntMin.AddRange(instructionResults.Where(x => x < int.MinValue));
            }
            foreach (var negativeInputNumberHigherThanIntMin in negativeInputNumbersHigherThanIntMin)
            {
                var instructionResults = reverseInstruction.ReverseApply(negativeInputNumberHigherThanIntMin);

                newPositiveInputNumbersLowerThanIntMax.AddRange(instructionResults.Where(x => x >= 0 && x <= int.MaxValue));
                newPositiveInputNumbersHigherThanIntMax.AddRange(instructionResults.Where(x => x > int.MaxValue));
                newNegativeInputNumbersHigherThanIntMin.AddRange(instructionResults.Where(x => x < 0 && x >= int.MinValue));
                newNegativeInputNumbersLowerThanIntMin.AddRange(instructionResults.Where(x => x < int.MinValue));
            }
            foreach (var negativeInputNumberLowerThanIntMin in negativeInputNumbersLowerThanIntMin)
            {
                var instructionResults = reverseInstruction.ReverseApply(negativeInputNumberLowerThanIntMin);

                newPositiveInputNumbersLowerThanIntMax.AddRange(instructionResults.Where(x => x >= 0 && x <= int.MaxValue));
                newPositiveInputNumbersHigherThanIntMax.AddRange(instructionResults.Where(x => x > int.MaxValue));
                newNegativeInputNumbersHigherThanIntMin.AddRange(instructionResults.Where(x => x < 0 && x >= int.MinValue));
                newNegativeInputNumbersLowerThanIntMin.AddRange(instructionResults.Where(x => x < int.MinValue));
            }

            nextPositiveInputNumbersLowerThenIntMax = new List<long>();
            nextPositiveInputNumbersLowerThenIntMax.AddRange(newPositiveInputNumbersLowerThanIntMax);
            nextPositiveInputNumbersHigherThenIntMax = new List<long>();
            nextPositiveInputNumbersHigherThenIntMax.AddRange(newPositiveInputNumbersHigherThanIntMax);
            nextNegativeInputNumbersHigherTheIntMin = new List<long>();
            nextNegativeInputNumbersHigherTheIntMin.AddRange(newNegativeInputNumbersHigherThanIntMin);
            nextNegativeInputNumbersLowerTheIntMin = new List<long>();
            nextNegativeInputNumbersLowerTheIntMin.AddRange(newNegativeInputNumbersLowerThanIntMin);

            counter++;
            Console.WriteLine($"Finished {counter} of {reverseInstructions.Count} instructions");
        }

        return nextPositiveInputNumbersLowerThenIntMax.Count + nextNegativeInputNumbersHigherTheIntMin.Count;
    }

    [Obsolete("Runs out of memory")]
    public static long GetSolutionV3(List<string> input)
    {
        var reverseInstructions = new List<Instruction>();
        for (int i = input.Count - 1; i >= 0; i--)
        {
            var instruction = new Instruction(input[i]);
            reverseInstructions.Add(instruction);
        }

        var nextPositiveInputNumbers = new List<long> { 2026 };
        var nextNegativeInputNumbers = new List<long>();
        var counter = 0;
        foreach (var reverseInstruction in reverseInstructions)
        {
            var positiveInputNumbers = new List<long>();
            positiveInputNumbers.AddRange(nextPositiveInputNumbers);
            var negativeInputNumbers = new List<long>();
            negativeInputNumbers.AddRange(nextNegativeInputNumbers);

            var newPositiveInputNumbers = new List<long>();
            var newNegativeInputNumbers = new List<long>();
            foreach (var positiveInputNumber in positiveInputNumbers)
            {
                var instructionResults = reverseInstruction.ReverseApply(positiveInputNumber);

                if (instructionResults.Count != instructionResults.Distinct().ToList().Count)
                {
                    throw new ArgumentException("need to filter");
                }

                newPositiveInputNumbers.AddRange(instructionResults.Where(x => x >= 0));
                newNegativeInputNumbers.AddRange(instructionResults.Where(x => x < 0));
            }
            foreach (var negativeInputNumber in negativeInputNumbers)
            {
                var instructionResult = reverseInstruction.ReverseApply(negativeInputNumber);

                if (instructionResult.Count != instructionResult.Distinct().ToList().Count)
                {
                    throw new ArgumentException("need to filter");
                }

                newPositiveInputNumbers.AddRange(instructionResult.Where(x => x >= 0));
                newNegativeInputNumbers.AddRange(instructionResult.Where(x => x < 0));
            }

            nextPositiveInputNumbers = new List<long>();
            nextPositiveInputNumbers.AddRange(newPositiveInputNumbers);
            nextNegativeInputNumbers = new List<long>();
            nextNegativeInputNumbers.AddRange(newNegativeInputNumbers);

            counter++;
            Console.WriteLine($"Finished {counter} of {reverseInstructions.Count} instructions");
        }

        return nextPositiveInputNumbers.Count + nextNegativeInputNumbers.Count;
    }

    [Obsolete("Runs out of memory")]
    public static long GetSolutionV2(List<string> input)
    {
        var reverseInstructions = new List<Instruction>();
        for (int i = input.Count - 1; i >= 0; i--)
        {
            var instruction = new Instruction(input[i]);
            reverseInstructions.Add(instruction);
        }

        var nextInputNumbers = new List<long> { 2026 };
        var counter = 0;
        foreach (var reverseInstruction in reverseInstructions)
        {
            var inputNumbers = new List<long>();
            inputNumbers.AddRange(nextInputNumbers);

            var newInputNumbers = new List<long>();
            foreach (var inputNumber in inputNumbers)
            {
                var instructionResult = reverseInstruction.ReverseApply(inputNumber);

                if (instructionResult.Count != instructionResult.Distinct().ToList().Count)
                {
                    throw new ArgumentException("need to filter");
                }

                newInputNumbers.AddRange(instructionResult);
            }

            nextInputNumbers = new List<long>();
            nextInputNumbers.AddRange(newInputNumbers);

            counter++;
            Console.WriteLine($"Finished {counter} of {reverseInstructions.Count} instructions");
        }

        return nextInputNumbers.Count;
    }

    [Obsolete("way too slow")]
    public static long GetSolution(List<string> input)
    {
        var location2026FoundCounter = 0L;

        var instructions = new List<Instruction>();
        foreach (var line in input)
        {
            var instruction = new Instruction(line);
            instructions.Add(instruction);
        }

        var counter = 0L;
        for (long startingAccumulator = int.MinValue; startingAccumulator <= int.MaxValue; startingAccumulator++)
        //for (long startingAccumulator = 0L; startingAccumulator <= 600; startingAccumulator++)
        {
            counter++;
            if (counter % 10000000L == 0)
            {
                Console.WriteLine($"run {counter} out of {uint.MaxValue}; {100 * counter / uint.MaxValue}%");
            }

            var accumulator = startingAccumulator;
            foreach (var instruction in instructions)
            {
                accumulator = instruction.Apply(accumulator);
            }

            if (accumulator == 2026)
            {
                location2026FoundCounter++;
                //Console.WriteLine($"{location2026FoundCounter } location 2026 found!");
            }
        }

        File.WriteAllText("Day11Part2Solution.txt", location2026FoundCounter.ToString());
        return location2026FoundCounter;
    }
}
