using DnDGen.DungeonGen.Generators;
using DnDGen.DungeonGen.IoC;
using DnDGen.DungeonGen.Models;
using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Models;
using Ninject;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

namespace DnDGen.DungeonGen.Tests.Integration
{
    [TestFixture]
    public partial class ReadmeTests : IntegrationTests
    {
        private const string ThemeSongBadge = "[![Theme Song](https://img.shields.io/badge/theme_song-Suno-ff69b4)]";
        private const string RecordUrl = "https://github.com/DnDGen/DnDGen.DungeonGen/blob/main/docs/theme-song/README.md";
        private const BindingFlags DeclaredPublicMembers = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

        private static readonly Type[] PublicTypes = typeof(Area).Assembly.GetExportedTypes();
        private static readonly Dictionary<Type, string> TypeKeywords = new()
        {
            [typeof(bool)] = "bool",
            [typeof(char)] = "char",
            [typeof(double)] = "double",
            [typeof(int)] = "int",
            [typeof(long)] = "long",
            [typeof(object)] = "object",
            [typeof(string)] = "string",
            [typeof(void)] = "void",
        };

        private string[] _readme;

        [OneTimeSetUp]
        public void ReadReadme()
        {
            var path = Path.Combine(TestContext.CurrentContext.TestDirectory, "README.md");
            _readme = File.ReadAllLines(path);
        }

        [Test]
        public void GettingTheGenerator()
        {
            var newKernel = new StandardKernel();
            DungeonGenModuleLoader.LoadModules(newKernel);

            Assert.That(newKernel.Get<IDungeonGenerator>(), Is.Not.Null);
        }

        [Test]
        public void GeneratingADungeon()
        {
            var dungeonGenerator = GetNewInstanceOf<IDungeonGenerator>();

            var specifications = new EncounterSpecifications
            {
                Environment = EnvironmentConstants.Underground,
                Temperature = EnvironmentConstants.Temperatures.Temperate,
                TimeOfDay = EnvironmentConstants.TimesOfDay.Night,
                Level = 15,
            };

            var fromDoor = dungeonGenerator.GenerateFromDoor(15, specifications);
            var fromHall = dungeonGenerator.GenerateFromHall(7, specifications);

            Assert.That(fromDoor, Is.Not.Empty);
            Assert.That(fromHall, Is.Not.Empty);
            Assert.That(fromDoor.Select(a => a.Type), Has.None.Empty);
            Assert.That(fromHall.Select(a => a.Type), Has.None.Empty);
        }

        [Test]
        public void AreaDefaults()
        {
            var area = new Area();

            Assert.That(area.Type, Is.Empty);
            Assert.That(area.Length, Is.Zero);
            Assert.That(area.Width, Is.Zero);
            Assert.That(area.SquareFeet, Is.Zero);
            Assert.That(area.Descriptions, Is.Empty);
            Assert.That(area.Contents, Is.Not.Null);
            Assert.That(area.Contents.IsEmpty, Is.True);
        }

        [Test]
        public void ContentsDefaults()
        {
            var contents = new Contents();

            Assert.That(contents.Encounters, Is.Empty);
            Assert.That(contents.Treasures, Is.Empty);
            Assert.That(contents.Miscellaneous, Is.Empty);
            Assert.That(contents.Traps, Is.Empty);
            Assert.That(contents.Pool, Is.Null);
            Assert.That(contents.IsEmpty, Is.True);
        }

        [Test]
        public void ContentsAreNotEmpty_WithAPool()
        {
            var contents = new Contents { Pool = new Pool() };

            Assert.That(contents.IsEmpty, Is.False);
        }

        [Test]
        public void DungeonTreasureDefaults()
        {
            var treasure = new DungeonTreasure();

            Assert.That(treasure.Container, Is.Empty);
            Assert.That(treasure.Treasure, Is.Not.Null);
            Assert.That(treasure.Concealment, Is.Empty);
        }

        [Test]
        public void PoolDefaults()
        {
            var pool = new Pool();

            Assert.That(pool.Encounter, Is.Null);
            Assert.That(pool.Treasure, Is.Null);
            Assert.That(pool.MagicPower, Is.Empty);
        }

        [Test]
        public void TrapDefaults()
        {
            var trap = new Trap();

            Assert.That(trap.Name, Is.Empty);
            Assert.That(trap.Descriptions, Is.Empty);
            Assert.That(trap.ChallengeRating, Is.Zero);
            Assert.That(trap.SearchDC, Is.Zero);
            Assert.That(trap.DisableDeviceDC, Is.Zero);
        }

