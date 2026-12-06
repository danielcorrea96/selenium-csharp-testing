using NUnit.Framework;

// Cada feature es un fixture de NUnit: las features corren en paralelo, los escenarios de una feature en orden.
[assembly: Parallelizable(ParallelScope.Fixtures)]
[assembly: LevelOfParallelism(4)]
