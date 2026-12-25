static class LessonParser
{
    // Условие: README.md, пункт 1.
    public static Lesson? ParseLine(string line)
    {
        string[] parts = line.Split(';');
        if (parts.Length != 4)
            return null;

        string day = parts[0].Trim();
        string pair = parts[1].Trim();
        string subject = parts[2].Trim();
        string room = parts[3].Trim();

        if (!int.TryParse(day, out int dayNumber) || dayNumber < 1 || dayNumber > 6)
            return null;
        if (!int.TryParse(pair, out int pairNumber) || pairNumber < 1 || pairNumber > 6)
            return null;
        if (subject == "")
            return null;

        return new Lesson(dayNumber, pairNumber, subject, room);
    }
}