        [Test]
        public void ThemeSong_HasBadgeBesideTheBuildBadge()
        {
            var buildBadgeLine = _readme.FirstOrDefault(line => line.StartsWith("[![Build Status]")) ?? string.Empty;
            Assert.That(buildBadgeLine, Does.Contain($" {ThemeSongBadge}(https://suno.com/s/"));
        }

        [Test]
        public void ThemeSong_HasSectionAtTheEnd()
        {
            var headings = GetLinesOutsideCodeBlocks(_readme).Where(line => line.StartsWith("## "));
            Assert.That(headings.LastOrDefault(), Is.EqualTo("## Theme Song"));
        }

        [Test]
        public void ThemeSong_LinksToTheRecord()
        {
            var links = GetLinks(_readme);
            Assert.That(links, Does.Contain(RecordUrl));

            var recordPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "docs", "theme-song", "README.md");
            Assert.That(recordPath, Does.Exist);
        }

        [Test]
        public void ThemeSong_LinksToTheSameSongAsTheRecord()
        {
            var recordPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "docs", "theme-song", "README.md");
            var record = File.ReadAllLines(recordPath);
            string[] recordSongs = [.. GetLinks(record).Where(IsSunoLink).Distinct()];
            string[] readmeSongs = [.. GetLinks(_readme).Where(IsSunoLink).Distinct()];

