using System;

namespace BitShifterTimeTest.ViewModels;

public record BenchmarkResults(int trial, long elements, TimeSpan MultiplyTimer, TimeSpan DivisionTimer, TimeSpan BitShiftLeftTimer,  TimeSpan BitShiftRightTimer, DateTime date);