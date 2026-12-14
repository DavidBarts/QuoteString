namespace QuoteString.Tests;

using NUnit.Framework;

[TestFixture]
public class Tests
{
    private class TestDatum
    {
        public required string Unquoted { init; get; }
        public required string Quoted { init; get; }
    }
    
    private static readonly TestDatum[] TEST_DATA = {
        /* the empty string should map to two quotes */
        new TestDatum { Unquoted = "", Quoted = "\"\"" },
        /* nothing special: just tack quotes on each end */
        new TestDatum { Unquoted = "Test", Quoted = "\"Test\"" },
        /* U+0020 space treated as nothing special */
        new TestDatum { Unquoted = "This is a test.", Quoted = "\"This is a test.\"" },
        /* backslash should get doubled */
        new TestDatum { Unquoted = "C:\\", Quoted = "\"C:\\\\\"" },
        /* quotes should be quoted */
        new TestDatum { Unquoted = "\"Halt!\"", Quoted = "\"\\\"Halt!\\\"\"" },
        /* carriage returns and newlines map to \r and \n */
        new TestDatum { Unquoted = "new\nline\r\n", Quoted = @"""new\nline\r\n""" },
        /* nulls and tabs */
        new TestDatum { Unquoted = "this\tis\0a test", Quoted = @"""this\tis\0a test""" },
        /* emoji are not unprintable, should be left alone */
        new TestDatum { Unquoted = "🦆 Duck!", Quoted = "\"🦆 Duck!\"" },
        /* accented characters are not unprintable, should be left alone */
        new TestDatum { Unquoted = "Déjà vu", Quoted = "\"Déjà vu\"" },
        /* Arabic is not unprintable, should be left alone */
        new TestDatum { Unquoted = "شَبَكَة", Quoted = "\"شَبَكَة\"" },
        /* bizarre things like ZWSP and NBSP should get escaped */
        new TestDatum { Unquoted = "has\u00A0strange\u200B spaces", Quoted = @"""has\u00A0strange\u200B spaces""" },
        /* private use code points should get escaped */
        new TestDatum { Unquoted = "BMP PUA: \uE001, other PUA: \U00100001", Quoted = @"""BMP PUA: \uE001, other PUA: \U00100001""" },
        /* more control characters, should get escaped */
        new TestDatum { Unquoted = "\u0010\u0090", Quoted = @"""\u0010\u0090""" },
        /* unassigned code points should get escaped */
        new TestDatum { Unquoted = "\U00044444", Quoted = @"""\U00044444""" }
    };

    [Test]
    public void Test1()
    {
        foreach (var testDatum in TEST_DATA)
        {
            Assert.That(testDatum.Unquoted.Quote(), Is.EqualTo(testDatum.Quoted));
        }
    }
}
