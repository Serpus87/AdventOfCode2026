using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace AdventOfCode2026.Day11;

public static class Part2
{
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
                Console.WriteLine($"run {counter} out of {uint.MaxValue}; {100 * counter/uint.MaxValue}%");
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
        
        return location2026FoundCounter;
    }
}
