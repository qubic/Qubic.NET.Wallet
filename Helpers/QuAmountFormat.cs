using System.Globalization;
using System.Text;

namespace Qubic.Net.Wallet.Helpers;

/// <summary>
/// Display and parsing of QU amounts entered in text boxes.
/// <para>
/// QU is an integer unit (no decimals), so an amount field can be a plain text box that shows the
/// value with a thousand separator — <c>1,250,000</c> — while the value itself stays a whole number.
/// A <c>type="number"</c> input cannot be used for that: the browser refuses any value containing a
/// separator.
/// </para>
/// <para>
/// Parsing is deliberately liberal about separators, because people paste amounts from other
/// locales: <c>1,250,000</c>, <c>1.250.000</c>, <c>1 250 000</c> (incl. the NBSP / narrow no-break
/// space that German, Russian and French grouping uses), <c>1_250_000</c> and <c>1'250'000</c> all
/// mean the same number. A trailing fraction of one or two digits is read as a decimal part and
/// dropped, so <c>12,5</c> means 12 QU, never 125. Anything else — letters, <c>0x10</c>, <c>1e6</c>,
/// a second sign — makes the entry invalid, and the caller keeps its previous value.
/// </para>
/// </summary>
internal static class QuAmountFormat
{
    private static readonly CultureInfo Invariant = CultureInfo.InvariantCulture;

    /// <summary>Formats a whole QU amount with a thousand separator, e.g. <c>1,250,000</c>.</summary>
    public static string Format(long amount) => amount.ToString("N0", Invariant);

    /// <summary>As <see cref="Format(long)"/>, but for unsigned amounts such as contract fees.</summary>
    public static string Format(ulong amount) => amount.ToString("N0", Invariant);

    /// <summary>Formats a whole QU amount; zero and negative values render as an empty box.</summary>
    public static string FormatOrEmpty(long amount) => amount > 0 ? Format(amount) : "";

    /// <summary>
    /// Reads whatever the user typed or pasted into a whole QU amount. Returns
    /// <paramref name="fallback"/> when the text holds no usable number.
    /// </summary>
    public static long Parse(string? text, long fallback = 0)
    {
        if (!TryParseAmount(text, out var whole)) return fallback;
        if (whole <= long.MinValue) return long.MinValue;
        if (whole >= long.MaxValue) return long.MaxValue;
        return (long)whole;
    }

    /// <summary>
    /// As <see cref="Parse"/>, but for unsigned amounts: a negative entry yields
    /// <paramref name="fallback"/> and a value above <see cref="ulong.MaxValue"/> is clamped.
    /// </summary>
    public static ulong ParseUnsigned(string? text, ulong fallback = 0)
    {
        if (!TryParseAmount(text, out var whole) || whole < 0) return fallback;
        if (whole >= ulong.MaxValue) return ulong.MaxValue;
        return (ulong)whole;
    }

    /// <summary>
    /// True when the text holds a number at all, so an empty or bad entry can be told apart from 0.
    /// </summary>
    public static bool IsNumeric(string? text) => TryParseAmount(text, out _);

    private static bool TryParseAmount(string? text, out decimal whole)
    {
        whole = 0;
        if (string.IsNullOrWhiteSpace(text)) return false;

        var digits = new StringBuilder(text.Length);
        var lastSeparator = -1;   // number of digits seen before the last separator
        var negative = false;
        var signSeen = false;     // only one leading sign is allowed ("--5" is invalid)

        foreach (var c in text)
        {
            if (c is >= '0' and <= '9')
            {
                digits.Append(c);
            }
            else if (IsSeparator(c))
            {
                lastSeparator = digits.Length;
            }
            else if ((c is '-' or '\u2212') && digits.Length == 0 && !signSeen)
            {
                negative = true;
                signSeen = true;
            }
            else if (c == '+' && digits.Length == 0 && !signSeen)
            {
                // an explicit plus sign changes nothing
                signSeen = true;
            }
            else if (char.IsWhiteSpace(c))
            {
                // Whitespace between digits is grouping too ("1 250 000"), so treat it as a separator
                // only when it actually sits between digits; leading/trailing space is ignored.
                if (digits.Length > 0) lastSeparator = digits.Length;
            }
            else
            {
                return false;   // a character that can never be part of an amount
            }
        }

        if (digits.Length == 0) return false;

        // A final group of one or two digits is a decimal part ("12,5" / "1,250,000.00"), not
        // grouping — drop it instead of multiplying the amount by ten or a hundred. Real grouping
        // always ends in a group of exactly three digits, whatever the locale ("1.250.000",
        // "1,25,00,000"), so those are left alone.
        var trailing = digits.Length - lastSeparator;
        if (lastSeparator > 0 && trailing is 1 or 2) digits.Length = lastSeparator;

        if (!decimal.TryParse(digits.ToString(), NumberStyles.None, Invariant, out var value)) return false;

        whole = negative ? -value : value;
        return true;
    }

    private static bool IsSeparator(char c) => c
        is ',' or '.'          // comma / dot grouping
        or '_' or '\''         // underscore / apostrophe grouping
        or '\u00A0' or '\u202F' or '\u2009';   // NBSP, narrow no-break space, thin space
}
