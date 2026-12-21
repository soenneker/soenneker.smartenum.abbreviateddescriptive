namespace Soenneker.SmartEnum.AbbreviatedDescriptive.Tests;

internal sealed class TestOption(string name, int value, bool ignoreCase)
    : AbbreviatedDescriptiveSmartEnum<TestOption>(name, value, name, ignoreCase: ignoreCase);