            Assert.That(recordSongs, Has.Exactly(1).Items, "The record needs to link to one song");
            Assert.That(readmeSongs, Is.EqualTo(recordSongs));
        }

        [Test]
        public void DocumentLinks_AreAbsolute()
        {
            var relativeLinks = GetLinks(_readme).Where(link => !link.StartsWith("http://") && !link.StartsWith("https://"));
            Assert.That(relativeLinks, Is.Empty, "Relative links don't work on NuGet");
        }

        [Test]
        public void Constructors_AreAllDocumented()
        {
            var constructors = PublicTypes
                .Where(type => !IsConstantsClass(type) && !HasOnlyStaticMembers(type))
                .SelectMany(type => type.GetConstructors().Select(constructor => $"{WriteTypeName(type)}.{WriteMember(constructor)}"));

            Assert.That(GetDocumented("Constructor"), Is.EquivalentTo(constructors));
        }

        [Test]
        public void Methods_AreAllDocumented()
        {
            var methods = PublicTypes
                .SelectMany(type => type.GetMethods(DeclaredPublicMembers)
                    .Where(method => !method.IsSpecialName && !OverridesObject(method))
                    .Select(method => $"{WriteTypeName(type)}.{WriteMember(method)}"));

            Assert.That(GetDocumented("Method"), Is.EquivalentTo(methods));
        }

        [Test]
        public void Properties_AreAllDocumented()
        {
            var members = PublicTypes.SelectMany(type =>
            {
                var fields = IsConstantsClass(type) ? [] : type.GetFields(DeclaredPublicMembers).Select(field => field.Name);
                var properties = type.GetProperties(DeclaredPublicMembers).Select(property => property.Name);

                return fields.Concat(properties).Select(member => $"{WriteTypeName(type)}.{member}");
            });

            Assert.That(GetDocumented("Property"), Is.EquivalentTo(members));
        }

        [Test]
        public void ConstantsClasses_AreAllDocumented()
        {
            var constantsClasses = PublicTypes.Where(IsConstantsClass).Select(WriteTypeName);
            Assert.That(GetTableRows("Constants").SelectMany(GetCodeSpans), Is.EquivalentTo(constantsClasses));
        }

        private static bool IsConstantsClass(Type type) => type.IsAbstract
            && type.IsSealed
            && (type.Name.EndsWith("Constants") || (type.DeclaringType != null && IsConstantsClass(type.DeclaringType)));

        //INFO: A class whose only members are static has nothing to construct, so its implicit constructor is not documented
        private static bool HasOnlyStaticMembers(Type type)
        {
            var members = type.GetMembers(DeclaredPublicMembers).Where(member => member is not ConstructorInfo).ToArray();
            return members.Length > 0 && members.All(IsStatic);
        }

        private static bool IsStatic(MemberInfo member) => member switch
        {
            MethodInfo method => method.IsStatic,
            PropertyInfo property => property.GetMethod?.IsStatic ?? property.SetMethod.IsStatic,
            FieldInfo field => field.IsStatic,
            _ => false,
        };

        private static bool OverridesObject(MethodInfo method) => method.GetBaseDefinition().DeclaringType == typeof(object);

        private static string WriteTypeName(Type type) => type.DeclaringType == null ? type.Name : $"{WriteTypeName(type.DeclaringType)}.{type.Name}";

        private string[] GetDocumented(string kind) => [.. GetTableRows(kind)
            .SelectMany(row => CodeSpanPartialRegex().Matches(row.Cells[0]).Select(match => $"{row.Heading}.{match.Groups[1].Value}"))];

        private static string[] GetCodeSpans(TableRow row) => [.. CodeSpanPartialRegex().Matches(row.Cells[0]).Select(match => match.Groups[1].Value)];

        private IEnumerable<TableRow> GetTableRows(string kind)
        {
            var heading = string.Empty;
            string[] header = [];

            foreach (var line in GetLinesOutsideCodeBlocks(_readme))
            {
                if (line.StartsWith('#'))
                    heading = line.TrimStart('#').Trim().Trim('`');

                if (!line.StartsWith('|'))
                {
                    header = [];
                    continue;
                }

                string[] cells = [.. line.Trim().Trim('|').Split('|').Select(cell => cell.Trim())];

                if (header.Length == 0)
                    header = cells;
                else if (header[0] == kind && !cells[0].StartsWith("---"))
                    yield return new TableRow(heading, cells);
            }
        }

        private static string WriteMember(MethodBase member)
        {
            var name = member is ConstructorInfo ? member.DeclaringType.Name : member.Name;

            if (member.IsGenericMethod)
                name += $"<{string.Join(", ", member.GetGenericArguments().Select(WriteType))}>";

            var parameters = member.GetParameters().Select(WriteParameter);

            return $"{name}({string.Join(", ", parameters)})";
        }

        private static string WriteParameter(ParameterInfo parameter)
        {
            var written = $"{WriteType(parameter.ParameterType)} {parameter.Name}";

            if (parameter.IsDefined(typeof(ParamArrayAttribute)))
                written = $"params {written}";

            if (parameter.HasDefaultValue)
                written += $" = {WriteValue(parameter.DefaultValue)}";

            return written;
        }

        private static string WriteType(Type type)
        {
            if (Nullable.GetUnderlyingType(type) is Type underlyingType)
                return $"{WriteType(underlyingType)}?";

            if (type.IsArray)
                return $"{WriteType(type.GetElementType())}[]";

            if (type.IsGenericType)
                return $"{type.Name[..type.Name.IndexOf('`')]}<{string.Join(", ", type.GetGenericArguments().Select(WriteType))}>";

            return TypeKeywords.GetValueOrDefault(type, type.Name);
        }

        private static string WriteValue(object value) => value switch
        {
            null => "null",
            bool boolean => boolean ? "true" : "false",
            char character => $"'{character.ToString().Replace("\\", "\\\\")}'",
            string text => $"\"{text}\"",
            _ => Convert.ToString(value, CultureInfo.InvariantCulture),
        };

        private static bool IsSunoLink(string link) => link.StartsWith("https://suno.com/");

        private static string[] GetLinks(IEnumerable<string> lines)
        {
            var links = GetLinesOutsideCodeBlocks(lines)
                .SelectMany(line => MarkdownLinkPartialRegex().Matches(line).Concat(HtmlLinkPartialRegex().Matches(line)))
                .Select(match => match.Groups[1].Value);

            return [.. links];
        }

        private static IEnumerable<string> GetLinesOutsideCodeBlocks(IEnumerable<string> lines)
        {
            var inCodeBlock = false;

            foreach (var line in lines)
            {
                if (line.StartsWith("```"))
                    inCodeBlock = !inCodeBlock;
                else if (!inCodeBlock)
                    yield return line;
            }
        }

        private record TableRow(string Heading, string[] Cells);

        [GeneratedRegex("`([^`]+)`")]
        private static partial Regex CodeSpanPartialRegex();

        [GeneratedRegex(@"\]\(([^)\s]+)\)")]
        private static partial Regex MarkdownLinkPartialRegex();

        [GeneratedRegex(@"(?:href|src)=""([^""]+)""")]
        private static partial Regex HtmlLinkPartialRegex();
    }
}
