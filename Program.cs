using System.Text;

Console.OutputEncoding = new UTF8Encoding(false);

if (args.Length < 1 || string.IsNullOrEmpty(args[0]))
{
    return 110;
}

if (!TryParseRgbv(args[0], out RenderSpec spec, out int errorCode))
{
    return errorCode;
}

WriteAnsi(spec);
return 0;

static bool TryParseRgbv(string payload, out RenderSpec spec, out int errorCode)
{
    spec = default;
    errorCode = 110;

    string[] parts = payload.Split('-', 4);
    if (parts.Length < 4)
    {
        return false;
    }

    if (!TryChannel(parts[0], out int fr)
        || !TryChannel(parts[1], out int fg)
        || !TryChannel(parts[2], out int fb))
    {
        errorCode = 602;
        return false;
    }

    if (string.IsNullOrEmpty(parts[3]))
    {
        return false;
    }

    spec = new RenderSpec(fr, fg, fb, parts[3]);
    return true;
}

static bool TryChannel(string raw, out int value)
{
    value = 0;
    if (!int.TryParse(raw, out value))
    {
        return false;
    }

    return value >= 0 && value <= 255;
}

static void WriteAnsi(RenderSpec spec)
{
    StringBuilder builder = new();
    builder.Append("\u001b[38;2;")
        .Append(spec.R).Append(';')
        .Append(spec.G).Append(';')
        .Append(spec.B)
        .Append('m')
        .Append(spec.Text)
        .Append("\u001b[0m");

    Console.Write(builder.ToString());
}

internal readonly record struct RenderSpec(
    int R,
    int G,
    int B,
    string Text);
