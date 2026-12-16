using DnDGen.DungeonGen.Generators;
using DnDGen.DungeonGen.Generators.AreaGenerators;
using DnDGen.DungeonGen.Generators.Factories;
using DnDGen.DungeonGen.IoC;
using DnDGen.DungeonGen.Models;
using DnDGen.DungeonGen.Selectors.Selections;
using DnDGen.EncounterGen.Generators;
using DnDGen.Infrastructure.Factories;
using DnDGen.Infrastructure.Selectors.Collections;
using DnDGen.Infrastructure.Selectors.Percentiles;
using DnDGen.RollGen;
using Ninject;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime;

namespace DnDGen.DungeonGen.Tests.Integration.IoC.Diagnostics
{
    //TEMPORARY: diagnoses why CaveGeneratorIsInjected is slow on CI. Its namespace sorts before Modules, so it runs first, in a cold process.
    [TestFixture]
    public class CaveColdResolutionDiagnostics
    {
        private readonly List<string> loadedAssemblies = [];
        private readonly List<string> log = [];

        [Test]
        public void BreakDownTheCaveGeneratorsFirstResolution()
        {
            AppDomain.CurrentDomain.AssemblyLoad += (_, e) => { lock (loadedAssemblies) loadedAssemblies.Add(e.LoadedAssembly.GetName().Name); };

            Log($"Processors: {Environment.ProcessorCount}, Server GC: {GCSettings.IsServerGC}, Runtime: {System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}, DOTNET_ variables: {string.Join("; ", Environment.GetEnvironmentVariables().Keys.Cast<string>().Where(k => k.StartsWith("DOTNET_") || k.StartsWith("COR")).Select(k => k + "=" + Environment.GetEnvironmentVariable(k)))}");

            var kernel = Measure("New kernel and LoadModules", () =>
            {
                var k = new StandardKernel(new NinjectSettings() { InjectNonPublic = true });
                DungeonGenModuleLoader.LoadModules(k);
                return k;
            });

            var rollGen = typeof(Dice).Assembly;
            var parserType = AppDomain.CurrentDomain.GetAssemblies()
                .Single(a => a.GetName().Name == "Albatross.Expression")
                .GetExportedTypes()
                .Single(t => t.Name == "IParser");

            //Mirrors the real run: AreaGeneratorFactoryIsInjected runs before CaveGeneratorIsInjected
            Measure("IAreaGeneratorFactory (the real first test)", () => kernel.Get<IAreaGeneratorFactory>());
            Measure("JustInTimeFactory", () => kernel.Get<JustInTimeFactory>());
            Measure("IPercentileDataSelector<CaveDataSelection>", () => kernel.Get<IPercentileDataSelector<CaveDataSelection>>());
            Measure("Random", () => kernel.Get<Random>());
            Measure("Albatross IParser", () => kernel.Get(parserType));
            Measure("RollGen ExpressionEvaluator", () => kernel.Get(rollGen.GetType("DnDGen.RollGen.Expressions.ExpressionEvaluator")));
            Measure("RollGen PartialRollFactory", () => kernel.Get(rollGen.GetType("DnDGen.RollGen.PartialRolls.PartialRollFactory")));
            Measure("Dice", () => kernel.Get<Dice>());
            Measure("IPercentileSelector", () => kernel.Get<IPercentileSelector>());
            Measure("ICollectionSelector", () => kernel.Get<ICollectionSelector>());
            Measure("Cave generator", () => kernel.Get<IAreaGenerator>(AreaTypeConstants.Cave));
            Measure("Cave generator again", () => kernel.Get<IAreaGenerator>(AreaTypeConstants.Cave));
            Measure("Chamber generator", () => kernel.Get<IAreaGenerator>(AreaTypeConstants.Chamber));
            Measure("IPoolGenerator", () => kernel.Get<IPoolGenerator>());
            Measure("IEncounterGenerator", () => kernel.Get<IEncounterGenerator>());

            var fresh = Measure("Second kernel", () =>
            {
                var k = new StandardKernel(new NinjectSettings() { InjectNonPublic = true });
                DungeonGenModuleLoader.LoadModules(k);
                return k;
            });
            Measure("Second kernel: Cave generator", () => fresh.Get<IAreaGenerator>(AreaTypeConstants.Cave));

            //INFO: Fails on purpose: the CI console only prints the messages of failed tests
            Assert.Fail(string.Join(Environment.NewLine, log));
        }

        private T Measure<T>(string label, Func<T> resolve)
        {
            lock (loadedAssemblies) loadedAssemblies.Clear();
            var gens = Enumerable.Range(0, 3).Select(GC.CollectionCount).ToArray();
            var jitTime = JitInfo.GetCompilationTime();
            var jitMethods = JitInfo.GetCompiledMethodCount();

            var stopwatch = Stopwatch.StartNew();
            var result = resolve();
            stopwatch.Stop();

            var jit = JitInfo.GetCompilationTime() - jitTime;
            var methods = JitInfo.GetCompiledMethodCount() - jitMethods;
            var gcs = string.Join("/", Enumerable.Range(0, 3).Select(g => GC.CollectionCount(g) - gens[g]));
            string loads;
            lock (loadedAssemblies) loads = loadedAssemblies.Count == 0 ? "none" : string.Join(", ", loadedAssemblies);

            Log($"{stopwatch.Elapsed.TotalMilliseconds,9:F2} ms | JIT {jit.TotalMilliseconds,8:F2} ms, {methods,5} methods | GC gen0/1/2 {gcs} | {label} | assemblies loaded: {loads}");
            return result;
        }

        private void Log(string message) => log.Add($"CAVE-DIAG {message}");
    }
}
